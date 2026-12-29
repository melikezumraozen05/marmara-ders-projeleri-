using EtkinlikBiletYonetimi.Formlar;
using EtkinlikBiletYonetimi.Veri;

namespace EtkinlikBiletYonetimi;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var veri = new VeriTabani(sqlServer: args.Contains("--sqlserver", StringComparer.OrdinalIgnoreCase));
        Application.Run(new AnaForm(veri));
    }
}
