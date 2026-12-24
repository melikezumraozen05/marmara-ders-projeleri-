# Obezite Seviyesi Sınıflandırması

**Melike Zümra Özen** · Veri Bilimi ve Uygulamalı Makine Öğrenmesi

UCI 544 veri setindeki yedi kilo düzeyi, Karar Ağacı, K-En Yakın Komşu (KNN) ve Gaussian Naive Bayes ile sınıflandırıldı. Boy ve kilonun sonuç üzerindeki etkisi, aynı test kayıtlarıyla yapılan iki deneyde ölçüldü.

[Sonuçları ve grafikleri aç](Obezite_Siniflandirma.ipynb) · [Veri hazırlama adımlarını aç](Veri_Hazirlama.ipynb)

**[Anlatım Videosu](Anlat%C4%B1m%20Videosu.mp4)** · 2 dakika 4 saniye

[Özet sonuç raporu](Sonuc_Raporu.md) · [Sınıf sunumu (PowerPoint)](Obezite_Seviyesi_Sunumu.pptx) · [Eğitilmiş model](modeller/obezite_modeli.joblib)

## Veri kontrolleri

| Ölçüm | Ham CSV | Temiz CSV |
| --- | ---: | ---: |
| Kayıt sayısı | 2.111 | 2.087 |
| Sütun sayısı | 17 | 17 |
| Eksik hücre | 0 | 0 |
| İlk kayıt dışındaki tam tekrar | 24 | 0 |

`data/obesity_raw.csv`, UCI ZIP arşivindeki ham CSV’nin kopyasıdır. `Veri_Hazirlama.ipynb` boş hücreler ve yaygın eksik değer işaretlerini tarar, 17 sütunun tamamı aynı olan kayıtların ilkini tutar ve `data/obesity_cleaned.csv` dosyasını yeniden üretir. Hedef sütun `NObeyesdad`, kalan 16 sütun model girdileridir.

Boy, kilo ve yaş için 1,5×IQR ile uç değerler işaretlendi. Boy ve kilo pozitif, beslenme ve aktivite kodları veri setinin aralığında olduğu için bu işaretler otomatik silme nedeni olarak kullanılmadı. Notebook, sınıf bazında yaş, su tüketimi ve aktivite ortalamalarını ve histogram, boxplot, korelasyon ısı haritası ve saçılım grafiğini içerir.

## Eğitim ve test

1. Yaklaşık %80 eğitim ve %20 test ayrıldı. Boy ve kilo dışındaki profili birebir aynı olan kayıtlar aynı bölümde tutuldu.
2. Kategorik veriler one-hot kodlandı. KNN ve Gaussian Naive Bayes için sayısal veriler ölçeklendi. Ön işleme, her çapraz doğrulama katının eğitim bölümünde öğrenildi.
3. Hiperparametreler, eğitim verisinde 5 katlı çapraz doğrulama ve **Macro F1** ile seçildi. Eğitim ve doğrulama F1 farkı, aşırı öğrenme kontrolü için karşılaştırıldı. Ayrılan test setinde accuracy, Macro F1, hata matrisi ve sınıf bazında sonuçlar hesaplandı. Macro F1 her sınıfa eşit ağırlık verir.

## Ölçülen sonuçlar

| Girdi kapsamı | Model | Eğitim CV Macro F1 | Test doğruluğu | Test Macro F1 |
| --- | --- | ---: | ---: | ---: |
| Çoğunluk taban çizgisi | DummyClassifier | — | %16,75 | 0,0410 |
| Boy ve kilo dahil | **Karar Ağacı** | **0,9215** | **%94,50** | **0,9422** |
| Boy ve kilo dahil | KNN | 0,8209 | %85,41 | 0,8395 |
| Boy ve kilo dahil | Gaussian Naive Bayes | 0,5408 | %57,42 | 0,5498 |
| Boy ve kilo hariç | Karar Ağacı | 0,7151 | %72,49 | 0,7158 |
| Boy ve kilo hariç | **KNN** | **0,7474** | **%78,23** | **0,7622** |
| Boy ve kilo hariç | Gaussian Naive Bayes | 0,5192 | %53,35 | 0,4992 |

Boy ve kilo, [kaynak çalışmada](https://doi.org/10.3844/jcssp.2019.67.77) kilo kategorilerini belirlemede kullanılan VKİ ile doğrudan ilişkili. Bu iki sütun çıkarıldığında modelin veri setindeki başarısı düştü. UCI verisinin yaklaşık %77’si sentetik ve %23’ü web üzerinden toplanmış olduğu için sonuçlar bu veri setiyle sınırlı. API, ders demosu amacıyla yerelde çalışır.

## Çalıştırma

Python 3.12 ile doğrulandı. Terminali bu proje klasöründe açın.

```powershell
python -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
.\.venv\Scripts\python.exe -m uvicorn api:app
```

macOS ve Linux’ta Python çalıştırıcısının yolu `.venv/bin/python`. API, depoda bulunan `modeller/obezite_modeli.joblib` dosyasını yükler. Modeli yeniden eğitmek için `python model.py` komutunu kullanın.

Tarayıcıda [yerel API ekranını](http://127.0.0.1:8000/docs) açın. `POST /predict` bölümünde **Try it out → Execute** ile hazır kurgusal girdiyi gönderin. Yanıtta veri setindeki sınıf adı, Türkçe karşılığı ve model adı görünür. `GET /health` servisin hazır olduğunu gösterir.

Notebook hücrelerini yeniden çalıştırmak için aynı ortama `jupyterlab` kurup `python -m jupyterlab` komutunu kullanın. GitHub’daki notebook kayıtlı çıktıları ve grafiklerini içerir.

## Kaynak ve lisans

Mendoza Palechor, F. ve De la Hoz Manotas, A. (2019). *Estimation of Obesity Levels Based on Eating Habits and Physical Condition*. UCI Machine Learning Repository. [UCI veri kaydı](https://archive.ics.uci.edu/dataset/544) · [DOI 10.24432/C5H31Z](https://doi.org/10.24432/C5H31Z) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
