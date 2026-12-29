using QRCoder;

namespace EtkinlikBiletYonetimi.Hizmetler;

public static class BiletKodu
{
    public static string Oku(string metin)
    {
        string kod = (metin ?? "").Trim().ToUpperInvariant();
        if (!kod.StartsWith("TKT-", StringComparison.Ordinal) || kod.Length is < 5 or > 20
            || kod.Any(karakter => !char.IsAsciiLetterOrDigit(karakter) && karakter != '-'))
            throw new ArgumentException("Geçerli bir bilet QR'ı veya bilet numarası girin.");

        return kod;
    }

    public static byte[] QrOlustur(string biletNo)
    {
        using var veri = QRCodeGenerator.GenerateQrCode(Oku(biletNo), QRCodeGenerator.ECCLevel.M);
        using var qr = new PngByteQRCode(veri);
        return qr.GetGraphic(10);
    }
}
