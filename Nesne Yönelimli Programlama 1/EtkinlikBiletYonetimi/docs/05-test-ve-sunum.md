# Testler ve final sunumu

`dotnet run --project Test/Etkinlik.Denetim.csproj`

| No | Otomatik senaryo | Beklenen sonuç |
|---|---|---|
| 1 | Örnek veri iki kez açılır | Kayıtlar çoğalmaz |
| 2 | Mekân eklenir | Parametreli sorguyla kaydedilir |
| 3 | Mekâna sığmayan etkinlik | Kayıt reddedilir |
| 4 | Etkinlik ekleme ve güncelleme | Yeni değerler kaydedilir |
| 5 | Biletsiz etkinliği silme | Kayıt silinir |
| 6 | Katılımcı kurucuları ve e-posta | Doğru bilgi kabul, geçersiz e-posta ret |
| 7 | Konser standart ve VIP | VIP fiyatı standart biletin iki katı |
| 8 | Seminer öğrenci bileti | Yarı fiyat |
| 9 | Sinema koltuk kontrolü | Yasal koltuk kabul, geçersiz koltuk ret |
| 10 | Aynı koltuk tekrar satılır | Satış reddedilir |
| 11 | Etkinlik kapasitesi ve satış geçmişi | Dolu etkinlik satış onayı almaz, bileti olan etkinlik silinmez |
| 12 | Geçmiş etkinlik | Satış reddedilir |
| 13 | QR ve PDF bilet | PNG QR ve açılabilir PDF üretilir |
| 14 | Bilinmeyen veya yanlış etkinlik bileti | Giriş reddedilir |
| 15 | Eşzamanlı iki okutma | Tek giriş onayı |
| 16 | Günlük satış ve sinema satışı | Sinema filtresi diğer türleri ayırır |
| 17 | Doluluk, gelir operatörleri, tahmin | Hesaplar ve tarih/tür filtresi doğru çalışır, Excel doluluğu sayısal yüzde olarak tutar |
| 18 | Katılımcı geçmişi ve rapor | PDF ve tekrar açılabilir XLSX üretilir |
| 19 | Yedek alma | SQLite yedeği yeniden açılır |
| 20 | Mobil giriş köprüsü | Doğru kodla bir onay, yanlış kod ve tekrar okutma ret, oturum kapanış kaydı |

Windows hedefi derlendi, APK imzası doğrulandı ve 20 otomatik senaryo geçti. Windows arayüzü, Android kamera/biyometri, iki Android ortamı arasındaki Bluetooth ve fiziksel COM bağlantısı canlı deneme gerektirir.

## 5–7 dakikalık anlatım

| Süre | Gösterilecek ekran | Anlatım |
|---|---|---|
| 0:00–0:45 | Ana menü ve GitHub | Mekân, etkinlik, gişe ve giriş iş akışı |
| 0:45–1:40 | Etkinlik ve mekân formları | Kapasite tanımı, katılımcı ve etkinlik ilişkileri |
| 1:40–2:45 | Bilet Satışı | Standart 350 TL ve VIP 700 TL. Uygulama aynı metodu çağırır, çalışan kural etkinlik türüne göre değişir. |
| 2:45–4:10 | Bilet PDF ve giriş kontrolü | QR'ı göster, ilk girişi onayla, ikinci okutmanın reddedildiğini göster. |
| 4:10–5:10 | Android | Tek emülatörde doğrudan bağlantı demo edilir. İki eşleşmiş cihaz varsa Bluetooth aktarımı ayrı gösterilir. |
| 5:10–6:15 | Raporlar | Günlük satış, sinema, doluluk ve PDF/Excel çıktısı. Ctrl ile iki etkinlik seçip gelirleri karşılaştır. Tahmin, geçmiş satış eğilimini özetler. |
| 6:15–6:40 | Testler ve yedek | Otomatik sonuç ve veritabanı yedeği |
