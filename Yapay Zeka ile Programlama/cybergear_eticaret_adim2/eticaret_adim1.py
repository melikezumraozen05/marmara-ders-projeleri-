"""Bir Gemini API isteğinden ürün kataloğunu ve üç HTML sayfasını oluşturur."""

import argparse
from getpass import getpass
import json
import math
import os
from pathlib import Path
import re
import sys
from urllib.error import HTTPError, URLError
from urllib.parse import urlsplit
from urllib.request import Request, urlopen

MIN_URUN = 50
MODEL = os.getenv("GEMINI_MODEL", "gemini-3.5-flash-lite")
DOSYALAR = {
    "PRODUCTS.JSON": "products.json",
    "INDEX.HTML": "index.html",
    "PRODUCT.HTML": "product.html",
    "CONTACT.HTML": "contact.html",
}
ETIKET = re.compile(r"^===([A-Z.]+)===[ \t]*$", re.MULTILINE)
CIT = re.compile(r"^\x60\x60\x60(?:json|html)?[^\S\n]*\n(.*?)\n\x60\x60\x60$", re.DOTALL | re.IGNORECASE)
VARSAYILAN_KONSEPT = (
    "CyberGear adlı koyu temalı oyuncu ekipmanları mağazası. "
    "Neon turkuaz ve mor vurgular, fiyatlar TL, arayüz dili Türkçe."
)
SISTEM_TALIMATI = f"""
Mağaza talebine göre bir e-ticaret vitrini üret. Yalnızca aşağıdaki dört etiketi,
verilen sırayla ve ayrı satırlarda kullan. Markdown ve açıklama ekleme.
===PRODUCTS.JSON===
===INDEX.HTML===
===PRODUCT.HTML===
===CONTACT.HTML===

products.json geçerli bir JSON dizisi olsun ve en az {MIN_URUN} farklı ürün içersin.
Her ürünün adı ve pozitif tamsayı id değeri benzersiz olsun. Alanlar:
id, ad, kategori, fiyat, eski_fiyat, stok, puan, gorsel, kisa_aciklama, ozellikler.
fiyat pozitif sayı, eski_fiyat fiyat veya daha yüksek bir sayı, stok negatif
olmayan tamsayı, puan 0–5 arası sayı, ozellikler boş olmayan metin dizisi olsun.
gorsel için ürün adına özel https://placehold.co/600x400/... URL'si kullan.
Ürün adları ve teknik özellikleri birbirinden farklı, açıklamaları kısa olsun.

Her HTML dosyası <!doctype html> ile başlayıp </html> ile bitsin. CSS ve
JavaScript'i ilgili HTML'ye yerleştir. Dördüncü bir web sayfası oluşturma.
Üç sayfada da aynı mobil uyumlu navbar, logo, Ana Sayfa, İletişim, Sepetim
bağlantıları ve footer olsun. Sepet ikonunda id="sepet-sayac" rozetini kullan.
Sepeti localStorage ile sayfalar arasında koru. Sepet panelinde ürün, adet,
toplam ve kaldırma işlevi olsun. Toplam adet ürün stokunu aşmasın.

index.html: Kampanya, slogan ve ürünlere kaydıran düğmeli hero. fetch ile
products.json oku. Ürün adına göre Türkçe canlı arama ve JSON'dan oluşturulan
kategori filtreleri birlikte çalışsın. Kartlarda görsel, fiyat, indirim oranı,
1–4 stokta 'Son X ürün!', sıfır stokta 'Tükendi', Detaylar ve Sepete Ekle olsun.
Detaylar product.html?id=<id> biçiminde bağlansın.
product.html: URLSearchParams ile id al, JSON'da ürünü bul. Eksik/geçersiz id
için 'Ürün bulunamadı' göster. Büyük görsel, kategori, yıldız puanı, fiyatlar,
ul teknik özellik listesi, stok ve stokla sınırlanan +/- adet seçicisi ekle.
contact.html: Kargo süresi, garanti ve müşteri memnuniyeti kartları, en az dört
açılır SSS, Ad Soyad, E-posta, Konu, Mesaj alanlı form ve JavaScript'te boş alan
ve e-posta biçimi doğrulaması. Form, geçerli girişte yerel önizleme onayı verir.

Mobil uyum, klavye erişimi, yükleme hatası ve boş arama sonucu mesajları ekle.
Veri alanlarını DOM'a textContent ile yaz. Ürün verisini HTML'ye gömme.
Tarayıcıda HTTP sunucusu üzerinden çalışacak bağıl dosya yolları kullan.
"""


def gemini_istegi(anahtar, konsept):
    if not re.fullmatch(r"[\w.-]+", MODEL):
        raise ValueError("GEMINI_MODEL geçerli bir Gemini model adı olmalı.")
    govde = {
        "systemInstruction": {"parts": [{"text": SISTEM_TALIMATI}]},
        "contents": [{"role": "user", "parts": [{"text": konsept}]}],
        "generationConfig": {
            "temperature": 0.4,
            "maxOutputTokens": 32768,
        },
    }
    istek = Request(
        f"https://generativelanguage.googleapis.com/v1beta/models/{MODEL}:generateContent",
        data=json.dumps(govde).encode("utf-8"),
        headers={"Content-Type": "application/json", "x-goog-api-key": anahtar},
        method="POST",
    )
    with urlopen(istek, timeout=240) as yanit:
        sonuc = json.load(yanit)
    adaylar = sonuc.get("candidates", [])
    if not adaylar:
        raise ValueError("Gemini yanıtında kullanılabilir bir çıktı yok.")
    aday = adaylar[0]
    bitis = aday.get("finishReason")
    if bitis != "STOP":
        raise ValueError(f"Gemini yanıtı tamamlanmadı ({bitis or 'bilinmiyor'}).")
    parcalar = aday.get("content", {}).get("parts", [])
    return "\n".join(p.get("text", "") for p in parcalar if not p.get("thought"))


