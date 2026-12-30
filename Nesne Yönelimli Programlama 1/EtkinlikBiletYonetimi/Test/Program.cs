using System.Data;
using System.Data.Common;
using System.Net.Http;
using System.Text;
using ClosedXML.Excel;
using EtkinlikBiletYonetimi.Hizmetler;
using EtkinlikBiletYonetimi.Modeller;
using EtkinlikBiletYonetimi.Veri;

static void Bekle(bool kosul)
{
    if (!kosul)
        throw new InvalidOperationException("Beklenen sonuç alınmadı.");
}
static void HataBekle<T>(Action eylem) where T : Exception
{
    try { eylem(); }
    catch (T) { return; }
    throw new InvalidOperationException($"{typeof(T).Name} bekleniyordu.");
}

int gecen = 0;
void Test(string baslik, Action eylem)
{
    eylem();
    Console.WriteLine($"{++gecen:D2} GEÇTİ {baslik}");
}

string yol = args.Length == 0
    ? Path.Combine(Path.GetTempPath(), "etkinlik-denetim-" + Guid.NewGuid().ToString("N"))
    : args[0];
Directory.CreateDirectory(yol);
var db = new VeriTabani(dosyaYolu: Path.Combine(yol, "Denetim.db"));
var etkinlikler = db.SatisEtkinlikleriniListele();
var konser = etkinlikler.OfType<Konser>().First();
var sinema = etkinlikler.OfType<Sinema>().Single();
var seminer = etkinlikler.OfType<Seminer>().First();
var gecmis = etkinlikler.Single(e => e.Tarih < DateTime.Now);
DateTime bugun = DateTime.Today;
Bilet vip = null;

Test("Veri kurulur ve tekrar açıldığında çoğalmaz", () =>
{
    var tekrar = new VeriTabani(dosyaYolu: Path.Combine(yol, "Denetim.db"));
    Bekle(tekrar.MekanlariListele().Rows.Count == 3 && tekrar.EtkinlikleriListele().Rows.Count == 9
         && tekrar.KatilimcilariListele().Rows.Count == 10);
});
Test("Parametreli mekân ekleme", () => Bekle(EkleMekan() > 0));
int mekanId = db.MekanlariListele().Select("Ad = 'Sınama Salonu'").Single().Field<int>("MekanId");
var kucuk = new Konser { Ad = "OOP test", Tur = "Konser", Tarih = bugun.AddDays(1), MekanId = mekanId, Kapasite = 2, TemelFiyat = 40 };
Test("Mekân kapasitesini aşan etkinlik kaydedilmez", () => Bekle(!db.EtkinlikEkle(kucuk)));
kucuk.Kapasite = 1;
Test("Etkinlik eklenir ve güncellenir", () =>
{
    Bekle(db.EtkinlikEkle(kucuk));
    kucuk.EtkinlikId = db.SatisEtkinlikleriniListele().Single(e => e.Ad == kucuk.Ad).EtkinlikId;
    kucuk.TemelFiyat = 45;
    Bekle(db.EtkinlikGuncelle(kucuk));
});
Test("Biletsiz etkinlik silinir", () =>
{
    var kayit = new Konser { Ad = "Silinecek", Tur = "Konser", Tarih = bugun.AddDays(1), MekanId = mekanId, Kapasite = 1 };
    Bekle(db.EtkinlikEkle(kayit));
    Bekle(db.EtkinlikSil(db.SatisEtkinlikleriniListele().Single(e => e.Ad == kayit.Ad).EtkinlikId));
});
Test("İki kurucu ve e-posta doğrulaması", () =>
{
    Bekle(new Katilimci("İki", "iki@example.com").Yas is null);
    Bekle(new Katilimci("Dört", "dort@example.com", "0555", 20).Yas == 20);
    HataBekle<ArgumentException>(() => db.KatilimciEkle(new Katilimci("Geçersiz", "adres")));
    Bekle(db.KatilimciEkle(new Katilimci("Yeni Katılımcı", "yeni@example.com")) == 1);
});
Test("Konser standart ve VIP çok biçimli fiyat", () =>
{
    Etkinlik e = konser;
    Bekle(e.BiletFiyatiHesapla("VIP") == e.BiletFiyatiHesapla("Standart") * 2);
    vip = db.BiletSat(e.EtkinlikId, 1, "VIP", null);
    Bekle(vip.Fiyat == e.TemelFiyat * 2);
});
Test("Seminer öğrenci indirimi", () =>
    Bekle(db.BiletSat(seminer.EtkinlikId, 1, "Ogrenci", null).Fiyat == seminer.TemelFiyat / 2));
