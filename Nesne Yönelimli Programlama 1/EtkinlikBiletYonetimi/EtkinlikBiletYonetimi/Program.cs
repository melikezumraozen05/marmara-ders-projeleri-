using System.Data.Common;
using EtkinlikBiletYonetimi.Formlar;
using EtkinlikBiletYonetimi.Hizmetler;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        TelefonKodKoprusu kopru = null;
        try
        {
            var hesap = new HesapHizmeti();
            kopru = new TelefonKodKoprusu(hesap);
            kopru.BaslatAsync().GetAwaiter().GetResult();
            bool sqlServer = args.Contains("--sqlserver", StringComparer.OrdinalIgnoreCase);
            while (true)
            {
                using var giris = new HesapGirisForm(hesap);
                if (giris.ShowDialog() != DialogResult.OK)
                    return;

                using var anaForm = new AnaForm(new VeriTabani(sqlServer: sqlServer), hesap.KullaniciAdi);
                Application.Run(anaForm);
                if (!anaForm.OturumKapatildi)
                    return;
            }
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or InvalidOperationException
            or DbException or System.Text.Json.JsonException)
        {
            MessageBox.Show($"Uygulama başlatılamadı. {hata.Message}", "Etkinlik ve Bilet Yönetimi");
        }
        finally
        {
            if (kopru is not null)
                kopru.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
    }
}
