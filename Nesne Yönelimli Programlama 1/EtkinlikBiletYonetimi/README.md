# Etkinlik ve Bilet Yönetimi

**Ders:** Nesne Yönelimli Programlama  
**Öğrenci:** Melike Zümra Özen

Konser, tiyatro ve seminer etkinliklerinde kapasiteyi, bilet satışını ve katılımcı kaydını yöneten, gelir hesaplayan bir Windows Forms uygulaması.

## Kullanılan teknolojiler

- C# / .NET 8 / Windows Forms
- SQL Server (Visual Studio ile gelen LocalDB yeterli)

## Klasör yapısı

```
EtkinlikBiletYonetimi/
├── EtkinlikBiletYonetimi.sln        → Visual Studio çözüm dosyası
├── EtkinlikBiletYonetimi/           → C# projesi
│   ├── Program.cs
│   ├── Formlar/                     → AnaForm, EtkinlikForm, MekanForm ve BiletSatisForm
│   ├── Modeller/                    → Etkinlik, Konser, Tiyatro, Seminer, Katilimci, Bilet, Mekan
│   └── Veri/                        → VeriTabani ve parametreli sorgular
├── Veritabani/
│   └── EtkinlikBiletDB.sql          → Tablolar + örnek veri
└── docs/
    ├── 01-roller-ve-akis.md
    ├── 02-sinif-diyagrami.md
    └── 03-er-diyagrami.md
```

## Nasıl çalıştırılır?

1. `Veritabani/EtkinlikBiletDB.sql` dosyasını SQL Server Management Studio'da ya da Visual Studio'daki **SQL Server Object Explorer** penceresinde `(localdb)\MSSQLLocalDB` sunucusuna bağlanarak çalıştırın. Betiği ilk kurulumda çalıştırın. `EtkinlikBiletDB` zaten kuruluysa bu adımı atlayın. Betik yeniden çalıştırıldığında tabloları ve verileri sıfırlar.
2. `EtkinlikBiletYonetimi.sln` dosyasını Visual Studio 2022 ile açın ve **F5** ile çalıştırın. Visual Studio’da **.NET masaüstü geliştirme** iş yükü ve .NET 8 SDK kurulu olmalı. Proje, `Microsoft.Data.SqlClient` paketini NuGet üzerinden indirir.

## İkinci haftada uygulamayı deneme

1. Ana menüde **Mekânlar**'ı aç. Ad, adres, şehir ve kapasite girip yeni bir mekân ekle.
2. **Etkinlikler**'i aç. Yeni mekânı seç ve kapasiteyi aşmadan bir deneme etkinliği ekle.
3. Etkinliği listeden seç, düzenle ve **Güncelle**'ye bas. Ardından deneme etkinliğini seçip sil. Satılmış bileti bulunan bir etkinlik silinemez.

## Bilet satışını gösterme

1. **Bilet Satışı** ekranını aç. Örnek verilerden **Kış Konseri - Akustik Gece** etkinliğini ve bir katılımcıyı seç. Standart fiyat 350 TL, VIP fiyat 700 TL görünür.
2. Bir seminerde **Öğrenci** seçince temel fiyat yarıya iner. Tiyatroda standart fiyat kullanılır ve seçilen koltuk kapasitenin içinde olmalıdır. Bir sırada 20 koltuk vardır. Koltuk numarası `A-01` biçiminde girilir ve aynı etkinlikte ikinci defa satılamaz.
3. **Bilet sat** ile kayıt oluşur ve bilet numarası görünür. Dolu kapasiteyi göstermek için yeni bir etkinliği 1 kişi kapasiteli tanımla. İlk satıştan sonra ikinci satış kapasite uyarısı verir.

## Haftalık ilerleme

### Hafta 1 – Analiz ve veritabanı tasarımı ✅
- [x] Roller (organizatör, gişe, katılımcı) ve akış → [docs/01-roller-ve-akis.md](docs/01-roller-ve-akis.md)
- [x] Sınıf diyagramı → [docs/02-sinif-diyagrami.md](docs/02-sinif-diyagrami.md)
- [x] ER diyagramı → [docs/03-er-diyagrami.md](docs/03-er-diyagrami.md)
- [x] SQL scripti: 3 mekan, 8 etkinlik, 10 katılımcı → [Veritabani/EtkinlikBiletDB.sql](Veritabani/EtkinlikBiletDB.sql)
- [x] Çözüm iskeleti

### Hafta 2 – Sınıflar, kurucular ve veri erişimi
- [x] `VeriTabani` sınıfı ve parametreli sorgular
- [x] `Katilimci` kurucuları
- [x] Etkinlik listeleme formu (DataGridView, ekle/güncelle/sil)
- [x] Mekan tanımlama formu

### Hafta 3 – Kalıtım ve çok biçimlilik
- [x] `Etkinlik` taban sınıfı ve `Konser`, `Tiyatro`, `Seminer` alt sınıfları
- [x] `virtual` fiyat ve kapasite metotları, alt sınıflarda `override`
- [x] Bilet satış formunda `List<Etkinlik>` ile çok biçimli fiyat hesabı
- [x] Dolu etkinlikte `KapasiteDoluException`

### Hafta 4 – Operatörler ve kaynak temizliği
- [ ] `Gelir` sınıfı ve operatörler
- [ ] `IDisposable`, giriş kontrolü ekranı

### Hafta 5 – İş kuralları ve raporlar
- [ ] Doluluk/gelir raporu, katılımcı bilet geçmişi, arama/filtre, doğrulamalar

### Hafta 6 – Test, rapor ve sunum
- [ ] 20 maddelik test senaryosu, rapor, demo
