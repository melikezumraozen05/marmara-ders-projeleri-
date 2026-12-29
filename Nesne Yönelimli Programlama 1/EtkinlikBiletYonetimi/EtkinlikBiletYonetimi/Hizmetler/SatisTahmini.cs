using System.Data;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi.Hizmetler;

public static class SatisTahmini
{
    public static string BugunIcin(VeriTabani veri, DateTime bugun)
    {
        const int gunSayisi = 14;
        DateTime baslangic = bugun.AddDays(-gunSayisi);
        using var kayitlar = veri.SatisRaporu(baslangic, bugun);
        var adetler = new int[gunSayisi];
        foreach (DataRow satir in kayitlar.Rows)
        {
            int gun = (satir.Field<DateTime>("SatisTarihi").Date - baslangic).Days;
            if (gun >= 0 && gun < gunSayisi)
                adetler[gun]++;
        }

        int ilkSatis = Array.FindIndex(adetler, adet => adet > 0);
        if (ilkSatis < 0 || adetler.Count(adet => adet > 0) < 5)
            return "Satış tahmini için son 14 günde en az beş ayrı satış günü gerekiyor.";

        // En küçük karelerle günlük satış eğilimini öğren.
        int gozlem = gunSayisi - ilkSatis;
        double ortaX = (ilkSatis + gunSayisi - 1) / 2.0;
        double ortaY = adetler[ilkSatis..].Average();
        double carpim = 0;
        double kare = 0;
        for (int i = ilkSatis; i < gunSayisi; i++)
        {
            double uzaklik = i - ortaX;
            carpim += uzaklik * (adetler[i] - ortaY);
            kare += uzaklik * uzaklik;
        }

        double egim = kare == 0 ? 0 : carpim / kare;
        int tahmin = Math.Max(0, (int)Math.Round(ortaY + egim * (gunSayisi - ortaX)));
        return $"Bugün için tahmin {tahmin} bilet. {gozlem} günlük veriyle basit doğrusal regresyon.";
    }
}
