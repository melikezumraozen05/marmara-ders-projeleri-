# Yapay Zekâ Destekli Otomatik Birim Test ve Hata Analiz Sistemi

**Ders:** Yapay Zeka ile Programlama | **Öğrenci:** Melike Zümra Özen | **Tarih:** 14 Aralık 2026

## Projenin amacı

Python kaynak kodunu okuyup `ast.parse()` ile doğrulayan, OpenAI ile `unittest` testleri oluşturan, testleri `subprocess` ile çalıştıran ve başarısızlıkları analiz ederek raporlayan bir terminal uygulamasıdır. Föydeki bütün menü seçenekleri ve geliştirilmiş özellikler uygulanmıştır. Canlı API erişimi olmayan ortamlar için ayrıca **açıkça belirtilen çevrimdışı demo** bulunur; demo, canlı yapay zekâ çağrısı yapmaz.

## Dosyalar

| Dosya | Açıklama |
|---|---|
| `main.py` | Menü, AST kontrolü, OpenAI istemcisi, test üretimi, süreç çalıştırma ve raporlama |
| `hedef.py` | Sipariş, indirim ve kargo kuralları (doğru senaryo) |
| `hedef_hatali.py` | Eğitim amaçlı, 1000 TL sınırında bilinçli hata içeren örnek |
| `test_uretilen.py` | Uygulamanın demo çalıştırmasında ürettiği 14 unittest metodu; yeni üretimde güncellenir |
| `rapor.txt` | İki gerçek demo çalıştırmasının sonuçları; yeni kayıtlar sona eklenir |
| `README.txt` | Kısa kullanım açıklaması (föyde istenen dosya) |
| `requirements.txt` | OpenAI Python paketi |
| `ornek_test_sablonu.txt` | API anahtarı olmadan iki örnek hedef için kullanılabilen test şablonu |
| `test_uygulama.py` | Uygulamanın işleyişi için 15 ek doğrulama testi |
| `kontrol_listesi.md` | Föydeki zorunlu maddelerin uygulama karşılıkları |
| `kanitlar/` | Başarılı, başarısız ve uygulama doğrulama çalışmalarının gerçek terminal çıktıları |

## Kurulum ve canlı API modu (Windows PowerShell)

Python 3.10+ gerekir. Terminali `AI_Test_Projesi` klasöründe açın. API modunda paket kurulur:

```powershell
python -m pip install -r requirements.txt
$env:OPENAI_API_KEY = Read-Host "OpenAI API anahtarı"
python main.py
```

Menüden `9` seçildiğinde tüm akış otomatik yürütülür. OpenAI hesabının API erişimi/kotası olmalıdır. Varsayılan model `gpt-4o-mini`; gerekirse `$env:OPENAI_MODEL = "model-adiniz"` ile hesabınızda erişilebilir model seçilebilir. Anahtar kaynak kodda, raporda veya GitHub'da saklanmaz. Anahtarı girerken ekran kaydını kapatın. `OPENAI_API_KEY` bu PowerShell oturumunda geçerlidir.

## API anahtarı olmadan sunum

Demo yalnızca `hedef.py` ile `hedef_hatali.py` için sağlanan bağımsız iş kuralı test şablonunu kullanır. Gerçek OpenAI isteği yapmaz; sonuçlar gerçek `unittest` çalıştırmasıdır. Menüli kullanım:

```powershell
python main.py --demo
```

1. `9` seçeneği ile doğru kaynak dosyayı test edin.
2. `10` ile dosya seçme menüsüne girip `hedef_hatali.py` yazın.
3. Tekrar `9` seçeneği ile başarısız senaryoyu görün. `rapor.txt` iki çalışmayı ayrı bölümlerde tutar.
4. `0` ile çıkın.

Menüsüz kullanım:

```powershell
python main.py --demo --otomatik
python main.py --demo --hedef hedef_hatali.py --otomatik
python -m unittest -v test_uygulama
```

