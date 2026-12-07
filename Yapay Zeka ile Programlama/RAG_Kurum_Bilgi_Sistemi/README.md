# Kurumsal RAG Bilgi Sistemi

**Yapay Zekâ ile Programlama · Melike Zümra Özen**

Bu komut satırı uygulaması kurgusal bir kurumun çalışma saatleri, izin,
puantaj ve bilgi güvenliği kuralları hakkında soruları yanıtlar. Kurum
belgesinin her maddesi bir arama parçasıdır. Belge 12 madde içerir.

## Windows PowerShell'de çalıştırma

1. ZIP dosyasını çıkarın ve proje klasörünü VS Code'da açın. Terminalde
   `rag.py` dosyasının bulunduğu klasörde olduğunuzu kontrol edin.
2. [Google AI Studio API Keys](https://aistudio.google.com/apikey) sayfasından aldığınız
   Gemini anahtarını PowerShell'de aşağıdaki komutla tanımlayın. Anahtar yazılırken ekranda gizlenir
   ve yalnızca bu PowerShell oturumu için ayarlanır.

   ```powershell
   $env:GEMINI_API_KEY = [System.Net.NetworkCredential]::new('', (Read-Host 'Gemini API anahtarı' -AsSecureString)).Password
   ```

3. Uygulamayı başlatın. `py` bulunamazsa `python rag.py` kullanın.

   ```powershell
   py -3 rag.py
   ```

4. Örneğin “Yıllık izin talebi ne zaman yapılmalıdır?” yazın. Ekranda
   ilgili maddeleri, benzerlik puanlarını, cevabı ve kullanılan kaynak
   numarasını göreceksiniz. Çıkmak için `q` yazın.

Aynı PowerShell penceresi açıkken anahtarı tekrar girmeniz gerekmez. Anahtar
`rag.py` ve `rag_log.txt` dosyalarına yazılmaz. Model erişiminde HTTP 404
alırsanız hesabınızda kullanılabilir modelin kodunu terminalde
`$env:GEMINI_MODEL = 'model-kodu'` ile ayarlayabilirsiniz. HTTP 429, 503 ve
504 durumlarında uygulama hata açıklamasını gösterip yeni soru alır.

## RAG akışı

1. **Parçalama.** `belgeyi_parcala()` boş satırlarla ayrılan kurum maddelerini okur.
2. **Arama.** `kelimelere_ayir()` Türkçe harfleri ve yaygın kelime biçimlerini
   düzenler. `benzerlik_hesapla()`, soru kelimelerinin ağırlıklı kapsamasını
   (%75) ve kosinüs benzerliğini (%25) birleştirir. Belgenin daha az
   maddesinde geçen kelimeler daha yüksek ağırlık alır.
   `ilgili_parcalari_getir()` 0,25'ten düşük puanları eler ve en
   yüksek puanlı en fazla üç parçayı seçer.
3. **Cevap.** `geminiye_sor()` sistem kurallarını, soruyu ve seçilen parçaları
   Gemini'ye gönderir. Gemini yeterli bağlam görürse ilgili maddelerden
   alıntılarla cevap verir. Program cevap ile kaynak metinlerin birebir
   eşleşmesini doğrular. Uygun bağlam bulunamadığında veya Gemini cevabı
   belgedeki alıntılarla doğrulanamadığında “Bu bilgi kurum belgesinde
   bulunmamaktadır.” yazılır. Teknik API hatalarında ayrı hata mesajı gösterilir.
4. **Kayıt.** `sorguyu_kaydet()` her sorguyu, cevabı ve saat dilimi içeren
   zaman damgasını `rag_log.txt` dosyasına ekler.

Bu arama yöntemi ortak kelimelere dayanır. Belgedeki terimlerden farklı bir
ifadeyle sorulduğunda ilgili madde düşük puan alabilir.

## Model ve kütüphaneler

- **Model** `gemini-3.5-flash-lite`. Google Gemini REST API `v1beta`,
  `generateContent` metodu.
- **Python** 3.10 veya üstü. Python 3.12.16 ile doğrulandı.
- **Kütüphaneler** Python standart kütüphanesi (`urllib.request`, `json`,
  `math`, `re`, `os`, `datetime`, `pathlib`). Sürümleri Python ile
  birlikte gelir. Ek paket kurulumu gerekmez.
- [Gemini API başvurusu](https://ai.google.dev/api/generate-content)
  ve [model belgeleri](https://ai.google.dev/gemini-api/docs/models/gemini-3.5-flash-lite).

## Testler ve teslim dosyaları

`py -3 -m unittest -v` komutu otomatik testleri çalıştırır. Testler, 6
belge içi ve 3 belge dışı sorunun yanı sıra doğrulanamayan alıntıyı,
HTTP 503 sonrası devam etmeyi ve anahtar eksikliğini kontrol eder. Anahtar
gerekmeden çalışması için testler Gemini HTTP yanıtını yerelde taklit eder.
Ayrıca Windows PowerShell’de iki canlı Gemini kontrolü yapıldı. Yıllık izin
talebinde kaynak **[04]** gösterildi. Yemek kartı sorusunda ziyaretçi kartı
maddesi aramada bulundu ve uygulama standart “Bu bilgi kurum belgesinde
bulunmamaktadır.” cevabını verdi.

| Dosya | İçerik |
| --- | --- |
| `rag.py` | Python uygulaması |
| `kurum_belgesi.txt` | 12 maddelik kurgusal kaynak |
| `test_rag.py` | Otomatik testler |
| `rag_log.txt` | Dokuz yerel test sorgusunda uygulamanın ürettiği günlük |
| [RAG_Test_Raporu.pdf](RAG_Test_Raporu.pdf) | Dokuz yerel test, kaynaklar ve iki canlı doğrulama |
| [Canlı test ekran görüntüsü](ekran_goruntuleri/canli_gemini_testi.png) | İzin talebi ve yemek kartı sorularının canlı sonuçları |
| [ekran_kaydi.mp4](ekran_kaydi.mp4) | Windows PowerShell’de alınan canlı Gemini kaydı. Yıllık izin sorusunda kaynak [04] gösterilir. Yemek kartı sorusunda belgenin yetersiz olduğu belirlenir. |
