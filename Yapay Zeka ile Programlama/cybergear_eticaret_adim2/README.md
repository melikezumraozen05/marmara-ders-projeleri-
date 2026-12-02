# CyberGear — E-Ticaret Projesi, Adım 2

Yapay Zekâ ile Programlama dersi için CyberGear vitrinine kalıcı alışveriş sepeti, kupon motoru ve demo ödeme akışı eklendi.

## Siteyi açma

ZIP'i çıkarın. Windows'ta `CyberGear_Adim_2` klasöründeki `Baslat.bat` dosyasına çift tıklayın. Site tarayıcıda açılır. Siteyi kullanırken açılan terminal penceresini açık bırakın. Başlatıcı için Python 3 gerekir.

Siteyi komutla başlatmak için proje klasöründe terminal açıp şu komutu çalıştırın.

```sh
python -m http.server 8000
```

Tarayıcıdan [localhost:8000](http://localhost:8000) adresine gidin. Site, ürünleri `products.json` dosyasından okur. Ürün görselleri proje klasöründen yüklenir. Hazır siteyi açmak için API anahtarı gerekmez.

## Sepet ve ödeme

- Sepete birden fazla ürün ekleyin. Üst menüdeki sayı toplam adedi gösterir. Sepet yenilemeden sonra korunur.
- `OGRENCI20` ara toplamın %20'sini, `HOSGELDIN100` en fazla 100 TL'yi düşer. Son uygulanan geçerli kupon geçerlidir.
- İndirim sonrası ürün tutarı 1.500 TL'yi aşarsa kargo ücretsizdir. Diğer dolu sepetlerde 75 TL'dir. %20 KDV indirim sonrası ürün tutarından hesaplanır.
- Ödeme formunda `05551234567` telefonunu, `4242 4242 4242 4242` örnek kart numarasını, ileri bir son kullanma tarihini ve üç haneli örnek CVV'yi kullanabilirsiniz. Demo, takip numarası ve sipariş özeti gösterir.

## Gemini ile yeniden üretme

`eticaret_adim2.py`, vitrindeki paleti, yazı tipini ve üst menüyü sistem talimatına ekler. Gemini'ye tek istek gönderir, yanıttaki üç bloğu `app.js`, `cart.html` ve `checkout.html` olarak yazar ve önceki vitrin sayfalarına `app.js` bağlantısını ekler.

Aşağıdaki komut, seçilen klasördeki sepet ve ödeme dosyalarını yeniden üretir. Hazır sürümü saklamak için önce klasörün bir kopyasını alın. Program `GEMINI_API_KEY` ortam değişkenini okur veya anahtarı terminalde gizli girişle ister.

```sh
python eticaret_adim2.py
```

`--klasor` ile hedefi, `--model` ile Gemini modelini seçebilirsiniz. `ekran_goruntuleri` klasöründe ödevde istenen dört tarayıcı görüntüsü yer alır. `CyberGear_Adim_2_Ekran_Kaydi.mp4`, vitrin, kupon ve demo ödeme akışını gösterir.
