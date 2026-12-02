"""Gemini ile CyberGear'ın sepet ve ödeme dosyalarını tek istekte üretir."""

import argparse
from getpass import getpass
import json
import os
from pathlib import Path
import re
import sys
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

ETIKETLER = {
    "APP.JS": "app.js",
    "CART.HTML": "cart.html",
    "CHECKOUT.HTML": "checkout.html",
}
SAYFALAR = ("index.html", "product.html", "contact.html")
ETIKET = re.compile(r"^===([A-Z.]+)===[ \t]*$", re.MULTILINE)
SCRIPT = '<script src="app.js"></script>'
TALIMAT = """
CyberGear e-ticaret projesinin ikinci adımını yaz. Yanıtın yalnızca şu üç etiketi,
verilen sırada ve ayrı satırlarda içersin. Her etiketin altına dosyanın tam
içeriğini yaz. Kod çiti veya açıklama kullanma.
===APP.JS===
===CART.HTML===
===CHECKOUT.HTML===

Kart ve sepet sayfalarında verilen :root paletini, yazı tipini ve üst menü HTML/CSS
yapısını kullan. Sepetim cart.html sayfasına gitsin ve #sepet-sayac tüm sayfalarda
olsun. Yeni HTML sayfalarında CSS'yi göm ve </body> önünde app.js'yi bağla.
Başka dosya, harici kütüphane veya ödeme servisi kullanma.

app.js: 'eticaret_sepet' localStorage anahtarında [{id,ad,fiyat,gorsel,adet,stok}]
biçimini kullan. Eski 'cybergear_sepet' verisini bir defa taşı. window üzerinde
sepeteEkle(urun, adet), adetDegistir(id, delta), urunuSil(id), sepetiTemizle()
fonksiyonlarını sun. Stok sınırını uygula, rozetin toplam adedini güncelle ve
ekleme sırasında sağ üstte üç saniyelik 'Ürün sepete eklendi!' bildirimi göster.
Sayfaya özgü DOM işlemlerini ilgili sayfada çalıştır. Verileri textContent ile yaz.

cart.html: Görsel, ad, birim fiyatı, adet kontrolü, satır toplamı ve silme olan
dinamik tablo, boş sepet mesajı ve alışverişe dönüş bağlantısı. OGRENCI20 %20,
HOSGELDIN100 100 TL indirim verir. Geçersiz kodu kırmızı göster. Kuponu sayfalar
arasında koru. İndirimli tutar 1500 TL'yi aşarsa kargo ücretsiz, diğer dolu
sepetlerde 75 TL. KDV indirimli ürün tutarının %20'si. Ödemeye geç bağlantısı ekle.

checkout.html: Önceki sayfayla aynı sipariş özeti. Ad Soyad, 05XX ile başlayan
11 haneli telefon, İl, İlçe ve Açık Adres doğrulaması. Kart numarası dört haneli
gruplarla, kart sahibi ve AA/YY tarihi anlık görsel kartta güncellensin. CVV
odakta CSS 3D flip ile kart çevrilsin. Ödeme bir demo. Form verisini gönderme
veya depolama. Geçerli form ve dolu sepette, rastgele #SP-yıl-XXXX kodu ve özet
fişi göster, ardından sepeti ve kuponu temizle. Boş sepette sipariş verme.
"""


def tasarim_baglami(ana_sayfa):
    palet = re.search(r":root\s*\{[^}]*\}", ana_sayfa)
    font = re.search(r"font-family\s*:[^;}]+", ana_sayfa)
    menu = re.search(r"<header\b.*?</header>", ana_sayfa, re.DOTALL)
    menu_css = "\n".join(
        satir.strip() for satir in ana_sayfa.splitlines()
        if satir.strip().startswith(("header {", ".nav-container {", ".logo {",
                                      ".nav-links", ".cart-link {", "#sepet-sayac {"))
    )
    if not all((palet, font, menu)):
        raise ValueError("index.html içinde CyberGear paleti, yazı tipi ve üst menü bulunamadı.")
    return "\n\n".join([palet[0], font[0], menu_css, menu[0]])


def gemini_istegi(anahtar, model, baglam):
    if not re.fullmatch(r"[\w.-]+", model):
        raise ValueError("Geçerli bir Gemini model adı girin.")
    govde = {
        "systemInstruction": {"parts": [{"text": TALIMAT + "\n\nMevcut CyberGear tasarımı:\n" + baglam}]},
        "contents": [{"role": "user", "parts": [{"text": "CyberGear'ın ikinci adımı için üç dosyayı üret."}]}],
        "generationConfig": {"maxOutputTokens": 32768, "temperature": 0.3},
    }
    istek = Request(
        f"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent",
        data=json.dumps(govde).encode("utf-8"),
        headers={"Content-Type": "application/json", "x-goog-api-key": anahtar},
        method="POST",
    )
    with urlopen(istek, timeout=240) as yanit:
        sonuc = json.load(yanit)
    adaylar = sonuc.get("candidates", [])
    if not adaylar or adaylar[0].get("finishReason") != "STOP":
        neden = adaylar[0].get("finishReason") if adaylar else "aday yok"
        raise ValueError(f"Gemini yanıtı tamamlanmadı ({neden}).")
    parcalar = adaylar[0].get("content", {}).get("parts", [])
    return "\n".join(parca.get("text", "") for parca in parcalar if not parca.get("thought"))


