using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace EtkinlikBiletYonetimi.Hizmetler;

public sealed class HesapHizmeti
{
    private const int ParolaYineleme = 600000;
    private readonly object kilit = new();
    private readonly TimeProvider saat;
    private readonly string dosya;
    private Hesap hesabi;
    private Eslesme bekleyenTelefon;
    private Giris bekleyenGiris;
    private string tamamlananEslesme;
    private int hataliParola;
    private DateTimeOffset parolaKilidi;

    public HesapHizmeti(string dosya = null, TimeProvider saat = null)
    {
        this.dosya = Path.GetFullPath(dosya ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EtkinlikBiletYonetimi", "GiseHesabi.json"));
        this.saat = saat ?? TimeProvider.System;
        if (File.Exists(this.dosya))
            hesabi = JsonSerializer.Deserialize<Hesap>(File.ReadAllText(this.dosya))
                ?? throw new InvalidOperationException("Gişe hesabı okunamadı.");
    }

    private sealed record Hesap(string Ad, byte[] ParolaTuzu, byte[] ParolaKarmasi,
        byte[] KurtarmaKarmasi, byte[] TelefonKarmasi);

    private sealed record Eslesme(string Kod, DateTimeOffset Son, int Deneme = 0);

    private sealed record Giris(string Id, string Kod, DateTimeOffset Son, int Deneme = 0);

    public sealed record TelefonKodu(string Id, string Kod, int KalanSaniye);

    public enum OnaySonucu { Basarili, Yanlis, SuresiDoldu, DenemeSiniri }

    public bool HesapVar { get { lock (kilit) return hesabi is not null; } }
    public bool TelefonVar { get { lock (kilit) return hesabi?.TelefonKarmasi is not null; } }
    public string KullaniciAdi { get { lock (kilit) return hesabi?.Ad ?? ""; } }

    public string HesapOlustur(string ad, string sifre)
    {
        ad = ad.Trim();
        if (ad.Length is < 3 or > 32 || ad.Any(c => !char.IsLetterOrDigit(c) && c is not ('.' or '_' or '-')))
            throw new ArgumentException("Kullanıcı adı 3–32 karakter olmalı. Harf, sayı, nokta, tire ve alt çizgi kullanabilirsin.");
        if (sifre.Length is < 8 or > 128)
            throw new ArgumentException("Şifre 8–128 karakter olmalı.");

        lock (kilit)
        {
            if (hesabi is not null || File.Exists(dosya))
                throw new InvalidOperationException("Bu bilgisayarda bir gişe hesabı zaten var.");
            byte[] tuz = RandomNumberGenerator.GetBytes(16);
            string kurtarma = Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
            var hesap = new Hesap(ad, tuz, ParolaKarmasi(sifre, tuz), BelgeKarmasi(kurtarma), null);
            Kaydet(hesap, yeni: true);
            hesabi = hesap;
            return kurtarma;
        }
    }

    public bool SifreDogrula(string ad, string sifre)
    {
        lock (kilit)
        {
            DateTimeOffset simdi = saat.GetUtcNow();
            if (hesabi is null || simdi < parolaKilidi)
                return false;

            bool uygun = sifre.Length is >= 8 and <= 128;
            bool parolaDogru = uygun && AyniMi(hesabi.ParolaKarmasi, ParolaKarmasi(sifre, hesabi.ParolaTuzu));
            bool dogru = parolaDogru && string.Equals(hesabi.Ad, ad.Trim(), StringComparison.OrdinalIgnoreCase);
            if (dogru)
                hataliParola = 0;
            else if (++hataliParola >= 5)
            {
                hataliParola = 0;
                parolaKilidi = simdi.AddSeconds(30);
            }

            return dogru;
        }
    }

    public bool KurtarmaDogrula(string kod)
    {
        lock (kilit)
            return hesabi is not null && kod.Length == 24 &&
                AyniMi(hesabi.KurtarmaKarmasi, BelgeKarmasi(kod.ToUpperInvariant()));
    }

    // Masaüstü, hesabı oluşturduktan veya parolayı doğruladıktan sonra çağırır.
    public string EslesmeOlustur()
    {
        lock (kilit)
        {
            if (hesabi is null)
                throw new InvalidOperationException("Önce gişe hesabını oluştur.");
            string kod = Convert.ToHexString(RandomNumberGenerator.GetBytes(4));
            bekleyenTelefon = new Eslesme(kod, saat.GetUtcNow().AddMinutes(3));
            tamamlananEslesme = null;
            return kod;
        }
    }

    public bool EslesmeTamamlandi(string kod)
    {
        lock (kilit)
            return tamamlananEslesme == kod;
    }

    public void EslesmeyiIptalEt(string kod)
    {
        lock (kilit)
            if (bekleyenTelefon?.Kod == kod)
                bekleyenTelefon = null;
    }

    public string TelefonuEsle(string kod)
    {
        lock (kilit)
        {
            if (bekleyenTelefon is null || bekleyenTelefon.Son <= saat.GetUtcNow()
                || bekleyenTelefon.Deneme >= 5)
                return null;

            if (kod.Length != 8 || !AyniMi(BelgeKarmasi(bekleyenTelefon.Kod), BelgeKarmasi(kod.ToUpperInvariant())))
            {
                bekleyenTelefon = bekleyenTelefon with { Deneme = bekleyenTelefon.Deneme + 1 };
                return null;
            }

            string anahtar = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            var hesap = hesabi with { TelefonKarmasi = BelgeKarmasi(anahtar) };
            Kaydet(hesap, yeni: false);
            hesabi = hesap;
            tamamlananEslesme = bekleyenTelefon.Kod;
            bekleyenTelefon = null;
            bekleyenGiris = null;
            return anahtar;
        }
    }

    public void KodGonder()
    {
        lock (kilit)
        {
            if (hesabi?.TelefonKarmasi is null)
                throw new InvalidOperationException("Önce Android telefonu eşleştir.");
            string kod = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6", CultureInfo.InvariantCulture);
            bekleyenGiris = new Giris(Guid.NewGuid().ToString("N"), kod, saat.GetUtcNow().AddMinutes(2));
        }
    }

    public void KoduIptalEt()
    {
        lock (kilit) bekleyenGiris = null;
    }

    public bool TelefonKodunuOku(string anahtar, out TelefonKodu kod)
    {
        lock (kilit)
        {
            kod = null;
            if (hesabi?.TelefonKarmasi is null || anahtar.Length != 64
                || !AyniMi(hesabi.TelefonKarmasi, BelgeKarmasi(anahtar)))
                return false;

            double kalan = bekleyenGiris is null ? 0 : (bekleyenGiris.Son - saat.GetUtcNow()).TotalSeconds;
            if (kalan > 0)
                kod = new TelefonKodu(bekleyenGiris.Id, bekleyenGiris.Kod, (int)Math.Ceiling(kalan));
            return true;
        }
    }

    public OnaySonucu KodDogrula(string kod)
    {
        lock (kilit)
        {
            if (bekleyenGiris is null || bekleyenGiris.Son <= saat.GetUtcNow())
            {
                bekleyenGiris = null;
                return OnaySonucu.SuresiDoldu;
            }

            if (kod.Length == 6 && AyniMi(BelgeKarmasi(bekleyenGiris.Kod), BelgeKarmasi(kod)))
            {
                bekleyenGiris = null;
                return OnaySonucu.Basarili;
            }

            if (bekleyenGiris.Deneme >= 4)
            {
                bekleyenGiris = null;
                return OnaySonucu.DenemeSiniri;
            }
            bekleyenGiris = bekleyenGiris with { Deneme = bekleyenGiris.Deneme + 1 };
            return OnaySonucu.Yanlis;
        }
    }

    private void Kaydet(Hesap hesap, bool yeni)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dosya)!);
        string gecici = dosya + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(gecici, JsonSerializer.Serialize(hesap));
            File.Move(gecici, dosya, overwrite: !yeni);
        }
        finally
        {
            if (File.Exists(gecici))
                File.Delete(gecici);
        }
    }

    private static byte[] ParolaKarmasi(string sifre, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, ParolaYineleme, HashAlgorithmName.SHA256, 32);

    private static byte[] BelgeKarmasi(string metin) => SHA256.HashData(Encoding.UTF8.GetBytes(metin));

    private static bool AyniMi(byte[] a, byte[] b) => CryptographicOperations.FixedTimeEquals(a, b);
}
