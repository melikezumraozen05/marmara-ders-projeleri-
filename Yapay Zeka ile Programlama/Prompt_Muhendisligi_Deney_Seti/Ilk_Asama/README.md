# Otomatik Prompt İyileştirme ve Performans Analizi — İlk aşama (9 Aralık 2026)

Bu aşamada SQuAD 2.0 veri kümesinden makale bazında ayrılmış 20 geliştirme ve 20 test sorusu hazırlanmıştır. Gemini API ile ilk prompt (V1), iki geliştirme sorusunun sonuçlarına göre otomatik olarak yeniden yazılmıştır (V2). Her iki sürüm aynı dört bağımsız test sorusuyla karşılaştırılmıştır. Toplam 11 API isteği yapılmıştır.

| Ölçüm | V1 | V2 |
|---|---:|---:|
| Tam eşleşme | %50 | %50 |
| F1 | %50 | %50 |
| Cevaplanamaz soruda verilen cevap | 1 | 1 |
| Ortalama süre (sn) | 4.415 | 0.583 |
| Test toplam tokenı | 1388 | 1548 |

Otomatik iyileştirme isteği ayrıca 552 token kullanmıştır. V2 bu küçük pilotta doğruluğu artırmamış, 160 daha fazla test tokenı kullanmıştır. V1'in bir çağrısı 15.535 saniye sürdüğü için ortalama süre farkından genel bir hız üstünlüğü çıkarılamaz. Sonraki aşamada daha fazla geliştirme ve test sorusu, tekrarlar, ücret hesabı ve versiyon yönetimi ele alınacaktır. Bitirme projesi kararı alınmamıştır.

## Çalıştırma

Python 3.9+, internet ve Gemini API anahtarı gereklidir. Anahtar gizli giriş alanına yazılır, repoya eklenmez. Ek Python paketi gerekmez.

```powershell
python veri_hazirla.py
python main.py
```

Model: gemini-3.5-flash-lite (deneyde kullanılan model). Hesabınızın erişebildiği model seçilebilir. Deney 11 API isteği yapar; kota ve ücret oluşabilir. Yerel test: `python -m unittest -v`.

Veri kaynağı: https://rajpurkar.github.io/SQuAD-explorer/ — SQuAD 2.0 (CC BY-SA 4.0; Rajpurkar, Jia ve Liang, 2018). Kullanılan veri: https://rajpurkar.github.io/SQuAD-explorer/dataset/dev-v2.0.json. Orijinal İngilizce soru ve bağlamlardan sabit rastgelelik ile örnekleme yapılmıştır.

Gerçek deneyin dosyaları `results/20261209_114020/` dizinindedir. `datasets/squad_ornek.json` dosyası veri hazırlama komutuyla üretilebilir. Ekran kaydı tamamlanmış deneyin ekranını gösterir; canlı baştan sona çalışma kaydı değildir.