İkinci komut bilinçli hata sebebiyle çıkış kodu 1 verir; bu beklenen sonuçtur. Normal modda klasöre farklı bir .py kaynak koyup menü 10 ile seçebilirsiniz. Yeni oturumda veya kaynak değiştiğinde güvenli biçimde yeniden test üretmek gerekir.

## Menü ve program akışı

| Seçim | İşlev |
|---|---|
| 1 | Kaynak dosyayı UTF-8 ile oku ve göster |
| 2 | `ast.parse()` ile sözdizimi kontrolü |
| 3 | AI ile test üret; test kodunun AST ve metot sayısı kontrolünden sonra kaydet |
| 4 | Bu oturumda üretilen testleri göster |
| 5 | `subprocess.run()` ile `unittest` çalıştır; stdout, stderr ve returncode yakala |
| 6 | Başarılı, başarısız ve hata veren test sayılarını çıkar |
| 7 | Başarısız sonuçlarda kaynak, test ve çıktıyı AI'ye gönder; hata nedenini iste |
| 8 | Raporu oluştur veya mevcut raporu göster |
| 9 | Tüm işlemleri sıralı çalıştır; üretim hatasında sonraki aşamalar durur |
| 10 | Klasördeki kaynak .py dosyalarından ad veya numarayla seçim yap |
| 0 | Çıkış |

`Kaynak oku → AST kontrolü → test üret → AST ve ≥8 metot kontrolü → kaydet → subprocess/unittest → sonuç analizi → hata analizi → rapor`

Geçersiz veya boş AI cevabında otomatik düzeltme bir kez istenir. Yeniden başarısız olursa dosya yazılmaz ve akış durur. API, dosya, sözdizimi ve süreç hataları kontrol edilir. Test sonuçları önceki raporu ezmeden eklenir. Sadece güvenilen kaynak/test kodunu çalıştırın; subprocess bir güvenlik sandbox'ı değildir. API modunda seçilen kaynak ve test verisi OpenAI'ye gönderilebilir.

## Uygulanan iş kuralları

- Fiyat negatif olamaz; adet pozitif tam sayı olmalıdır. İndirim %0 ile %100 arasında olmalıdır.
- İndirimli ara toplam 1000 TL ve üzerindeyse ücretsiz kargo, aksi halde 50 TL kargo eklenir.
- Sonuç iki ondalık basamağa yuvarlanır. Geçersiz girdiler `ValueError` oluşturur.
- Hatalı senaryoda ücretsiz kargo koşulu bilerek `>=` yerine `>` kullanır.

## Gerçek çalışma sonuçları

| Senaryo | Toplam | Başarılı | Başarısız | Hata | returncode |
|---|---:|---:|---:|---:|---:|
| `hedef.py` (demo) | 14 | 14 | 0 | 0 | 0 |
| `hedef_hatali.py` (demo) | 14 | 13 | 1 | 0 | 1 |
| Uygulama doğrulama testleri | 15 | 15 | 0 | 0 | 0 |

**Başarısızlığın yorumu:** Tam 1000 TL'lik siparişte 1000 TL beklenirken 1050 TL hesaplanır. Kaynak koddaki `>` karşılaştırması sebebiyle kargo yanlış eklenir. `>= 1000` kullanılması hatayı düzeltir; test iş kuralı ile uyumludur. Demo raporunda bu açıklamanın yerel olduğu açıkça yazılır.

**Doğrulama sınırı:** Bu ortamda canlı OpenAI API anahtarı olmadığı için gerçek ağ çağrısı yapılmadı. API istemcisi, istek içeriği, başarısız bağlantı yakalama, hatalı cevabı bir kez düzeltme ve hata analizi istek akışı kontrollü sahte API yanıtlarıyla test edildi. Demo çıktıları ise gerçek süreç yürütmeleridir; canlı API sonucuyla karıştırılmamalıdır.

OpenAI Python istemcisi için referans: [Chat Completions API](https://developers.openai.com/api/reference/python/resources/chat/subresources/completions/methods/create).
