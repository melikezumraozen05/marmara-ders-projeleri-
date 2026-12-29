using System.Globalization;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Hizmetler;

public sealed class GirisHizmeti(VeriTabani veriTabani, string gunlukDosyasi = null)
{
    private static readonly object GunlukKilidi = new();

    public string Onayla(int etkinlikId, string metin, string kanal)
    {
        GirisSonucu sonuc = veriTabani.BiletGirisYap(etkinlikId, BiletKodu.Oku(metin));
        GunlugeYaz(etkinlikId, kanal, sonuc.ToString());
        return sonuc switch
        {
            GirisSonucu.Onaylandi => "ONAY · Giriş kaydedildi.",
            GirisSonucu.Kullanilmis => "RET · Bu bilet daha önce kullanıldı.",
            GirisSonucu.YanlisEtkinlik => "RET · Bilet seçili etkinliğe ait değil.",
            _ => "RET · Bilet bulunamadı."
        };
    }

    public void OturumKapandi(int etkinlikId)
    {
        GunlugeYaz(etkinlikId, "Gişe", "OturumKapandi");
    }

    private void GunlugeYaz(int etkinlikId, string kanal, string sonuc)
    {
        try
        {
            string yol = gunlukDosyasi ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EtkinlikBiletYonetimi", "giris.log");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(yol))!);
            string zaman = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            lock (GunlukKilidi)
                File.AppendAllText(yol,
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