def bloklari_ayir(yanit):
    etiketler = list(ETIKET.finditer(yanit))
    if [eslesme[1] for eslesme in etiketler] != list(ETIKETLER) or yanit[:etiketler[0].start()].strip():
        raise ValueError("Gemini yanıtında beklenen üç ayıraç doğru sırada bulunamadı.")
    dosyalar = {}
    for index, etiket in enumerate(etiketler):
        bitis = etiketler[index + 1].start() if index + 1 < len(etiketler) else len(yanit)
        icerik = yanit[etiket.end():bitis].strip()
        if not icerik or icerik.startswith("```"):
            raise ValueError(f"{etiket[1]} bloğu boş veya Markdown kod çiti içeriyor.")
        ad = ETIKETLER[etiket[1]]
        if ad.endswith(".html"):
            if not icerik.lower().startswith("<!doctype html>") or not icerik.lower().endswith("</html>"):
                raise ValueError(f"{ad} geçerli bir tam HTML belgesi olarak dönmedi.")
            icerik = script_bagla(icerik)
        dosyalar[ad] = icerik + "\n"
    return dosyalar


def script_bagla(icerik):
    if re.search(r'<script\b[^>]*\bsrc\s*=\s*["\'](?:\./)?app\.js["\']', icerik, re.I):
        return icerik
    sonuc, adet = re.subn(r"</body\s*>", f"  {SCRIPT}\n</body>", icerik, count=1, flags=re.I)
    if adet != 1:
        raise ValueError("app.js bağlanamadı. HTML gövdesi bulunamadı.")
    return sonuc


def vitrini_bagla(ad, icerik):
    if "cybergear_sepet" in icerik:
        # İlk adımın CyberGear sürümündeki sayfaya özel sepeti ortak motora taşı.
        icerik = re.sub(r"^  <!-- Sepet Paneli -->.*?(?=^  <footer)", "", icerik, flags=re.M | re.S)
        icerik = re.sub(r"^    \.cart-(?:drawer|header|body|item|footer|total)[^\n]*\n", "", icerik, flags=re.M)
        icerik = re.sub(r"^    \.close-cart[^\n]*\n", "", icerik, flags=re.M)
        if ad == "index.html":
            icerik = re.sub(r"^    const sepetSayac.*?(?=^    // Ürünleri Çek)", "\n", icerik, flags=re.M | re.S)
            eski = 'onclick="sepeteEkle(${u.id})"'
            yeni = 'onclick="sepeteEkle(tumUrunler.find(urun => urun.id === ${u.id}), 1)"'
            icerik = icerik.replace(eski, yeni)
            imza = "    // Sepet İşlemleri"
        elif ad == "product.html":
            icerik = re.sub(r"^    const sepetSayac.*?(?=^    let secilenUrun)", "", icerik, flags=re.M | re.S)
            icerik = re.sub(r"^    function getSepet.*?(?=^    const urlParams)", "", icerik, flags=re.M | re.S)
            imza = "    window.detaydanSepeteEkle"
        else:
            imza = "    // Sepet İşlemleri Ortak Mantık"
        baslangic = icerik.find(imza)
        if baslangic == -1:
            raise ValueError(f"{ad} içindeki eski sepet kodu tanınmadı.")
        bitis = icerik.index("</script>", baslangic)
        ek = ""
        if ad == "product.html":
            ek = "    window.detaydanSepeteEkle = () => sepeteEkle(secilenUrun, secilenAdet);\n"
        icerik = icerik[:baslangic] + ek + "  " + icerik[bitis:]
        icerik = icerik.replace('href="#" class="cart-link"', 'href="cart.html" class="cart-link"')
    return script_bagla(icerik)


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--klasor", type=Path, default=Path(__file__).resolve().parent)
    cli.add_argument("--model", default=os.getenv("GEMINI_MODEL", "gemini-3.5-flash-lite"))
    args = cli.parse_args()
    try:
        onceki = {ad: (args.klasor / ad).read_text(encoding="utf-8") for ad in SAYFALAR}
        if not (args.klasor / "products.json").is_file():
            raise ValueError("Aynı klasörde products.json bulunmalı.")
        baglam = tasarim_baglami(onceki["index.html"])
        entegre = {ad: vitrini_bagla(ad, html) for ad, html in onceki.items()}
        anahtar = (os.getenv("GEMINI_API_KEY") or getpass("Gemini API anahtarı: ")).strip()
        if not anahtar:
            raise ValueError("Gemini API anahtarı boş olamaz.")
        yeni = bloklari_ayir(gemini_istegi(anahtar, args.model, baglam))
        for ad, icerik in {**yeni, **entegre}.items():
            (args.klasor / ad).write_text(icerik, encoding="utf-8")
        print("app.js, cart.html ve checkout.html üretildi. CyberGear vitrini bağlandı.")
    except HTTPError as hata:
        print(f"Gemini API isteği başarısız oldu (HTTP {hata.code}).", file=sys.stderr)
        return 1
    except (OSError, URLError, ValueError, EOFError) as hata:
        print(f"Adım 2 tamamlanamadı: {hata}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
