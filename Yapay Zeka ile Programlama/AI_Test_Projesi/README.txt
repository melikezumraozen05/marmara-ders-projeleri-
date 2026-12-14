YAPAY ZEKA DESTEKLİ OTOMATİK BİRİM TEST VE HATA ANALİZ SİSTEMİ
Melike Zümra Özen | Yapay Zeka ile Programlama | 14.12.2026

KURULUM (Python 3.10+, Windows PowerShell)
1. Terminali AI_Test_Projesi klasöründe açın.
2. python -m pip install -r requirements.txt
3. $env:OPENAI_API_KEY = Read-Host "OpenAI API anahtarı"
4. python main.py
5. Menüde 9 seçilince tüm aşamalar çalışır. 0 ile çıkılır.

API ANAHTARI YOKSA (çevrimdışı örnek)
python main.py --demo
Menüde 9 ile hedef.py test edilir. 10 ile hedef_hatali.py seçilip 9 tekrar
çalıştırıldığında bilinçli 1000 TL kargo hatası yakalanır. Demo, gerçek API
isteği yapmaz; yerel test şablonuyla gerçek unittest sonuçları üretir.

TEST SONUÇLARI
Doğru hedef: 14/14 başarılı. Hatalı hedef: 13/14 başarılı, 1 başarısız.
Ek uygulama doğrulamaları: 15/15 başarılı.
python -m unittest -v test_uygulama komutu ile tekrar yapılabilir.

main.py kaynak okuma, AST kontrolü, AI test üretimi, test çalıştırma,
hata analizi ve raporlamayı yönetir. test_uretilen.py program tarafından
oluşturulur, rapor.txt her çalışmayı tarih/saat ile ayrı bölüme ekler.
Ayrıntılar README.md ve kontrol_listesi.md dosyalarında; gerçek terminal
çıktıları kanitlar/ klasöründedir.

Canlı OpenAI API çağrısı bu ortamda anahtar olmadığı için doğrulanmadı;
API akışı sahte yanıtlarla sınandı. API anahtarını GitHub'a yüklemeyin.
Yalnızca güvenilir kaynak/test kodunu çalıştırın.
