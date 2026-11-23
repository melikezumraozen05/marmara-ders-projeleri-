# Prompt Mühendisliği Deney Seti

**Ders:** Yapay Zeka ile Programlama  
**Proje durumu:** Araştırma ve planlama aşaması (uygulama ve deney sonuçları henüz tamamlanmadı)  
**Önerilen ileri aşama:** PromptLab — Prompt Deney, Maliyet ve Versiyon Yönetim Sistemi

## 1. Projenin amacı

Bu çalışmanın amacı, farklı prompt (istem) yazma tekniklerini yalnızca metin örnekleriyle değil, **tekrarlanabilir deneyler** üzerinden karşılaştırmaktır. Promptların yanıt kalitesi, doğruluk, yanıt süresi, token kullanımı ve maliyet açısından nasıl değiştiği araştırılacaktır. Ayrıca prompt şablonları, güncelleme, versiyon kontrolü ve eski sürüme dönüş ele alınacaktır.

**Temel araştırma sorusu:** Bir prompt değiştirildiğinde cevap kalitesi artarken maliyet ve yanıt süresi nasıl etkileniyor; yeni sürüm gerçekten daha iyi mi?

> Bu README, hocanın inceleyebilmesi için hazırlanmış **araştırma konu listesi ve uygulama planıdır**. Buradaki ölçümler, deneyler gerçekleştirilmeden elde edilmiş sonuçlar olarak sunulmamaktadır.

## 2. Araştırılacak konular

| No | Konu | Araştırma ve uygulama hedefi |
|---|---|---|
| 1 | Prompt mühendisliğine giriş | Prompt, sistem talimatı, bağlam, model ve çıktı kavramları |
| 2 | Prompt teknikleri | Zero-shot, few-shot, rol tabanlı, açık kısıt ve yapılandırılmış çıktı istemleri |
| 3 | Prompt şablonları | Değişkenli (`{konu}`, `{hedef_kitle}`, `{format}`) yeniden kullanılabilir şablonlar |
| 4 | Prompt güncelleme | V1 temel prompttan V2/V3 sürümlerine kontrollü iyileştirme |
| 5 | Versiyon kontrolü | Git/GitHub commit geçmişi, değişiklik açıklamaları, sürüm karşılaştırması |
| 6 | Değişiklik analizi | Prompt metnindeki farkın kalite, maliyet ve süreye etkisi |
| 7 | Token analizi | Girdi, çıktı, varsa düşünme ve önbellek tokenlarının takibi |
| 8 | Maliyet analizi | Modelin güncel tarifesine göre istek başına ve toplam tahmini ücret |
| 9 | A/B testleri | Aynı test kümesi üzerinde iki prompt sürümünün karşılaştırılması |
| 10 | Yanıt kalitesi ve doğruluk | Referans cevap, otomatik test ve açık puanlama ölçütleri |
| 11 | Performans | Yanıt süresi, başarısız API çağrıları, tekrarlar ve istikrar |
| 12 | Hata ve regresyon testi | Bir değişikliğin eski başarılı örnekleri bozup bozmadığının kontrolü |
| 13 | Prompt güvenliği | Prompt injection, gizli anahtar ve kişisel veri riskleri |
| 14 | Optimizasyon | Kalite–maliyet–süre dengesiyle uygun sürüm seçimi |
| 15 | Raporlama ve görselleştirme | CSV/JSON sonuç kayıtları, tablolar ve karşılaştırma grafikleri |
| 16 | Sürüm geri alma (rollback) | Kötüleşen yeni sürümden son başarılı sürüme dönme |

**Öncelik:** 1–12 ile 15 zorunlu hedef olarak planlanmıştır; 13, 14 ve 16 çalışmayı güçlendiren genişletmelerdir. Bu sınıflandırma hocanın resmî rubriği değil, proje önerisidir.

## 3. Prompt şablonu örneği

**Şablon:**

```text
Sen {rol} olarak hareket et.
Görev: {gorev}
Hedef kitle: {hedef_kitle}
Kısıt: {kisit}
Çıktıyı {cikti_formati} biçiminde üret.
```

Bu şablon kullanıcının verdiği değişkenlerle doldurulabilir. Şablonun sabit kısmı ile kullanıcı girdisi ayrı tutulacak; girilen içerik güvenilir üst düzey talimat sayılmayacaktır. Her şablona benzersiz kimlik ve sürüm eklenecektir.

## 4. Sürüm yönetimi örneği

| Sürüm | Değişiklik | Hipotez | Kontrol |
|---|---|---|---|
| V1 | Basit görev cümlesi | Temel performans ölçülebilir | İlk test sonuçları |
| V2 | Açık hedef, kısıt ve çıktı formatı | Biçim hataları azalabilir | Aynı testlerde biçim doğruluğu |
| V3 | Az sayıda giriş/çıkış örneği | Bazı görevlerde doğruluk artabilir | Aynı testlerde doğruluk + token maliyeti |

