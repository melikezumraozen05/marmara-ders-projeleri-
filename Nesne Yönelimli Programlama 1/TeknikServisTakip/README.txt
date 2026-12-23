TEKNİK SERVİS TAKİP
C# Windows Forms • .NET Framework 4.8 • SQLite

ÇALIŞTIRMA
1. Teslim ZIP'ini bir klasöre tamamen çıkarın.
2. TeknikServisTakip.sln dosyasını Windows'ta Visual Studio 2022 ile açın.
3. ".NET masaüstü geliştirme" iş yükü ve .NET Framework 4.8 hedefleme
   paketi kurulu olmalıdır. İlk derlemede NuGet, SQLite paketini indirir.
4. F5 ile çalıştırın. SQLite dosyası ilk açılışta otomatik oluşturulur:
   %LOCALAPPDATA%\TeknikServisTakip\teknik_servis.sqlite
   Tablo ve tetikleyici betiği: DataAccess\Veritabani.sql.
   Uygulamanın ilk açılışında iki örnek personel gelir. Ekran kaydındaki
   müşteri ve iş emirleri demonstrasyon için kullanılan örnek verilerdir.

KULLANIM
• Müşteriler: Ad soyad ve telefon ile müşteri kaydedin.
• Yeni İş Emri: Müşteri ile personeli seçin. Bilgisayar için RAM,
  telefon için işletim sistemi girin. Arıza en az 10 karakter olmalı.
  Ücreti 0 veya daha büyük bir tutar olarak yazın (örnek: 1250,50).
• İş Emri Takip: Duruma, müşteri adına veya seri numarasına göre
  filtreleyin. Bir satır seçin, yeni durumu ve yapılan işlemi yazıp
  Güncelle'ye basın. Durum kartları tüm kayıtların toplamını gösterir.

SINIFLAR VE KODDA GÖSTERİLECEK YERLER
• Kisi → Musteri ve Personel: AdSoyad ve Telefon private alanlara
  property üzerinden erişir. Parametresiz Kisi, this(...) ile diğer
  constructor'a gider. Alt sınıflar base(...) çağırır.
• Cihaz → Bilgisayar ve Telefon: SeriNo yalnızca sınıf içinde atanır.
  Alt sınıflar BilgiGetir() metodunu override eder. FrmTakip aynı
  List<Cihaz> üzerinden çağırır. IBakimYapilabilir, seçilen cihaz için
  bakım önerisini gösterir.
• IsEmri: Müşteri, cihaz ve personel nesnelerini bir araya getirir.
  Arıza ve ücret property'lerde doğrulanır. DurumDegistir geçişi ve
  yapılan işlemi kontrol eder. Durum ve cihaz türü enum ile yönetilir.
• FinalizerOrnegi: Debug derlemesinde oluşturulan eğitim örneği.
  Finalizer'ın ne zaman çalışacağı garanti edilmez.
• Veritabani: Parametreli INSERT, SELECT ve UPDATE yürütür.
  Cihaz ve iş emri aynı transaction içinde kaydedilir. Bir adım
  başarısız olursa iki kayıt da geri alınır. Using bağlantıyı kapatır.

SUNUMDA KISA DENEME
Bir müşteri ve bilgisayar iş emri kaydedin. Aynı seri numarasıyla
yeniden kayıt deneyin. Takipte Tamamlandı seçip yapılan işlem alanını
boş bırakın. Ardından alanı doldurup kaydedin. Tamamlanan kaydı tekrar
Bekliyor yapmayı deneyin. Son olarak uygulamayı kapatıp açarak kaydın
korunduğunu gösterin.

Teslim klasöründe üç ekran görüntüsü, ekran kaydı ve işaretli TODO sayfası bulunur.
