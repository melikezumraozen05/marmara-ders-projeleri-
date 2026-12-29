using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EtkinlikBiletYonetimi.Hizmetler;

public sealed class TelefonKodKoprusu(HesapHizmeti hesap) : IAsyncDisposable
{
    public const int Port = 5087;
    private WebApplication uygulama;
    public string Adres { get; private set; }

    public async Task BaslatAsync(int port = Port)
    {
        var kurucu = WebApplication.CreateSlimBuilder();
        kurucu.Logging.ClearProviders();
        kurucu.WebHost.ConfigureKestrel(sunucu =>
        {
            sunucu.Listen(IPAddress.Loopback, port);
            sunucu.Limits.MaxRequestBodySize = 64;
            sunucu.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(5);
        });
        uygulama = kurucu.Build();
        uygulama.Use(async (ctx, sonraki) =>
        {
            ctx.Response.Headers.CacheControl = "no-store";
            await sonraki();
        });
        uygulama.MapPost("/mobil/esle", async (HttpContext ctx) =>
        {
            if (ctx.Request.ContentLength is null or > 32)
                return Results.BadRequest();
            using var metin = new StreamReader(ctx.Request.Body);
            string kod = (await metin.ReadToEndAsync(ctx.RequestAborted)).Trim();
            string anahtar = hesap.TelefonuEsle(kod);
            return anahtar is null ? Results.BadRequest() : Results.Text(anahtar);
        });
        uygulama.MapGet("/mobil/kod", (HttpContext ctx) =>
        {
            string yetki = ctx.Request.Headers.Authorization.ToString();
            if (!yetki.StartsWith("Bearer ", StringComparison.Ordinal) ||
                !hesap.TelefonKodunuOku(yetki[7..], out var kod))
                return Results.Unauthorized();
            return kod is null ? Results.NoContent() : Results.Json(kod);
        });
        await uygulama.StartAsync().ConfigureAwait(false);
        Adres = uygulama.Urls.Single();
    }

    public async ValueTask DisposeAsync()
    {
        if (uygulama is null)
            return;
        await uygulama.DisposeAsync().ConfigureAwait(false);
        uygulama = null;
    }
}
