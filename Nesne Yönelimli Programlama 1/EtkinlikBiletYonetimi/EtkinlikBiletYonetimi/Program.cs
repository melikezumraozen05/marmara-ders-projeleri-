namespace EtkinlikBiletYonetimi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası. Ana formu açar.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Formlar.AnaForm());
        }
    }
}
