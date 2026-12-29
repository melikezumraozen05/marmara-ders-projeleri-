using System.Data.Common;
using System.Net;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Logging;

namespace EtkinlikBiletYonetimi.Hizmetler;

public sealed class AndroidGirisKoprusu : IAsyncDisposable
{
    public const int Port = 5086;

    private readonly GirisHizmeti servis;
    private readonly int etkinlikId;
    private WebApplication uygulama;
    private readonly IProgress<string> durum;
    public string EslesmeKodu { get; } = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

    public AndroidGirisKoprusu(GirisHizmeti servis, int etkinlikId, IProgress<string> durum = null)
    {
        this.servis = servis;
        this.etkinlikId = etkinlikId;
        this.durum = durum;
    }

    public async Task BaslatAsync()
    {
        var kurucu = WebApplication.CreateSlimBuilder();
        kurucu.Logging.ClearProviders();
        kurucu.WebHost.ConfigureKestrel(sunucu =>
        {
            sunucu.Listen(IPAddress.Loopback, Port);
            sunucu.Limits.MaxRequestBodySize = 96;
            sunucu.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(5);
            sunucu.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(10);
        });
        uygulama = kurucu.Build();
        uygulama.MapPost("/giris", async (HttpContext ctx) =>
        {
            if (ctx.Request.ContentLength is null or > 96)
                return Results.Text("RET · İstek boyutu geçersiz.", statusCode: 400);

            using var okuyucu = new StreamReader(ctx.Request.Body);
            string cevap = GirisMesajiIsle(await okuyucu.ReadToEndAsync(ctx.RequestAborted), "Android");
            return Results.Text(cevap, "text/plain; charset=utf-8");
        });
        await uygulama.StartAsync();
    }

    public string GirisMesajiIsle(string mesaj, string kanal)
    {
        var parcalar = mesaj.Trim().Split('|', 2);
        if (parcalar.Length != 2 || parcalar[0] != EslesmeKodu)
            return "RET · Gişe bağlantı kodu yanlış.";
        try
        {
            string cevap = servis.Onayla(etkinlikId, parcalar[1], kanal);
            durum?.Report(cevap);
            return cevap;
        }
        catch (ArgumentException hata)
        {
            return $"RET · {hata.Message}";
        }
        catch (DbException)
        {
            return "RET · Veritabanı işlemi tamamlanamadı.";
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (uygulama is not null)
        {
            await uygulama.DisposeAsync();
            uygulama = null;
        }
    }
}
