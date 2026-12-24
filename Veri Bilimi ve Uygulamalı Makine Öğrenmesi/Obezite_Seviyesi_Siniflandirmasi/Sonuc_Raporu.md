# Obezite Seviyesi Sınıflandırması — Özet sonuç raporu

**Melike Zümra Özen**  
Veri Bilimi ve Uygulamalı Makine Öğrenmesi

## 1. Amaç ve veri hazırlama

UCI 544 veri setindeki yedi kilo kategorisini sınıflandırdım. Beslenme ve aktivite bilgilerinin, boy ve kilo bilgileri çıkarıldığında da ne kadar işe yaradığını ölçtüm.

Ham dosyada 2.111 kayıt ve 17 sütun vardı. Eksik hücre bulunmadı. Tüm sütunları aynı olan 24 tekrar çıkarıldı ve 2.087 kayıt kaldı. Yaş, boy ve kilo sayısal olarak doğrulandı. Beslenme, su ve aktivite kodlarının veri setindeki aralıklarla uyumu kontrol edildi. 1,5×IQR kuralı yaşta 167, boyda 1 ve kiloda 1 değer işaretledi. Bu gözlemler fiziksel ölçüm kontrollerini geçtiği ve sınıf dağılımlarını temsil edebildiği için tutuldu. Ayrıntılar [veri hazırlama notebook’unda](Veri_Hazirlama.ipynb) yer alıyor.

## 2. Keşifsel veri analizi

Yaş, su tüketimi ve fiziksel aktivite sınıf bazında özetlendi. Su tüketimi ve aktivite sütunları kaynak veri setinin **anket puanlarıyla** ifade edilir.

| Örnek kategori | Ortalama yaş | Su tüketimi puanı | Aktivite sıklığı puanı |
| --- | ---: | ---: | ---: |
| Normal kilo | 21,76 | 1,86 | 1,25 |
| Obezite Tip II | 28,23 | 1,88 | 0,97 |
| Obezite Tip III | 23,50 | 2,21 | 0,66 |

[Analiz notebook’u](Obezite_Siniflandirma.ipynb) yedi sınıfın tamamı için ortalamaları, sayısal sütunlar için medyan ve standart sapmayı, yaş histogramını, VKİ kutu grafiğini, korelasyon ısı haritasını ve boy–kilo saçılım grafiğini içeriyor. Buradaki ilişkiler kullanılan örneklemi betimliyor.

## 3. Modelleme ve değerlendirme

1.669 kayıt eğitim, 418 kayıt test için ayrıldı. Boy ve kilo dışındaki profili birebir aynı olan kayıtlar aynı grupta tutuldu. Kategoriler one-hot kodlandı. KNN ve Gaussian Naive Bayes için sayısal girdiler ölçeklendi. Bu işlemler her çapraz doğrulama katının eğitim bölümünde öğrenildi.

Aynı test kayıtlarında Karar Ağacı, KNN ve Gaussian Naive Bayes karşılaştırıldı. Ayarlar yalnız eğitim verisinde beş katlı çapraz doğrulama ve Macro F1 ölçütüyle seçildi. Model seçildikten sonra ayrılan test kümesi kullanıldı. Macro F1, her sınıfın F1 skoruna eşit ağırlık verir.

| Senaryo | Seçilen model ve ayarlar | Eğitim Macro F1 | CV Macro F1 | Test doğruluğu | Test Macro F1 |
| --- | --- | ---: | ---: | ---: | ---: |
| Boy ve kilo dahil | Karar Ağacı, derinlik 12, yaprakta en az 3 kayıt | 0,9756 | 0,9215 | %94,50 | 0,9422 |
| Boy ve kilo hariç | KNN, 3 komşu, mesafeye göre ağırlık | 1,0000 | 0,7474 | %78,23 | 0,7622 |

**Aşırı öğrenme kontrolü.** Eğitim ve doğrulama F1 arasındaki fark Karar Ağacı’nda 0,0541, boy ve kilo hariç KNN’de 0,2526. KNN’nin eğitim puanı burada yeni kayıtlardaki başarısını yüksek gösteriyor. Hata matrisinde KNN, normal kilo sınıfındaki 56 test kaydının 21’ini doğru tahmin etti. Notebook’ta iki senaryonun hata matrisleri ve her sınıf için precision, recall ve F1 yer alıyor.

## 4. API demosu ve sonuç

Eğitim verisindeki çapraz doğrulamada en yüksek Macro F1’i veren tam girdili Karar Ağacı [joblib dosyası](modeller/obezite_modeli.joblib) olarak kaydedildi. FastAPI bu dosyayı okuyup `POST /predict` üzerinden sınıf kodunu, Türkçe sınıf adını ve model adını döndürüyor. Swagger ekranındaki kurgusal örnek, **Obezite Tip I** yanıtını veriyor. [Çalıştırma adımları ve anlatım videosu](README.md)

Boy ve kilo, kilo kategorileriyle yakından ilişkili olan VKİ hesabına doğrudan girer. Bu ölçümler çıkarıldığında test doğruluğu 16,27 yüzde puan azaldı. UCI’ye göre veri setinin yaklaşık %77’si sentetik. Ölçülen sonuçlar bu veri setindeki ayrılmış test bölümüne aittir.

**Kaynaklar**

[UCI 544 veri kaydı ve lisansı](https://archive.ics.uci.edu/dataset/544) · [VKİ temelli sınıflandırma için kaynak çalışma](https://doi.org/10.3844/jcssp.2019.67.77)
