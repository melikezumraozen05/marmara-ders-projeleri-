# Obezite Seviyesi Sınıflandırması

Bu çalışma, Veri Bilimi ve Uygulamalı Makine Öğrenmesi dersi için UCI 544 veri setinin hazırlanmasını kapsar. Veri seti Meksika, Peru ve Kolombiya’dan kişilerin yaş, boy, kilo, beslenme ve fiziksel aktivite bilgilerini içerir. Resmi CSV’de hedef sütunun adı `NObeyesdad` ve hedefin yedi sınıfı vardır. UCI’ye göre kaynak verinin yaklaşık %77’si sentetik, %23’ü web üzerinden toplanmıştır.

## Dosyalar

- `data/obesity_raw.csv` — UCI ZIP arşivindeki özgün CSV’nin birebir kopyası.
- `data/obesity_cleaned.csv` — Tam tekrarlar çıkarıldıktan sonra elde edilen CSV.
- `Veri_Hazirlama.ipynb` — Kontroller ve temiz CSV’yi yeniden üreten Python notebook’u.

## Veri kontrolleri

| Ölçüm | Ham CSV | Temiz CSV |
| --- | ---: | ---: |
| Kayıt sayısı | 2.111 | 2.087 |
| Sütun sayısı | 17 | 17 |
| Eksik hücre sayısı | 0 | 0 |
| İlk kayıt dışındaki tam tekrar sayısı | 24 | 0 |

Eksik hücre kontrolünde boş hücreler ile `?`, `NA`, `N/A`, `NaN`, `NULL` ve `None` işaretleri tarandı. Tekrar kontrolü hedef dahil 17 sütunun tamamında yapıldı. Her tekrar grubunun ilk satırı tutuldu. Satır sırası, sütun adları ve hücre değerleri korundu.

## Yeniden çalıştırma

`Veri_Hazirlama.ipynb` dosyasını proje klasöründe Jupyter ile açıp tüm hücreleri çalıştırın. Notebook Python 3 standart kütüphanesini kullanır ve `data/obesity_cleaned.csv` dosyasını yeniden yazar.

## Kaynak ve lisans

Mendoza Palechor, F. ve De la Hoz Manotas, A. (2019). *Estimation of Obesity Levels Based on Eating Habits and Physical Condition*. UCI Machine Learning Repository. [UCI veri kaydı](https://archive.ics.uci.edu/dataset/544) · [DOI 10.24432/C5H31Z](https://doi.org/10.24432/C5H31Z) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
