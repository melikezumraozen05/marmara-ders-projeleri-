# PromptLab — Otomatik Prompt İyileştirme ve Performans Analizi
**Ders:** Yapay Zekâ ile Programlama · **Melike Zümra Özen** · 363526821

## Windows'ta açma
1. ZIP dosyasını tümüyle ayıklayın.
2. `PromptLab` klasörünü açıp **BASLAT.bat** dosyasına çift tıklayın.
3. Tarayıcıda http://127.0.0.1:8765 açılır. Açılmazsa adresi tarayıcıya yazın. Siyah terminal penceresini açık bırakın.
4. Kayıtlı gerçek sonuçları incelemek için API anahtarı veya internet gerekmez. Python 3.9+ gerekir; ek paket gerekmez.
5. Alternatif: terminalde `python app.py`. Port meşgulse `python app.py --port 8766`. Çıkmak için terminalde Ctrl+C.

## Türkçe arayüz

Varsayılan görünümde 40 sorunun Türkçe çevirisi, referans cevapların Türkçe karşılıkları, bağlam özetleri ve ilk deneyin istem/yanıt çevirileri bulunur. Özgün İngilizceyi üstteki kutucukla açabilirsiniz. Bu çeviriler sadece sunum katmanıdır; özgün SQuAD verileri, CSV/JSON sonuçları ve İngilizce eşleşme ölçütü değiştirilmemiştir. Yeni deneyin varsayılan istemi Türkçedir; model özgün İngilizce metinden aynen cevap çıkarır. Önceden çevirisi bulunmayan yeni cevaplar özgün haliyle gösterilir.

## Uygulama
- Genel bakış: doğruluk, F1, API yanıt süresi, test tokenları ve soru bazında çıktılar.
- Yeni deney: başlangıç promptu ve geliştirme/test boyutlarını seçme, Gemini'ye canlı istekler, otomatik V2 üretme, ilerleme takibi. API anahtarını uygulamadaki gizli alana girin; anahtar kayıt edilmez. Model erişimi, kota ve ücret hesabınıza bağlıdır. Varsayılan model önceki gerçek deneyde kullanılan `gemini-3.5-flash-lite`.
- Veri kümesi: 20 geliştirme + 20 bağımsız test sorusu, referanslar ve bağlam.
- Sürüm geçmişi: yeni tamamlanan deneyler ayrı klasörlerde saklanır. Eski V1 veya V2 istemi yeni deneyin başlangıcı olabilir; eski kayıtlar değişmez.
- Maliyet: güncel girdi/çıktı USD tarifesini elle girerek tahmini test, geliştirme ve optimizasyon ücreti hesaplanır. Gerçek fatura, önbellek ve diğer ek ücretler hesaplanmaz.
- Sonuçlar CSV ve JSON olarak indirilebilir.

## İlk gerçek deney (9 Aralık 2026)
40 veri örneği hazırlanmış, pilotta 2 geliştirme + 4 bağımsız test sorusu kullanılmıştır. 11 gerçek API isteği yapılmıştır. V1 ve V2 aynı test sorularında değerlendirilmiştir.

| Ölçüm | V1 | V2 |
|---|---:|---:|
| Tam eşleşme | %50 | %50 |
| F1 | %50 | %50 |
| Cevaplanamaz soruda verilen cevap | 1 | 1 |
| Ortalama süre | 4.415 sn | 0.583 sn |
| Test toplam token | 1388 | 1548 |

İyileştirme çağrısı ayrıca 552 token kullanmıştır. İki geliştirme örneğinin ikisi de V1 ile doğru cevaplanmıştır; V2 geri bildirimden üretilmiştir. Dört soruluk test kesin genelleme için yetersizdir; V1'in 15.535 sn süren tek isteği ortalamayı yükseltmiştir. V2 daha çok token kullanmış, doğruluk artmamıştır. Kayıtlı sonuçlar değiştirilmemiştir. Yeni canlı deney için kendi API anahtarınız gerekir.

## Dosyalar
- `app.py`: yerel HTTP sunucusu, deney, sürüm ve sonuç yönetimi.
- `web/`: tarayıcı arayüzü (HTML/CSS/JS).
- `main.py`, `veri_hazirla.py`: özgün terminal deneyi ve veri hazırlama kodu.
- `datasets/squad_ornek.json`: gerçek SQuAD örnekleri.
- `results/20261209_114020/`: özgün deney çıktıları.
- `ekran_kayitlari/`: ilk terminal deneyinin görüntüleri (çevrimdışı ZIP'te).

## Testler ve kapsam
`python -m unittest -v`: özgün ve yeni yerel birim testleri. Python 3.9+ ve standart kütüphane dışında bağımlılık yoktur. Arayüz yerel makineye bağlanır; halka açık sunucu olarak kullanılması amaçlanmaz. Canlı deneyi çalıştırmak için Gemini API gereklidir. Bu proje bir hazır dil modelinin ağırlıklarını eğitmez. Bitirme projesi kararı alınmamıştır.

Veri: [Stanford SQuAD 2.0](https://rajpurkar.github.io/SQuAD-explorer/), CC BY-SA 4.0, Rajpurkar, Jia ve Liang (2018). [Gemini API](https://ai.google.dev/api/generate-content) · [Maliyet tarifeleri](https://ai.google.dev/gemini-api/docs/pricing)
