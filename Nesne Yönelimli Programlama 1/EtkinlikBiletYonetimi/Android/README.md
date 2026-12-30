# Etkinlik Gişe Android uygulaması

## PC hesabını açma

- Windows uygulamasını ve Android emülatörünü aynı bilgisayarda aç.
- `EtkinlikGise.apk` dosyasını sanal telefona sürükle. Menüden **Etkinlik Gişe** uygulamasını aç.
- İlk hesapta bilgisayardaki sekiz karakterli eşleştirme kodunu Android'de **Telefon ayarları** bölümüne girip **Telefonu eşleştir** düğmesine bas.
- Bilgisayarda şifreni doğrulayınca **Hesap kodu** ekranında altı haneli, iki dakika geçerli kod belirir. Telefon ekranı açıkken güncellenir. Android izin verirse ayrıca yerel bildirim gösterilir.
- Telefon silinir veya değiştirilirse Windows'ta **Telefonu değiştir** seçeneğini kullan. Geçerli şifreyle ilk kurulumda verilen kurtarma kodu istenir.

## Bir sanal cihazla bilet okutma

1. Android Studio **Device Manager** ile API 31 veya üstü bir sanal cihaz aç. Proje kaynak kodunu incelemek için Android Studio'dan bu klasörü açabilirsin. Derlenmiş APK teslim ZIP'inde bulunur.
2. `EtkinlikGise.apk` dosyasını emülatöre sürükleyip yükle. Uygulamada **Bilet okut** düğmesine bas.
3. Windows'ta **Giriş Kontrolü** ekranında doğru etkinliği seç. **Android bağlantısını başlat** düğmesine bas ve ekrandaki altı haneli gişe kodunu Android'de yaz.
4. Satış ekranından aldığın PNG'yi emülatöre sürükle. Android'de **QR / barkod görseli seç** ile **İndirilenler** klasöründen bul. **Kameradan okut** seçeneği de vardır.
5. **Gişeye gönder** düğmesine bas. Bu yol, tek sanal cihazın Windows'a yerel HTTP bağlantısıdır. Onay hem Android'de hem gişede görünür. İkinci okutma reddedilir.

## İki sanal cihazla Bluetooth Classic

1. Aynı bilgisayarda güncel Android Emulator ile API 31 veya üstü iki sanal cihaz aç. Her ikisine APK'yı yükle. Android Bluetooth ayarlarından cihazları eşleştir.
2. Gişede **Android bağlantısını başlat**. İki cihazda da **Bilet okut** ekranını aç. Her iki telefonda **Elle giriş ve Bluetooth seçenekleri** bölümünü aç. İkinci sanal telefonda **Bluetooth aktarıcıyı başlat / durdur** düğmesiyle aktarıcıyı aç. İlk cihazda bilet kodunu okut ve gişe kodunu gir.
3. İlk cihazda **Bluetooth ile gönder** düğmesini kullan ve eşleşmiş ikinci cihazı seç. Veri iki sanal cihaz arasında RFCOMM ile taşınır. Aktarıcı Windows gişesine yerel HTTP ile iletir.

Fiziksel kullanımda Windows'ta eşleşen Android için gelen SPP/COM bağlantı noktası hazırlanabilir. Gişede **Android bağlantısını başlat** ve **Bluetooth seçenekleri** düğmelerini aç, COM portunu seç ve **COM dinle** adımlarını izle. Telefonda **Bluetooth ile gönder** ile Windows cihazını seç.

## Cihaz biyometrisi

Android'de **Elle giriş ve Bluetooth seçenekleri** bölümündeki **Cihaz biyometrisiyle onayla** kutusunu işaretle. Android, kayıtlı ve uygulamalar tarafından kullanılabilen yüz veya parmak iziyle doğrulamayı açar. Emülatör destekliyorsa parmak izini Android ayarlarına kaydedip genişletilmiş denetimlerdeki parmak izi dokunuşuyla sınayabilirsin. Bu adım gişe cihazındaki işlemi onaylar. Katılımcının yüzü biletle karşılaştırılmaz ve uygulama yüz veya parmak izi kaydı tutmaz.

- [Android Emulator ağ desteği](https://developer.android.com/studio/run/emulator-networking)
- [Android biyometrik doğrulama](https://developer.android.com/identity/sign-in/biometric-auth)
- [Android Bluetooth bağlantısı](https://developer.android.com/develop/connectivity/bluetooth/connect-bluetooth-devices)

APK derlenip imzası denetlendi. PC hesap köprüsü ve kod akışı otomatik HTTP testlerinden geçti. Kamera, fiziksel COM, iki emülatör arasında Bluetooth ve biyometrik cihaz denemeleri kullanıcı ortamında yapılmalıdır.
