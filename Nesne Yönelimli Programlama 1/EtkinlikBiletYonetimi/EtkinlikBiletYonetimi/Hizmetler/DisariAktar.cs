using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EtkinlikBiletYonetimi.Hizmetler;

public static class DisariAktar
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public static void BiletPdf(DataRow bilet, string dosya)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        string no = bilet.Field<string>("BiletNo")!;
        byte[] qr = BiletKodu.QrOlustur(no);
        Document.Create(doc => doc.Page(sayfa =>
        {
            sayfa.Size(PageSizes.A6);
            sayfa.Margin(18);
            sayfa.DefaultTextStyle(x => x.FontSize(10));
            sayfa.Content().Column(col =>
            {
                col.Spacing(6);
                col.Item().Text(bilet.Field<string>("Etkinlik")).Bold().FontSize(17);
                col.Item().Text($"{bilet.Field<DateTime>("Tarih"):dd.MM.yyyy HH:mm}  |  {bilet["Mekan"]}");
                col.Item().Text($"{bilet["Kategori"]}  |  Koltuk {BosIseTire(bilet["KoltukNo"])}");
                col.Item().Text(bilet.Field<decimal>("Fiyat").ToString("C2", Turkce));
                col.Item().PaddingTop(8).AlignCenter().Width(115).Height(115).Image(qr).FitArea();
                col.Item().AlignCenter().Text(no).Bold();
                col.Item().AlignCenter().Text("QR kodunu etkinlik girişinde okutun.").FontSize(9);
            });
        })).GeneratePdf(dosya);
    }

    public static void RaporPdf(string baslik, string donem, DataTable tablo, string dosya) =>
        RaporPdf([new RaporBolumu(baslik, donem, tablo)], dosya);

    public static void RaporPdf(IReadOnlyList<RaporBolumu> bolumler, string dosya)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        Document.Create(doc =>
        {
            foreach (RaporBolumu bolum in bolumler)
                doc.Page(sayfa => RaporSayfasiniYaz(sayfa, bolum));
        }).GeneratePdf(dosya);
    }

    private static void RaporSayfasiniYaz(PageDescriptor sayfa, RaporBolumu bolum)
    {
        DataTable tablo = bolum.Tablo;
        sayfa.Size(PageSizes.A4.Landscape());
        sayfa.Margin(24);
        sayfa.DefaultTextStyle(x => x.FontSize(9));
        sayfa.Header().PaddingBottom(10).Column(col =>
        {
            col.Item().Text(bolum.Baslik).Bold().FontSize(18);
            col.Item().Text(bolum.Donem);
        });
        sayfa.Content().Table(t =>
        {
            t.ColumnsDefinition(sutun =>
            {
                foreach (DataColumn c in tablo.Columns)
                    sutun.RelativeColumn(c.ColumnName is "Etkinlik" or "Katılımcı" or "Bilet no" ? 1.65f : 1);
            });
            t.Header(basliklar =>
            {
                foreach (DataColumn c in tablo.Columns)
                    basliklar.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text(c.ColumnName).Bold();
            });
            foreach (DataRow satir in tablo.Rows)
                foreach (DataColumn sutun in tablo.Columns)
                    t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(5)
                        .Text(Gorunum(satir[sutun], sutun.ColumnName == "Doluluk"));

            if (tablo.Rows.Count == 0)
                t.Cell().ColumnSpan((uint)tablo.Columns.Count).Padding(5).Text("Kayıt bulunamadı.");
        });
        sayfa.Footer().AlignRight().Text(x => x.CurrentPageNumber());
    }

    public static void RaporExcel(string ad, DataTable tablo, string dosya) =>
        RaporExcel([new RaporBolumu(ad, "", tablo)], dosya);

    public static void RaporExcel(IReadOnlyList<RaporBolumu> bolumler, string dosya)
    {
        using var kitap = new XLWorkbook();
        foreach (RaporBolumu bolum in bolumler)
            ExcelSayfasiniYaz(kitap.Worksheets.Add(bolum.Baslik), bolum);
        kitap.SaveAs(dosya);
    }

    private static void ExcelSayfasiniYaz(IXLWorksheet sayfa, RaporBolumu bolum)
    {
        DataTable tablo = bolum.Tablo;
        int baslikSatiri = 1;
        if (bolum.Donem.Length != 0)
        {
            sayfa.Range(1, 1, 1, tablo.Columns.Count).Merge();
            sayfa.Range(2, 1, 2, tablo.Columns.Count).Merge();
            sayfa.Cell(1, 1).Value = bolum.Baslik;
            sayfa.Cell(1, 1).Style.Font.Bold = true;
            sayfa.Cell(2, 1).Value = bolum.Donem;
            baslikSatiri = 3;
        }

        for (int c = 0; c < tablo.Columns.Count; c++)
            sayfa.Cell(baslikSatiri, c + 1).Value = tablo.Columns[c].ColumnName;

        for (int r = 0; r < tablo.Rows.Count; r++)
        {
            var satir = tablo.Rows[r];
            for (int c = 0; c < tablo.Columns.Count; c++)
            {
                var hucre = sayfa.Cell(baslikSatiri + 1 + r, c + 1);
                switch (satir[c])
                {
                    case decimal sayi:
                        hucre.Value = sayi;
                        hucre.Style.NumberFormat.Format = tablo.Columns[c].ColumnName == "Doluluk" ? "0.0%" : "#,##0.00";
                        break;
                    case int adet: hucre.Value = adet; break;
                    case DateTime tarih: hucre.Value = tarih; hucre.Style.DateFormat.Format = "dd.mm.yyyy hh:mm"; break;
                    case bool giris: hucre.Value = giris ? "Evet" : "Hayır"; break;
                    case string metin: hucre.Value = metin; break;
                }
            }
        }

        sayfa.Row(baslikSatiri).Style.Font.Bold = true;
        sayfa.SheetView.FreezeRows(baslikSatiri);
        sayfa.Range(baslikSatiri, 1, baslikSatiri + tablo.Rows.Count, tablo.Columns.Count).SetAutoFilter();
        sayfa.Columns().AdjustToContents(8, 48);
    }

    private static string Gorunum(object deger, bool yuzde) => deger switch
    {
        DateTime tarih => tarih.ToString("dd.MM.yyyy HH:mm", Turkce),
        decimal sayi => sayi.ToString(yuzde ? "P1" : "N2", Turkce),
        bool durum => durum ? "Evet" : "Hayır",
        _ => BosIseTire(deger)
    };

    private static string BosIseTire(object deger) => deger is null or DBNull ? "–" : Convert.ToString(deger, Turkce)!;
}