Her değişiklikte **hangi satırın neden değiştiği**, test tarihi, model adı, parametreler, test kümesi sürümü ve ölçüm sonuçları kayıt altına alınacaktır. Git commitleri geçmişi gösterir; uygulama ayrıca hangi prompt sürümünün kullanıldığını sonuç kayıtlarında tutar.

Örnek sürüm kayıt alanları: `prompt_id`, `prompt_version`, `change_note`, `model`, `dataset_version`, `created_at`, `status` (`draft`, `tested`, `approved`).

## 5. Maliyet ve token hesabı

İstek başına tahmini **yalnızca metin token maliyeti** (ilgili model tarifesine göre):

```text
tahmini_ucret = (girdi_token / 1_000_000) * girdi_birim_fiyat
              + (cikti_token / 1_000_000) * cikti_birim_fiyat
```

- Bu basitleştirilmiş formül yalnızca standart girdi/çıktı ücretleri için uygundur; düşünme tokenları, önbellek, araç kullanımı ve diğer ücret kalemleri varsa modelin güncel fiyatlama kurallarına göre ayrıca hesaba katılmalıdır.
- Ücretsiz API katmanında, ücretli katmanda ve model seçeneklerinde farklı sınırlar bulunabilir; proje çalıştırılmadan önce güncel resmi fiyat sayfası kontrol edilecektir.
- API çağrısı sonrası sağlayıcının bildirdiği kullanım verisi kaydedilecektir; yalnızca metindeki karakter sayısından token tahminine güvenilmeyecektir.
- Deneylere **maksimum istek** ve **bütçe üst sınırı** konulacaktır. Ücretsiz kullanım gerçek parasal ücret 0 olabilir; yine de kaynak tüketimi için token sayıları raporlanacaktır.
- Her deney için girdi tokenı, çıktı tokenı, gerekiyorsa düşünme/önbellek tokenı, süre, fiyat sürümü ve tahmini maliyet saklanacaktır.

## 6. Deney yöntemi

İlk hedef: **15 test vakası × 3 prompt sürümü × 2 tekrar = 90 API isteği**. Bu yalnızca planlanan üst düzey deney tasarımıdır; API kotası ve bütçeye göre düşürülebilir.

Örnek görev grupları:

1. **Bilgi çıkarımı:** Kısa bir metinden belirli alanları JSON biçiminde çıkarma (alan doğruluğu, geçerli JSON).
2. **Metin sınıflandırma:** Sentetik müşteri mesajlarını kategorilere ayırma (doğru sınıf oranı).
3. **Kod üretimi:** Küçük Python fonksiyonları yazdırma (hazır birim testlerinden geçenlerin oranı; üretilen kod güvenli yalıtım olmadan çalıştırılmayacak).

**Adil karşılaştırma kuralları:** Aynı model ve model sürümü (mümkün olduğunca sabitlenmiş), aynı test verisi, aynı görev, aynı sıcaklık/üretim ayarları ve aynı değerlendirme ölçütü kullanılır. Yalnız prompt sürümü değiştirilir. Çıktılar değişken olabildiği için testler tekrar edilir. Model sürümü veya fiyat tarifesi değişirse sonuçlar ayrıca etiketlenir.

**Ölçümler:**

- `accuracy` / görev başarısı: referans sonuç veya otomatik kontrolle
- `format_pass_rate`: istenen JSON/çıktı biçimine uyma yüzdesi
- `latency_seconds`: isteğin başından yanıtın tamamına kadar geçen süre
- `input_tokens`, `output_tokens`, varsa `thinking_tokens` ve `cached_tokens`
- `estimated_cost_usd`: seçilen modelin kayıtlı fiyat tablosuyla hesaplanan tahmini maliyet
- `error_type`: kota, ağ, cevap biçimi veya test hatası

**Karar kuralı (öneri):** Önce minimum doğruluk/biçim eşiği; eşiği sağlayanlar arasında daha düşük maliyet ve kabul edilebilir yanıt süresi. En kısa yanıt veya en düşük token sayısı tek başına 'en iyi' kabul edilmeyecektir.

## 7. Planlanan GitHub klasör yapısı

