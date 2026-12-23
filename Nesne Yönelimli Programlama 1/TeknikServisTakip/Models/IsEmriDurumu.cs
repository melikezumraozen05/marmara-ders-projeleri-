using System;

namespace TeknikServisTakip.Models
{
    public enum IsEmriDurumu
    {
        Bekliyor = 1,
        Inceleniyor = 2,
        ParcaBekliyor = 3,
        Tamamlandi = 4
    }

    public static class DurumMetni
    {
        public static string Getir(IsEmriDurumu durum)
        {
            switch (durum)
            {
                case IsEmriDurumu.Bekliyor: return "Bekliyor";
                case IsEmriDurumu.Inceleniyor: return "İnceleniyor";
                case IsEmriDurumu.ParcaBekliyor: return "Parça Bekliyor";
                case IsEmriDurumu.Tamamlandi: return "Tamamlandı";
                default: throw new ArgumentOutOfRangeException(nameof(durum));
            }
        }
    }
}