Test("Sinema koltuğu ve biçim doğrulama", () =>
{
    HataBekle<ArgumentException>(() => db.BiletSat(sinema.EtkinlikId, 1, "Standart", "Z-99"));
    Bekle(db.BiletSat(sinema.EtkinlikId, 1, "Standart", "a-02").KoltukNo == "A-02");
});
Test("Aynı koltuk ikinci kez satılamaz", () =>
    HataBekle<DbException>(() => db.BiletSat(sinema.EtkinlikId, 2, "Standart", "A-02")));
Test("Kapasite doluyken satış engellenir", () =>
{
    db.BiletSat(kucuk.EtkinlikId, 1, "Standart", null);
    HataBekle<KapasiteDoluException>(() => db.BiletSat(kucuk.EtkinlikId, 2, "Standart", null));
    HataBekle<DbException>(() => db.EtkinlikSil(kucuk.EtkinlikId));
});
Test("Geçmiş etkinliğe satış engellenir", () =>
    HataBekle<InvalidOperationException>(() => db.BiletSat(gecmis.EtkinlikId, 1, "Standart", "A-01")));
Test("QR ve yazdırılabilir bilet PDF", () =>
{
    using var detay = db.BiletDetayi(vip.BiletNo);
    string dosya = Path.Combine(yol, "OrnekBilet.pdf");
    File.WriteAllBytes(Path.Combine(yol, "OrnekQr.png"), BiletKodu.QrOlustur(vip.BiletNo));
    File.WriteAllText(Path.Combine(yol, "BiletNo.txt"), vip.BiletNo);
    DisariAktar.BiletPdf(detay.Rows[0], dosya);
    Bekle(File.ReadAllBytes(dosya).AsSpan(0, 5).SequenceEqual("%PDF-"u8));
});
Test("Yanlış etkinlik ve bilinmeyen bilet reddedilir", () =>
{
    Bekle(db.BiletGirisYap(sinema.EtkinlikId, vip.BiletNo) == GirisSonucu.YanlisEtkinlik);
    Bekle(db.BiletGirisYap(konser.EtkinlikId, "TKT-YOK") == GirisSonucu.Bulunamadi);
});
Test("Eşzamanlı iki okutma tek giriş üretir", () =>
{
    var sonuclar = Enumerable.Range(0, 2).AsParallel()
        .Select(_ => db.BiletGirisYap(konser.EtkinlikId, vip.BiletNo)).ToArray();
    Bekle(sonuclar.Count(s => s == GirisSonucu.Onaylandi) == 1 &&
         sonuclar.Count(s => s == GirisSonucu.Kullanilmis) == 1);
});
Test("Günlük ve sinema satışları ile toplu rapor dışa aktarımı", () =>
{
    using var gunluk = db.SatisRaporu(bugun, bugun.AddDays(1));
    using var sinemaSatisi = db.SatisRaporu(bugun, bugun.AddDays(1), "Sinema");
    Bekle(gunluk.Rows.Count > sinemaSatisi.Rows.Count && sinemaSatisi.Rows.Count == 2);
    using var toplu = GiseRaporu.Hazirla(db, bugun);
    using DataTable ozet = toplu.Onizleme();
    string pdf = Path.Combine(yol, "Toplu_Rapor_Ornek.pdf");
    string excel = Path.Combine(yol, "Toplu_Rapor_Ornek.xlsx");
    DisariAktar.RaporPdf(toplu.Bolumler, pdf);
    DisariAktar.RaporExcel(toplu.Bolumler, excel);
    using var kitap = new XLWorkbook(excel);
    Bekle(ozet.Rows.Count == 3 && kitap.Worksheets.Count == 3);
    Bekle(kitap.Worksheet("Günlük satışlar").LastRowUsed().RowNumber() == gunluk.Rows.Count + 3);
    var sinemaSayfasi = kitap.Worksheet("Sinema satışları");
    Bekle(sinemaSayfasi.LastRowUsed().RowNumber() == 5 && sinemaSayfasi.Cell(4, 3).GetString() == "Sinema");
    Bekle(sinemaSayfasi.Cell(4, 7).DataType == XLDataType.Number);
    var dolulukSayfasi = kitap.Worksheet("Doluluk oranları");
    int oranSutunu = dolulukSayfasi.Row(3).CellsUsed().Single(h => h.GetString() == "Doluluk").Address.ColumnNumber;
    var sinemaSatiri = dolulukSayfasi.RowsUsed().Single(s => s.Cell(2).GetString() == "Sinema");
    var oran = sinemaSatiri.Cell(oranSutunu);
    Bekle(Math.Abs(oran.GetDouble() - 0.025) < 0.000001 && oran.Style.NumberFormat.Format == "0.0%");
    Bekle(File.ReadAllBytes(pdf).AsSpan(0, 5).SequenceEqual("%PDF-"u8));
});
Test("Doluluk, filtre ve gelir operatörleri", () =>
{
    using var doluluk = db.DolulukRaporu(bugun, bugun.AddDays(90), "Sinema");
    Bekle(doluluk.Rows.Count == 1 && doluluk.Rows[0].Field<int>("Satilan") == 2
         && doluluk.Rows[0].Field<int>("Kapasite") == 80);
    Bekle(new Gelir(600m) - new Gelir(300m) == new Gelir(300m)
        && new Gelir(150m) + new Gelir(150m) < new Gelir(350m));
    Bekle(SatisTahmini.BugunIcin(db, bugun).Contains("regresyon"));
    doluluk.Columns.Add("Doluluk", typeof(decimal));
    doluluk.Rows[0]["Doluluk"] = 2m / 80m;
    string dosya = Path.Combine(yol, "Doluluk.xlsx");
    DisariAktar.RaporExcel("Doluluk", doluluk, dosya);
    using var excel = new XLWorkbook(dosya);
    var hucre = excel.Worksheet(1).Cell(2, doluluk.Columns.Count);
    Bekle(Math.Abs(hucre.GetDouble() - 0.025) < 0.000001 && hucre.Style.NumberFormat.Format == "0.0%");
});
Test("Katılımcı geçmişi ve PDF/XLSX rapor çıktıları", () =>
{
    using var kayit = db.KatilimciBiletGecmisi(1);
    string excel = Path.Combine(yol, "OrnekRapor.xlsx");
    string pdf = Path.Combine(yol, "OrnekRapor.pdf");
    DisariAktar.RaporExcel("Satış", kayit, excel);
    DisariAktar.RaporPdf("Satış", "Denetim", kayit, pdf);
    using var xlsx = new XLWorkbook(excel);
    Bekle(xlsx.Worksheet(1).Row(2).Cell(1).GetString().StartsWith("TKT-")
         && File.ReadAllBytes(pdf).AsSpan(0, 5).SequenceEqual("%PDF-"u8));
});
Test("Veritabanı yedeği tekrar açılır", () =>
{
    string yedek = Path.Combine(yol, "OrnekVeriYedegi.db");
    db.YedekAl(yedek);
    var geri = new VeriTabani(dosyaYolu: yedek);
    Bekle(geri.BiletDetayi(vip.BiletNo).Rows.Count == 1);
});
string gunluk = Path.Combine(yol, "giris.log");
var girisHizmeti = new GirisHizmeti(db, gunluk);
await using (var mobil = new AndroidGirisKoprusu(girisHizmeti, konser.EtkinlikId))
{
    await mobil.BaslatAsync();
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
    Bilet mobilBilet = db.BiletSat(konser.EtkinlikId, 1, "VIP", null);
    async Task<string> Gonder(string kod) =>
        await (await http.PostAsync($"http://127.0.0.1:{AndroidGirisKoprusu.Port}/giris",
            new StringContent(kod + "|" + mobilBilet.BiletNo, Encoding.UTF8))).Content.ReadAsStringAsync();
    string yanlisKod = mobil.EslesmeKodu == "000000" ? "111111" : "000000";
    string ret = await Gonder(yanlisKod);
    string onay = await Gonder(mobil.EslesmeKodu);
    string tekrar = await Gonder(mobil.EslesmeKodu);
    Test("Mobil köprü, tekrar giriş ve oturum kapanış günlüğü", () =>
    {
        girisHizmeti.OturumKapandi(konser.EtkinlikId);
        Bekle(ret.StartsWith("RET") && onay.StartsWith("ONAY") && tekrar.Contains("daha önce"));
        Bekle(File.ReadLines(gunluk).Count(satir => satir.EndsWith("OturumKapandi")) == 1);
    });
}

Console.WriteLine($"TOPLAM: {gecen} bilet yönetimi senaryosu geçti.");
await HesapDenetimi.Calistir(yol);

int EkleMekan()
{
    db.MekanEkle(new Mekan { Ad = "Sınama Salonu", Adres = "Kampüs", Sehir = "İstanbul", Kapasite = 1 });
    return db.MekanlariListele().Rows.Count;
}
