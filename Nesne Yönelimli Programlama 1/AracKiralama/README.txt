ARAÇ KİRALAMA
C# Windows Forms • Kalıtım • SQL Server

ÇALIŞTIRMA

1. ZIP dosyasını bir klasöre çıkarın. AracKiralama.sln dosyasını Visual Studio’da açın.
2. Visual Studio için .NET masaüstü geliştirme iş yükü ve .NET Framework 4.8 hedefleme paketi gerekir.
3. Varsayılan SQL Server adı (localdb)\MSSQLLocalDB, veritabanı adı AracKiralamaDB ve
   kimlik doğrulama yöntemi Windows kimlik doğrulamasıdır. Bu ayar SQL Server Express LocalDB gerektirir.
4. F5 ile başlatın. Uygulama ilk açılışta veritabanını ve tabloları hazırlar.
   İsterseniz aynı AracKiralama\Veritabani\AracKiralamaDB.sql dosyasını
   SQL Server Management Studio’da seçtiğiniz sunucuda çalıştırabilirsiniz.
5. SQL Server Express kullanıyorsanız AracKiralama\App.config dosyasında Data Source değerini
   .\SQLEXPRESS olarak değiştirin. Varsayılan yerel bir SQL Server örneği için Data Source=.
   kullanılabilir. Seçtiğiniz Windows hesabına veritabanına erişim ve ilk kurulum yetkisi verin.

ÖRNEK İŞLEM

1. Araçlar sekmesinde Toyota, Corolla, Beyaz, 2024, 1.250 TL, 4 kapı, Hibrit ve Otomatik değerleriyle
   araç ekleyin. Günlük ücret alanına 1250 yazın. Listeye Müsait durumuyla yeni bir satır gelir.
2. Aracı seçip Seçilen Araçla Devam düğmesine basın. Müşteri alanına Ali Yılmaz, telefon alanına
   05550000000, gün alanına 3 girin. Hesapla düğmesi 3.750,00 TL gösterir.
3. Kirala düğmesine basın. Araç Kirada olur ve işlem Kiralama Geçmişi tablosunda görünür.
4. Geçmişte aktif satırı veya Araçlar sekmesindeki kiradaki aracı seçip Teslim Al düğmesine basın.
   Kiralama Teslim Edildi, araç Müsait olur.

PROJE DOSYALARI

• Arac.cs ortak alanları, kurucuyu ve AracBilgiGetir metodunu içerir.
• Otomobil.cs Arac sınıfından türetilir. Ortak alanlar base ile, yeni alanlar this ile atanır.
  Kiralama ücretinin hesabı KiralamaUcretiHesapla metodunda yapılır.
• Form1.cs ve Form1.Designer.cs ekran akışını ve form düzenini içerir.
• Veritabani.cs parametreli ADO.NET sorgularını yürütür.
  Kiralama ve teslim, araç durumu ve kiralama kaydı beraber güncellenecek şekilde transaction kullanır.
• AracKiralamaDB.sql tabloları ve 1-N ilişkisini oluşturur.
  Benzersiz filtreli indeks bir araç için aynı anda en fazla bir aktif kiralamaya izin verir.

BEŞ EK ÖZELLİK

• Elektrikli otomobillerde %5 indirim.
• En az 7 gün kiralamada %10 indirim. İki indirim uygunsa sırayla uygulanır.
• Araç ve müşteri bilgilerini JOIN ile gösteren kiralama geçmişi.
• Marka veya model adına göre araç arama.
• Sadece müsait araçları gösterme.

DOĞRULAMA VE TESLİM GÖRÜNTÜLERİ

Program derlendi ve gerçek SQL Server 2022 üzerinde test edildi. Toyota için 3.750 TL hesabı,
her iki indirim, marka ve model araması, müsait araç filtresi, kalıcı kiralama geçmişi,
çift kiralama ve çift teslimin engellenmesi, eşzamanlı kiralama ve SQL hatasında işlemin
geri alınması doğrulandı. Standart WinForms görünümünde her iki sekme kontrol edildi.
Windows LocalDB ayarı bu çalışma ortamında ayrıca denenmedi.

Visual Studio’da Form1.cs tasarımını açarak tasarım ekranını görüntüleyin. F5 ile başlatın ve
Visual Studio arkada görünürken araç ekleme, kiralama ve teslim alma ekranlarını kaydedin.
Üç ekran görüntüsünü ve ekran kayıt videosunu EkranKayitlari klasörüne koyun.
