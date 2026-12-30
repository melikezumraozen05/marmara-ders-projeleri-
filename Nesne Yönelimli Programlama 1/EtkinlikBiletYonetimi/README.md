# Etkinlik ve Bilet Yönetimi

C# Windows Forms ile konser, tiyatro, seminer ve sinema etkinlikleri için gişe uygulaması. Android uygulaması gişe hesabının tek kullanımlık kodunu alır, ayrıca bilet kodunu okur ve giriş sonucunu gösterir.

## Çalıştırma

- **Windows demosu.** Teslim ZIP'ini tamamen ayıkla. `Windows/EtkinlikBiletYonetimi.exe` dosyasını aç. Örnek SQLite veritabanı ilk başarılı gişe girişinde kurulur. Windows paketi 64 bit ve kendi .NET çalışma zamanını içerir.
- **Visual Studio.** `EtkinlikBiletYonetimi.sln` dosyasını aç ve F5'e bas. .NET 8 SDK, Windows Forms iş yükü ve ilk derleme için NuGet erişimi gerekir.
- **SQL Server LocalDB.** Mevcut veritabanı için yalnızca [güncelleme betiğini](Veritabani/Hafta4_6_Guncelleme.sql) çalıştır. İlk kurulumda [tablo ve örnek veri betiğini](Veritabani/EtkinlikBiletDB.sql) kullan. Uygulamayı `--sqlserver` argümanıyla başlat. İlk kurulum betiği tekrar çalıştırılırsa aynı veritabanındaki tablolar sıfırlanır.
- **Android.** APK'yı API 31 veya üstü bir Android Studio sanal cihazına sürükle. [QR, Bluetooth ve biyometri adımları](Android/README.md)

## Visual Studio Form Tasarımcısı

Çözüm Gezgini’nde **EtkinlikBiletYonetimi → Formlar** klasörünü aç. `AnaForm.cs`, `HesapGirisForm.cs`, `BiletSatisForm.cs` veya `GirisKontrolForm.cs` üzerinde **Shift+F7** ile tasarımı, **F7** ile C# kodunu aç. Bir düğmeyi seçip **F4** ile yazısını veya rengini düzenleyebilirsin. Düğmeye çift tıklamak bağlı tıklama metodunu açar.

Formların yerleşimi ilgili `.Designer.cs` dosyalarında tutulur. Formlar tasarımda veritabanı veya telefon bağlantısı açmaz. Veri erişimi ve bağlantılar F5 ile uygulama başlatıldığında çalışır.

## Gişe hesabı ve Android kodu

1. Windows uygulamasını aç ve ilk kullanımda kullanıcı adı ile şifre oluştur.
2. Aynı bilgisayarda Android Studio'dan API 31 veya üstü bir sanal telefon aç. Teslim ZIP'indeki `EtkinlikGise.apk` dosyasını çalışan telefona sürükle. Sanal telefondaki uygulamanın adı **Etkinlik Gişe**.
3. Bilgisayarın verdiği sekiz karakterli eşleştirme kodunu Android'de **Hesap kodu** ekranına yaz. Bilgisayardaki kurtarma kodunu sakla.
4. Hesap adı ve şifre doğrulanınca altı haneli kod Android uygulamasında görünür. O ekranı açık bırak. Kodu bilgisayarda girince gişe paneli açılır. Sonraki girişlerde hesapla telefon zaten eşleşmiş olur.

Hesap dosyası yerel kullanıcı dizininde saklanır. Giriş köprüsü yalnızca yerel adresi dinler ve sanal telefon aynı bilgisayardan bağlanır. Kod iki dakika geçerli ve bir kez kullanılabilir. Bildirim izni açıksa uygulama ayrıca Android bildirimi gösterir. **Bilet okut** düğmesi bilet okuyucuyu açar. Elle bilet numarası girme, Bluetooth ve biyometri okuyucudaki **Elle giriş ve Bluetooth seçenekleri** bölümünde yer alır.

## Altı haftalık kapsam

| Hafta | Uygulama |
|---|---|
| 1 | Roller ve akış, sınıf diyagramı, ER diyagramı, örnek veri ve Windows Forms iskeleti |
| 2 | Parametreli veri erişimi, katılımcı kurucuları, etkinlik ekleme/düzenleme/silme ve mekân kapasitesi |
| 3 | Etkinlik türlerine göre çok biçimli fiyat, koltuk ve kapasite denetimi, bilet satışı |
| 4 | `Gelir` operatörleri, kaynakların `using` ve `DisposeAsync` ile kapanması, bilet giriş kontrolü ve işlem günlüğü |
| 5 | Günlük satış ve sinema raporları, doluluk, katılımcı geçmişi, filtreleme, e-posta ve tarih doğrulama |
| 6 | 20 otomatik senaryo, rapor, veritabanı yedeği ve sunum akışı |
| Ek gereksinimler | Yazdırılabilir QR'lı PDF bilet, Android okuyucu, Bluetooth girişi, cihaz biyometrisi, Excel/PDF raporu ve satış tahmini |

## Sunumda gösterilecek akış

1. **Bilet Satışı** ekranında **Kış Konseri - Akustik Gece** etkinliğini seç. **Standart 350 TL**, **VIP 700 TL**.
2. Bir katılımcı seçip satış yap. **Son biletin çıktısı** üzerinden yazdırılabilir PDF bileti ve QR görselini kaydet.
3. **Giriş Kontrolü** ekranında aynı etkinliği seç. QR görselini yükle ve onayla. Aynı bileti tekrar onaylayınca sistem ikinci girişi reddeder. Android akışını göstereceksen ilk okutmayı mobil uygulamadan yap.
4. **Raporlar** ekranında **Bugün** ve **Sinema satışları** görünümlerini aç. **Etkinlik ve doluluk** raporu etkinlik tarihlerini esas alır. Ctrl ile iki satır seçerek gelirleri karşılaştırabilirsin. **PDF** ve **Excel** düğmeleri ekrandaki raporu dışarı aktarır. Bilet içeren bir raporda satırı seçip **Seçili biletin çıktısı** ile PDF bilet veya QR görseli alabilirsin.
5. **Yedek al** seçeneğiyle SQLite veya SQL Server yedeği al. Satış tahmini son 14 tamamlanmış günün bilet adetleriyle basit doğrusal regresyon kullanır. En az beş ayrı satış günü gerekir.

Üç raporu birlikte almak için **Raporlar → Toplu rapor → Bugün** yolunu kullan. **PDF** başlıkları ve tabloları üç bölümde, **Excel** ise satırları üç çalışma sayfasında kaydeder. Satışlar seçili güne aittir. Doluluk, seçili gün dahil sonraki 30 gündeki etkinlikleri gösterir.

## Proje belgeleri

- [Roller ve akış](docs/01-roller-ve-akis.md)
- [Güncel sınıf ve veritabanı yapısı](docs/04-final-mimari.md)
- [20 senaryo ve canlı demo](docs/05-test-ve-sunum.md)
- [Android kurulumu ve Bluetooth bağlantısı](Android/README.md)

20 bilet yönetimi senaryosu ve hesap doğrulama denetimlerini çalıştırmak için `dotnet run --project Test/Etkinlik.Denetim.csproj` komutunu kullan. Test yeni bir geçici SQLite veritabanı açar. Fiziksel cihaz, emülatör kamerası ve biyometrik arayüz denemeleri ayrıca yapılır.
