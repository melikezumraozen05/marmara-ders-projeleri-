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
│   ├── Formlar/                     → Ekranlar (AnaForm, ileride diğer formlar)
│   ├── Modeller/                    → Etkinlik, Konser, Tiyatro, Seminer, Katilimci, Bilet, Mekan
│   └── Veri/                        → Veritabanı erişimi (Hafta 2)
├── Veritabani/
│   └── EtkinlikBiletDB.sql          → Tablolar + örnek veri
└── docs/
    ├── 01-roller-ve-akis.md
    ├── 02-sinif-diyagrami.md
    └── 03-er-diyagrami.md
```

## Nasıl çalıştırılır?

1. `Veritabani/EtkinlikBiletDB.sql` dosyasını SQL Server Management Studio'da ya da Visual Studio'daki **SQL Server Object Explorer** penceresinde `(localdb)\MSSQLLocalDB` sunucusuna bağlanarak çalıştırın. Script `EtkinlikBiletDB` veritabanını, tabloları ve örnek verileri oluşturur.
2. `EtkinlikBiletYonetimi.sln` dosyasını Visual Studio 2022 ile açın ve **F5** ile çalıştırın.

## Haftalık ilerleme

### Hafta 1 – Analiz ve veritabanı tasarımı ✅
- [x] Roller (organizatör, gişe, katılımcı) ve akış → [docs/01-roller-ve-akis.md](docs/01-roller-ve-akis.md)
- [x] Sınıf diyagramı → [docs/02-sinif-diyagrami.md](docs/02-sinif-diyagrami.md)
- [x] ER diyagramı → [docs/03-er-diyagrami.md](docs/03-er-diyagrami.md)
- [x] SQL scripti: 3 mekan, 8 etkinlik, 10 katılımcı → [Veritabani/EtkinlikBiletDB.sql](Veritabani/EtkinlikBiletDB.sql)
- [x] Çözüm iskeleti

### Hafta 2 – Sınıflar, kurucular ve veri erişimi
- [ ] `VeriTabani` sınıfı ve parametreli sorgular
- [ ] `Katilimci` kurucuları
- [ ] Etkinlik listeleme formu (DataGridView, ekle/güncelle/sil)
- [ ] Mekan tanımlama formu

### Hafta 3 – Kalıtım ve çok biçimlilik
- [ ] `Konser`, `Tiyatro`, `Seminer` sınıflarında `override`
- [ ] Bilet satış formu, `KapasiteDoluException`

### Hafta 4 – Operatörler ve kaynak temizliği
- [ ] `Gelir` sınıfı ve operatörler
- [ ] `IDisposable`, giriş kontrolü ekranı

### Hafta 5 – İş kuralları ve raporlar
- [ ] Doluluk/gelir raporu, katılımcı bilet geçmişi, arama/filtre, doğrulamalar

### Hafta 6 – Test, rapor ve sunum
- [ ] 20 maddelik test senaryosu, rapor, demo