```text
Prompt_Muhendisligi_Deney_Seti/
├── README.md                 # Konu listesi ve araştırma planı (bu dosya)
├── prompts/                 # Sürümlü prompt şablonları (planlanan)
├── datasets/                # Sentetik test soruları ve referans cevaplar
├── src/                     # API, şablon, deney, maliyet ve sürüm modülleri
├── tests/                   # Otomatik doğrulama testleri
├── results/                 # CSV / JSON ölçüm çıktıları
├── reports/                 # Grafikler ve değerlendirme raporu
├── requirements.txt         # Python bağımlılıkları
├── .env.example             # Anahtar içermeyen yapılandırma örneği
└── .gitignore               # .env, anahtarlar ve geçici dosyalar hariç
```

Bu klasörlerin **henüz oluşturulduğu veya çalışan kod içerdiği iddia edilmemektedir**; sonraki aşamaların hedef yapısıdır.

## 8. Geliştirme aşamaları

### Aşama 1 — Araştırma ve konu seçimi
- [x] Konu kapsamı, araştırma sorusu ve deney planı tanımlandı.
- [ ] Akademik/teknik kavramları kısa kaynak notlarına dönüştür.
- [ ] Test vakalarını ve referans cevapları kesinleştir.

### Aşama 2 — Deney seti
- [ ] Gemini API ile güvenli bağlantı kur.
- [ ] Prompt şablonlarını ve sürümlerini dosyalara yerleştir.
- [ ] Deney koşucusu ve hata yönetimini yaz.
- [ ] Token, süre, maliyet ve doğruluk ölçümlerini kaydet.
- [ ] Aynı testleri her sürümde tekrar et; sonuçları tablo/grafikle karşılaştır.
- [ ] `README`, ekran görüntüleri ve sonuç raporunu tamamla.

### Aşama 3 — Olası bitirme projesi (hocanın değerlendirmesine bağlı)
- [ ] Streamlit üzerinden prompt şablonu düzenleme ekranı.
- [ ] Yeni sürüm oluşturma, eski sürümleri görüntüleme ve karşılaştırma.
- [ ] Tek tıkla deney çalıştırma, maliyet tahmini ve sonuç paneli.
- [ ] En başarılı sürümü seçme ve gerektiğinde geri alma.
- [ ] Kullanım raporu ve dışa aktarma.

## 9. Araçlar

- **Python:** test otomasyonu, veri işleme ve maliyet hesabı.
- **Gemini API (`google-genai`):** model yanıtları ve token kullanım bilgileri.
- **Git/GitHub:** kod ve prompt değişiklik geçmişi.
- **CSV/JSON + pandas:** deney çıktıları.
- **Matplotlib veya Plotly:** grafikler.
- **Streamlit (bitirme aşamasında):** web arayüzü.

Langfuse gibi profesyonel prompt yönetimi ürünleri ayrıca araştırılabilir; ancak ders projesinin ilk aşaması için ücretli ek platform zorunlu değildir.

## 10. Güvenlik, sınırlamalar ve bilimsel dürüstlük

- API anahtarları `.env` içinde yerel olarak tutulacak; GitHub'a yüklenmeyecektir.
- Gerçek kişisel veriler yerine sentetik örnekler kullanılacaktır.
- Prompt injection riski ve güvenilmeyen girdilerin talimatlara dönüşmesi değerlendirilecektir.
- Deney sonuçları gerçek API yanıtlarından üretilecek; temsili veriler sonuç diye sunulmayacaktır.
- Fiyatlar ve model sürümleri zamanla değişebilir; her raporda kontrol tarihi yazılacaktır.
- LLM cevapları değişken olduğundan bir sürümün tek denemede daha iyi çıkması genellenmeyecektir.

## 11. Kaynaklar (23 Kasım 2026 tarihinde araştırıldı)

1. Google Gemini API — Token sayımı: https://ai.google.dev/gemini-api/docs/tokens
2. Google Gemini API — Güncel fiyatlandırma: https://ai.google.dev/gemini-api/docs/pricing
3. OpenAI — Prompt engineering: https://developers.openai.com/api/docs/guides/prompt-engineering
4. OpenAI — Promptları kod içinde sürümleme ve Git ile değerlendirme: https://developers.openai.com/api/docs/guides/prompting/migrate-from-prompt-object
5. Langfuse — Prompt versiyon kontrolü: https://langfuse.com/docs/prompt-management/features/prompt-version-control
6. Langfuse — Prompt CI/CD, test ve geri dönüş: https://langfuse.com/resources/engineering/prompt-cicd
7. GitHub — Git nedir: https://docs.github.com/en/get-started/using-git/about-git
8. OWASP — LLM prompt injection: https://genai.owasp.org/llm2026/llm012026-prompt-injection/

---

**Not:** Bu belge uygulama tamamlanmış gibi gösterilmeden araştırma ve proje önerisi olarak hazırlanmıştır. Bitirme projesine dönüşüm, ortaya çıkacak deney sonuçlarına ve ders hocasının değerlendirmesine bağlıdır.
