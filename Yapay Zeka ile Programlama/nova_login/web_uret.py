import os
import re
import webbrowser
from pathlib import Path
from google import genai
from google.genai import types
from dotenv import load_dotenv

load_dotenv()

api_key = os.getenv("GEMINI_API_KEY")
model_adi = os.getenv("GEMINI_MODEL", "gemini-3.5-flash")

sistem_mesaji = """
Sen profesyonel bir web tasarım uzmanısın.
Kullanıcının isteğine göre üç HTML sayfası oluştur.

1. index.html
- E-posta ve şifre alanı
- Giriş Yap butonu
- Şifremi Unuttum bağlantısı
- Üye Ol bağlantısı
- Şifre gösterme ve gizleme

2. forgot_password.html
- E-posta alanı
- Şifre sıfırlama bağlantısı gönderme butonu
- Giriş sayfasına dön bağlantısı

3. signup.html
- Ad Soyad alanı
- E-posta alanı
- Şifre ve şifre tekrar alanı
- Üye Ol butonu
- Giriş sayfasına dön bağlantısı

Tasarım kuralları:
- Modern, profesyonel ve karanlık tema kullan.
- Mobil uyumlu responsive tasarım oluştur.
- CSS ve JavaScript kodlarını HTML içine yaz.
- Butonlara hover ve neon parlama efekti ekle.
- Boş alan ve e-posta formatı kontrolü yap.
- Şifrelerin eşleşmesini JavaScript ile kontrol et.
- Şifre gösterme ve gizleme özelliği ekle.
- Sayfalar arasındaki bağlantılar çalışmalıdır.
- Türkçe arayüz oluştur.
- Gerçek veri gönderimi yapma.
- Form işlemlerinin demo olduğunu belirt.
- Harici kütüphane kullanma.

Yanıtını yalnızca aşağıdaki formatta oluştur:

===INDEX.HTML===
index.html kodu

===FORGOT_PASSWORD.HTML===
forgot_password.html kodu

===SIGNUP.HTML===
signup.html kodu

Her sayfa eksiksiz bir HTML5 belgesi olmalıdır.
Ek açıklama yazma.
"""


def dosyalari_kaydet(sonuc):
    dosyalar = {
        "index.html": "===INDEX.HTML===",
        "forgot_password.html": "===FORGOT_PASSWORD.HTML===",
        "signup.html": "===SIGNUP.HTML==="
    }

    parcalar = re.split(
        r"===(INDEX\.HTML|FORGOT_PASSWORD\.HTML|SIGNUP\.HTML)===",
        sonuc
    )

    html_dosyalari = {}

    for i in range(1, len(parcalar), 2):
        dosya_adi = parcalar[i].lower()

        html_kodu = parcalar[i + 1]
        html_kodu = html_kodu.replace("```html", "")
        html_kodu = html_kodu.replace("```", "").strip()

        if "</html>" not in html_kodu.lower():
            raise ValueError(f"Eksik HTML: {dosya_adi}")

        html_dosyalari[dosya_adi] = html_kodu

    if not all(ad in html_dosyalari for ad in dosyalar):
        raise ValueError("Üç HTML sayfası da oluşturulamadı.")

    for dosya_adi, html_kodu in html_dosyalari.items():
        with open(dosya_adi, "w", encoding="utf-8") as dosya:
            dosya.write(html_kodu)

        print(f"[BAŞARILI] {dosya_adi} oluşturuldu.")


def main():
    print("=" * 55)
    print("YAPAY ZEKA DESTEKLI WEB SAYFASI URETICI")
    print("=" * 55)

    if not api_key:
        print("HATA: .env dosyasında API anahtarı bulunamadı.")
        return

    tasarim_talebi = input("\nWeb sitesi tasarımınızı anlatın: ")

    if not tasarim_talebi.strip():
        print("Tasarım talebi boş bırakılamaz.")
        return

    try:
        client = genai.Client(api_key=api_key)

        print("\nGemini API bağlantısı kuruluyor...")
        print("Web sayfaları oluşturuluyor...\n")

        response = client.models.generate_content(
            model=model_adi,
            contents=tasarim_talebi,
            config=types.GenerateContentConfig(
                system_instruction=sistem_mesaji,
                temperature=0.5,
                max_output_tokens=16000
            )
        )

        if not response.text:
            raise ValueError("Gemini boş yanıt döndürdü.")

        dosyalari_kaydet(response.text)

        print("\nTüm web sayfaları başarıyla oluşturuldu!")
        print("Web sitesi tarayıcıda açılıyor...")

        webbrowser.open(Path("index.html").resolve().as_uri())

    except Exception as hata:
        print(f"\nHATA: {hata}")


if __name__ == "__main__":
    main()