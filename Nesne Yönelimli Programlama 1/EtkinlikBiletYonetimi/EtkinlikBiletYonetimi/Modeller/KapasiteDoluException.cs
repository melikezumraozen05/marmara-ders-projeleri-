namespace EtkinlikBiletYonetimi.Modeller;

public sealed class KapasiteDoluException : InvalidOperationException
{
    public KapasiteDoluException() : base("Etkinliğin kapasitesi dolu. Bilet satılamadı.")
    {
    }
}
