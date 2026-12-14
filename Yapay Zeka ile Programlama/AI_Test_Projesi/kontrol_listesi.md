# Föy kontrol listesi

**Durum:** Zorunlu özellikler kodda uygulanmıştır. Canlı API erişimi olmayan ortamda API entegrasyon akışı kontrollü sahte yanıtlarla doğrulanmıştır; canlı API isteği için kullanıcının kendi anahtarı gerekir.

## Zorunlu fonksiyonlar

| Fonksiyon | Uygulama |
|---|---|
| `baslik_yaz()` | Düzenli başlık ve menü |
| `kaynak_kodu_oku()` | Dosya varlığı, UTF-8, boş dosya ve okuma hatası |
| `kod_kontrol()` | `ast.parse()` ve satır numaralı `SyntaxError` |
| `test_kodu_uret()` | OpenAI istemcisi, sistem mesajı, test doğrulama ve tek düzeltme |
| `test_dosyasini_kaydet()` | Geçerli test kodunu UTF-8 ile kaydetme |
| `testleri_calistir()` | `subprocess.run()`, stdout, stderr, returncode ve zaman aşımı |
| `test_sonucu_analiz_et()` | Başarı, başarısızlık, hata, atlanan testler ve özet |
| `hata_analizi()` | Başarısız test ve kaynak kodu ile AI'dan neden ve çözüm isteme |
| `rapor_olustur()` | Tarih/saat, sonuç, analiz ve eklemeli kayıt |
| `menu()` / `main()` | Menü, seçim kontrolü, otomatik akış, hedef seçimi |

## TODO – Zorunlu görevler

- [x] Proje klasörü, `main.py` ve `hedef.py` oluşturuldu.
- [x] `hedef.py` varlığı kontrol ediliyor.
- [x] Kaynak UTF-8 ile okunup gösteriliyor.
- [x] `ast.parse()` sözdizimi kontrolü uygulanıyor.
- [x] `SyntaxError` satır numarası ve mesajıyla gösteriliyor.
- [x] Anahtar `OPENAI_API_KEY` ortam değişkeninden okunuyor.
- [x] OpenAI istemcisi oluşturuldu; API hataları yakalanıyor (sahte API ile doğrulandı).
- [x] Sistem mesajı unittest, normal/sınır/hatalı girdi testlerini istiyor.
- [x] AI'dan en az 8 anlamlı test isteniyor; AST'de metot sayısı kontrol ediliyor.
- [x] Yalnızca Python kodu isteyen prompt var.
- [x] `test_uretilen.py` dosyasına yazılıyor.
- [x] Boş test kodu reddediliyor.
- [x] Testler `subprocess` ile çalıştırılıyor.
- [x] stdout ve stderr yakalanıyor.
- [x] Başarılı/başarısız durum açıkça gösteriliyor.
- [x] Başarısız test çıktısı kaynak ve test koduyla AI'ye gönderilecek şekilde uygulanıyor (sahte API ile doğrulandı).
- [x] AI'dan hatanın kaynak kodda mı testte mi olduğu isteniyor.
- [x] `rapor.txt` tarih/saat, test sonucu ve analiz içeriyor.
- [x] 1–9 ve 0 seçeneklerinin tümü menüde bulunuyor.
- [x] 9 seçeneği aşamaları sırayla çalıştırıyor.
- [x] Gerçek çalıştırmada bir başarılı (14/14) ve bir başarısız (13/14) senaryo denendi.
- [x] Kod görevlerine göre fonksiyonlara ayrıldı.

## Geliştirilmiş zorunlu özellikler

- [x] `[OK]`, `[UYARI]`, `[HATA]`, `[AI]` ve `[AŞAMA]` etiketleri.
- [x] Test üretimi başarısızsa sonraki aşamaların durması.
- [x] Sözdizimi hatalı kaynak API'ye gönderilmez.
- [x] API bağlantı hatası yakalanır (uygulama kontrolsüz kapanmaz).
- [x] `returncode` ile sonuç değerlendirmesi.
- [x] Rapor önceki içeriği koruyarak yeni bölüm ekler.
- [x] Tek işlemle analiz → üretim → test → rapor.
- [x] Klavyeden .py dosya adı seçimi.
- [x] Klasörde birden fazla .py dosyası listelenir ve seçilir.
- [x] Başarılı/başarısız/hata sayıları ayrı hesaplanır.
- [x] Rapor çalışma tarih/saatini içerir.
- [x] AI test kodu kayıt öncesi `ast.parse()` kontrolünden geçer.
- [x] Bozuk AI testi için bir kez otomatik düzeltme istenir (sahte API ile doğrulandı).
- [x] Kısa sayısal test özeti üretilir.
- [x] Düzenli terminal ve destekleyen terminallerde renkli çıktı.

## Test kapsaması

| Test türü | Demo testlerinden örnek |
|---|---|
| Normal | `test_normal_siparis` |
| Sınır değer | `test_sifir_indirim`, `test_yuzde_yuz_indirim`, `test_kargo_esigi_tam` |
| Hatalı girdi | `test_negatif_fiyat`, `test_sifir_adet`, `test_negatif_adet`, `test_gecersiz_tur` |
| Geçersiz indirim | `test_negatif_indirim`, `test_yuzden_buyuk_indirim` |
| Ondalıklı | `test_ondalik_fiyat` |
| ValueError | Hatalı girdilerde `assertRaises(ValueError)` |
| Kargo | `test_kargo_esigi_alti`, `test_kargo_esigi_tam`, `test_kargo_esigi_ustu` |
| Büyük değer | `test_buyuk_deger` |

Kanıt: `rapor.txt`, `kanitlar/01_basarili_senaryo.txt`, `kanitlar/02_basarisiz_senaryo.txt`, `kanitlar/03_uygulama_dogrulama.txt`.
