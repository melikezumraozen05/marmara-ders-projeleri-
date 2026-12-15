namespace EtkinlikBiletYonetimi.Modeller
{
    /// <summary>
    /// Tiyatro etkinliği. Biletler koltuk numarasıyla satılır.
    /// </summary>
    public class Tiyatro : Etkinlik
    {
        public string Yonetmen { get; set; }

        public override bool KapasiteKontrol(int satilanBilet, string koltukNo = null)
        {
            if (!base.KapasiteKontrol(satilanBilet, koltukNo) || string.IsNullOrEmpty(koltukNo))
                return false;

            int tire = koltukNo.IndexOf('-');
            if (tire < 1 || tire > 7 || tire != koltukNo.Length - 3)
                return false;

            long sira = 0;
            foreach (char harf in koltukNo.AsSpan(0, tire))
            {
                if (harf < 'A' || harf > 'Z')
                    return false;

                sira = sira * 26 + (harf - 'A' + 1);
            }

            char onlar = koltukNo[tire + 1];
            char birler = koltukNo[tire + 2];
            if (onlar < '0' || onlar > '9' || birler < '0' || birler > '9')
                return false;

            int koltuk = (onlar - '0') * 10 + birler - '0';
            const int siradakiKoltukSayisi = 20;
            return koltuk >= 1 && koltuk <= siradakiKoltukSayisi
                && (sira - 1) * siradakiKoltukSayisi + koltuk <= Kapasite;
        }
    }
}
