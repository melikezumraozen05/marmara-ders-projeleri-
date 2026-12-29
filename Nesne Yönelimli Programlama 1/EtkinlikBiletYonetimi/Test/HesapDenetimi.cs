using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EtkinlikBiletYonetimi.Hizmetler;

internal static class HesapDenetimi
{
    public static async Task Calistir(string hedef)
    {
        string yol = Path.Combine(hedef, "GiseHesabi.json");
        var saat = new DenetimSaati();
        var hesap = new HesapHizmeti(yol, saat);
        const string parola = "Denetim-Sifresi-726";
        string kurtarma = hesap.HesapOlustur("gise", parola);
        Bekle(hesap.HesapVar && !hesap.TelefonVar, "Hesap kurulumu");
        Bekle(!File.ReadAllText(yol).Contains(parola) && !File.ReadAllText(yol).Contains(kurtarma), "Kayıt biçimi");
        Bekle(!hesap.SifreDogrula("gise", "Yanlis-123") && hesap.SifreDogrula("gise", parola), "Parola");
        Bekle(hesap.KurtarmaDogrula(kurtarma) && !hesap.KurtarmaDogrula(new string('0', 24)), "Kurtarma kodu");

        await using var sunucu = new TelefonKodKoprusu(hesap);
        await sunucu.BaslatAsync(0);
        using var istemci = new HttpClient { BaseAddress = new Uri(sunucu.Adres) };

        string eslesme = hesap.EslesmeOlustur();
        using (var uygunsuz = await istemci.PostAsync("/mobil/esle", new StringContent("X")))
            Bekle(uygunsuz.StatusCode == HttpStatusCode.BadRequest, "Geçersiz eşleştirme");
        using var eslesmis = await istemci.PostAsync("/mobil/esle", new StringContent(eslesme));
        string anahtar = await eslesmis.Content.ReadAsStringAsync();
        Bekle(eslesmis.IsSuccessStatusCode && anahtar.Length == 64 && hesap.EslesmeTamamlandi(eslesme), "Android eşleştirme");
        using (var tekrar = await istemci.PostAsync("/mobil/esle", new StringContent(eslesme)))
            Bekle(tekrar.StatusCode == HttpStatusCode.BadRequest, "Eşleştirme tek kullanım");
        Console.WriteLine("GEÇTİ Hesap parolası ve tek kullanımlık telefon eşleştirmesi");

        hesap.KodGonder();
        using (var anonim = await istemci.GetAsync("/mobil/kod"))
            Bekle(anonim.StatusCode == HttpStatusCode.Unauthorized, "Yetkisiz mobil istemci");
        istemci.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", anahtar);
        var okunan = await istemci.GetFromJsonAsync<HesapHizmeti.TelefonKodu>("/mobil/kod");
        Bekle(okunan.Kod.Length == 6 && okunan.KalanSaniye == 120, "Telefonda altı haneli kod");
        string yanlis = okunan.Kod == "000000" ? "111111" : "000000";
        Bekle(hesap.KodDogrula(yanlis) == HesapHizmeti.OnaySonucu.Yanlis, "Yanlış kod");
        Bekle(hesap.KodDogrula(okunan.Kod) == HesapHizmeti.OnaySonucu.Basarili, "Geçerli kod");
        Bekle(hesap.KodDogrula(okunan.Kod) != HesapHizmeti.OnaySonucu.Basarili, "Tekrar kod kullanımı");
        using (var bitmis = await istemci.GetAsync("/mobil/kod"))
            Bekle(bitmis.StatusCode == HttpStatusCode.NoContent, "Kullanılan kod silinir");
        Console.WriteLine("GEÇTİ Yalnızca eşleşen telefon kodu alır ve kod tek kullanımlıktır");

        hesap.KodGonder();
        var sureli = await istemci.GetFromJsonAsync<HesapHizmeti.TelefonKodu>("/mobil/kod");
        saat.Ileri(TimeSpan.FromMinutes(2));
        Bekle(hesap.KodDogrula(sureli.Kod) == HesapHizmeti.OnaySonucu.SuresiDoldu, "Süresi dolan kod");
        hesap.KodGonder();
        var sinirli = await istemci.GetFromJsonAsync<HesapHizmeti.TelefonKodu>("/mobil/kod");
        yanlis = sinirli.Kod == "000000" ? "111111" : "000000";
        for (int i = 0; i < 4; i++)
            Bekle(hesap.KodDogrula(yanlis) == HesapHizmeti.OnaySonucu.Yanlis, "Deneme sayacı");
        Bekle(hesap.KodDogrula(yanlis) == HesapHizmeti.OnaySonucu.DenemeSiniri, "Beş yanlış kod");
        Bekle(hesap.KodDogrula(sinirli.Kod) != HesapHizmeti.OnaySonucu.Basarili, "Limit sonrası kod");
        Console.WriteLine("GEÇTİ Kod süresi ve deneme sınırı");

        var yeniden = new HesapHizmeti(yol, saat);
        Bekle(yeniden.SifreDogrula("gise", parola) && yeniden.TelefonKodunuOku(anahtar, out _), "Yeniden başlatma");
        string yeniAnahtar = yeniden.TelefonuEsle(yeniden.EslesmeOlustur());
        Bekle(!yeniden.TelefonKodunuOku(anahtar, out _) && yeniden.TelefonKodunuOku(yeniAnahtar, out _),
            "Eski telefon yetkisi kapatılır");
        Console.WriteLine("GEÇTİ Yeniden başlatma ve telefon değişimi");
    }

    private static void Bekle(bool kosul, string aciklama)
    {
        if (!kosul)
            throw new InvalidOperationException("Hesap denetimi başarısız: " + aciklama);
    }

    private sealed class DenetimSaati : TimeProvider
    {
        private DateTimeOffset simdi = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => simdi;
        public void Ileri(TimeSpan sure) => simdi += sure;
    }
}
