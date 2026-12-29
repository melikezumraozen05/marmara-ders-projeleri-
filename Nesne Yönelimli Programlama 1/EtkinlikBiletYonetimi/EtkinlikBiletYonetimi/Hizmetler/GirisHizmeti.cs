using System.Globalization;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Hizmetler;

public sealed class GirisHizmeti(VeriTabani veriTabani)
{
    private static readonly object GunlukKilidi = new();

    public string Onayla(int etkinlikId, string metin, string kanal)
    {
        GirisSonucu sonuc = veriTabani.BiletGirisYap(etkinlikId, BiletKodu.Oku(metin));
        GunlugeYaz(etkinlikId, kanal, sonuc);
        return sonuc switch
        {
            GirisSonucu.Onaylandi => "ONAY · Giriş kaydedildi.",
            GirisSonucu.Kullanilmis => "RET · Bu bilet daha önce kullanıldı.",
            GirisSonucu.YanlisEtkinlik => "RET · Bilet seçili etkinliğe ait değil.",
            _ => "RET · Bilet bulunamadı."
        };
    }

    private static void GunlugeYaz(int etkinlikId, string kanal, GirisSonucu sonuc)
    {
        try
        {
            string dizin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EtkinlikBiletYonetimi");
            Directory.CreateDirectory(dizin);
            string zaman = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            lock (GunlukKilidi)
                File.AppendAllText(Path.Combine(dizin, "giris.log"),
                    $"{zaman}\t{etkinlikId}\t{kanal}\t{sonuc}{Environment.NewLine}");
        }
        catch (IOException hata)
        {
            System.Diagnostics.Trace.TraceWarning(hata.Message);
        }
        catch (UnauthorizedAccessException hata)
        {
            System.Diagnostics.Trace.TraceWarning(hata.Message);
        }
    }
}
