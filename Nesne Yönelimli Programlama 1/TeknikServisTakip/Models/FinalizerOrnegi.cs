using System.Diagnostics;

namespace TeknikServisTakip.Models
{
    internal sealed class FinalizerOrnegi
    {
        public FinalizerOrnegi()
        {
            Debug.WriteLine("Eğitim amaçlı finalizer örneği oluşturuldu.");
        }

        ~FinalizerOrnegi()
        {
            // Eğitim örneği. GC bu finalizer'ın ne zaman, hatta çalışıp çalışmayacağını garanti etmez.
            // Veritabanı bağlantıları using/Dispose ile kapatılır.
            Debug.WriteLine("FinalizerOrnegi sonlandırıldı.");
        }
    }
}