def metin(deger):
    return isinstance(deger, str) and bool(deger.strip())


def sayi(deger):
    return type(deger) in (int, float) and math.isfinite(deger)


def katalog_dogrula(katalog):
    if not isinstance(katalog, list) or len(katalog) < MIN_URUN:
        raise ValueError(f"products.json en az {MIN_URUN} ürün içeren bir dizi olmalı.")
    kimlikler = set()
    adlar = set()
    for sira, urun in enumerate(katalog, 1):
        if not isinstance(urun, dict):
            raise ValueError(f"{sira}. ürün bir JSON nesnesi olmalı.")
        kimlik = urun.get("id")
        if type(kimlik) is not int or kimlik < 1 or kimlik in kimlikler:
            raise ValueError(f"{sira}. ürünün id değeri geçersiz veya tekrarlanmış.")
        for alan in ("ad", "kategori", "gorsel", "kisa_aciklama"):
            if not metin(urun.get(alan)):
                raise ValueError(f"{sira}. üründe {alan} alanı eksik.")
        ad = " ".join(urun["ad"].split()).casefold()
        if ad in adlar:
            raise ValueError(f"Ürün adı tekrarlanmış: {urun['ad']}")

        fiyat, eski, puan = (urun.get(alan) for alan in ("fiyat", "eski_fiyat", "puan"))
        if not all(map(sayi, (fiyat, eski, puan))) or not (0 < fiyat <= eski and 0 <= puan <= 5):
            raise ValueError(f"{sira}. üründe fiyat veya puan hatalı.")
        stok = urun.get("stok")
        if type(stok) is not int or stok < 0:
            raise ValueError(f"{sira}. üründe stok hatalı.")
        gorsel = urlsplit(urun["gorsel"])
        if gorsel.scheme != "https" or gorsel.netloc != "placehold.co" or not gorsel.path.startswith("/600x400/"):
            raise ValueError(f"{sira}. üründe görsel adresi hatalı.")
        ozellikler = urun.get("ozellikler")
        if not isinstance(ozellikler, list) or not ozellikler or not all(map(metin, ozellikler)):
            raise ValueError(f"{sira}. üründe teknik özellik listesi hatalı.")
        kimlikler.add(kimlik)
        adlar.add(ad)


def ciktiyi_ayristir(cikti):
    cikti = cikti.strip()
    eslesmeler = list(ETIKET.finditer(cikti))
    if [eslesme[1] for eslesme in eslesmeler] != list(DOSYALAR) or eslesmeler[0].start() != 0:
        raise ValueError("Dört dosya etiketi eksiksiz ve doğru sırada olmalı.")

    dosyalar = {}
    for sira, eslesme in enumerate(eslesmeler):
        son = eslesmeler[sira + 1].start() if sira + 1 < len(eslesmeler) else len(cikti)
        blok = cikti[eslesme.end():son].strip()
        cit = CIT.fullmatch(blok)
        icerik = cit[1].strip() if cit else blok
        if eslesme[1] != "PRODUCTS.JSON":
            if not icerik.lower().startswith("<!doctype html>") or not icerik.lower().endswith("</html>"):
                raise ValueError(f"{DOSYALAR[eslesme[1]]} eksik veya geçersiz.")
        dosyalar[DOSYALAR[eslesme[1]]] = icerik

    katalog = json.loads(dosyalar["products.json"])
    katalog_dogrula(katalog)
    dosyalar["products.json"] = json.dumps(katalog, ensure_ascii=False, indent=2, allow_nan=False)
    return dosyalar, len(katalog)


def main():
    secenekler = argparse.ArgumentParser(description=__doc__)
    secenekler.add_argument("--cikti", type=Path, default=Path("gemini_cikti"))
    args = secenekler.parse_args()
    try:
        if args.cikti.exists():
            raise ValueError("Çıktı klasörü zaten var. --cikti ile yeni bir klasör adı verin.")
        anahtar = (os.getenv("GEMINI_API_KEY") or getpass("Gemini API anahtarınız: ")).strip()
        if not anahtar:
            raise ValueError("Gemini API anahtarı gerekli.")
        konsept = input("Mağaza konsepti (CyberGear için Enter): ").strip() or VARSAYILAN_KONSEPT
        print(f"{MODEL} ile tek istek gönderiliyor...", flush=True)
        dosyalar, adet = ciktiyi_ayristir(gemini_istegi(anahtar, konsept))
        args.cikti.mkdir(parents=True, exist_ok=False)
        for ad, icerik in dosyalar.items():
            (args.cikti / ad).write_text(icerik + "\n", encoding="utf-8")
        print(f"{adet} ürün doğrulandı. Dört dosya {args.cikti.resolve()} klasöründe.")
    except HTTPError as hata:
        secenekler.exit(1, f"Gemini API HTTP {hata.code} hatası ({hata.reason}).\n")
    except (ValueError, URLError, OSError, EOFError) as hata:
        secenekler.exit(1, f"Hata: {hata}\n")


if __name__ == "__main__":
    sys.exit(main())
