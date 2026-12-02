# Kütüphane Otomasyonu

Nesne Yönelimli Programlama 1 dersi için C#, Windows Forms (.NET 8) ve SQLite ile geliştirdiğim masaüstü uygulaması. Kütüphanedeki kitapları, üye kayıtlarını ve ödünç işlemlerini tek uygulamada yönetiyor.

| Form | Yapılabilen işlemler |
| --- | --- |
| Ana Form | Diğer dört forma geçiş |
| Kitap İşlemleri | Kitap ekleme, silme, güncelleme ve ad, yazar veya kategoriyle arama |
| Üye İşlemleri | Üye kaydetme ve listeleme |
| Ödünç İşlemleri | Üyeye kitap verme, iade alma ve mevcut adedi takip etme |
| Raporlar | Ödünç geçmişini tarih ve duruma göre filtreleme, en çok ödünç alınan kitapları sıralama |

## Nasıl çalıştırılır?

1. [Proje ZIP’ini](Kutuphane_Otomasyonu.zip) indirip ayıklayın.
2. `KutuphaneOtomasyonu.sln` dosyasını Visual Studio’da açın. .NET 8 SDK ve **.NET masaüstü geliştirme** iş yükü gerekir.
3. **F5** ile çalıştırın. İlk açılışta SQLite veritabanı ve `Kitaplar`, `Uyeler`, `Oduncler` tabloları otomatik oluşturulur.

## Kod ve örnek deneme

`Modeller.cs` dosyasında `Kitap`, `Uye` ve `Odunc` sınıfları bulunur. Bu sınıfların kurucuları (constructor), yeni nesnelere formdan gelen başlangıç bilgilerini atar. `Veritabani.cs` dosyası kayıt ve rapor sorgularını yönetir.

İki kopyası olan bir kitap ve bir üye ekleyin. Kitabı üyeye ödünç verince mevcut adet 1’e düşer, iade alınca 2’ye çıkar. Kaydı **Raporlar** ekranında **İade edilen** filtresiyle ve **En Çok Ödünç Alınan Kitaplar** sekmesinde görebilirsiniz.

## Ekran görüntüsü

![Kitap İşlemleri ekranında kayıtlı bir kitap](kutuphane_otomasyonu_1.png)
