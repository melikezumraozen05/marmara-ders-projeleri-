"use strict";

(() => {
  const SEPET = "eticaret_sepet";
  const ESKI_SEPET = "cybergear_sepet";
  const KUPON = "eticaret_kupon";
  const para = new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY" });
  const tl = kurus => para.format(kurus / 100);
  const bul = id => document.getElementById(id);
  const sayac = bul("sepet-sayac");
  const toast = document.createElement("div");
  toast.setAttribute("role", "status");
  toast.style.cssText = "position:fixed;top:5rem;right:1rem;z-index:200;padding:1rem 1.25rem;background:#130a24;color:#f3f4f6;border:1px solid #00f0ff;border-radius:8px;box-shadow:0 0 24px #00f0ff40;max-width:calc(100% - 2rem)";
  toast.hidden = true;
  document.body.append(toast);
  let toastZamanlayici;

  function bildirim(mesaj) {
    clearTimeout(toastZamanlayici);
    toast.textContent = mesaj;
    toast.hidden = false;
    toastZamanlayici = setTimeout(() => { toast.hidden = true; }, 3000);
  }

  function sepetiOku() {
    try {
      let metin = localStorage.getItem(SEPET);
      if (metin === null) {
        const eski = localStorage.getItem(ESKI_SEPET);
        if (eski !== null) {
          localStorage.setItem(SEPET, eski);
          localStorage.removeItem(ESKI_SEPET);
          metin = eski;
        }
      }
      const kayit = JSON.parse(metin);
      return Array.isArray(kayit) ? kayit.filter(urun =>
        urun && Number.isInteger(urun.id) && typeof urun.ad === "string" &&
        Number.isFinite(urun.fiyat) && urun.fiyat >= 0 &&
        Number.isInteger(urun.adet) && urun.adet > 0 &&
        Number.isInteger(urun.stok) && urun.adet <= urun.stok
      ) : [];
    } catch {
      return [];
    }
  }

  function sepetiYaz(sepet) {
    try {
      localStorage.setItem(SEPET, JSON.stringify(sepet));
      if (!sepet.length) localStorage.removeItem(KUPON);
    } catch {
      bildirim("Sepet kaydedilemedi. Tarayıcının depolama ayarlarını kontrol edin.");
      return false;
    }
    yenile();
    return true;
  }

  function sepeteEkle(urun, adet = 1) {
    if (!urun || urun.stok <= 0 || !Number.isInteger(adet) || adet < 1) return;
    const sepet = sepetiOku();
    const mevcut = sepet.find(satir => satir.id === urun.id);
    const oncekiAdet = mevcut ? mevcut.adet : 0;
    const yeniAdet = Math.min(oncekiAdet + adet, urun.stok);
    if (yeniAdet <= oncekiAdet) {
      bildirim("Stok sınırına ulaşıldı.");
      return;
    }
    const satir = { id: urun.id, ad: urun.ad, fiyat: urun.fiyat, gorsel: urun.gorsel, adet: yeniAdet, stok: urun.stok };
    if (mevcut) Object.assign(mevcut, satir);
    else sepet.push(satir);
    if (sepetiYaz(sepet)) bildirim("Ürün sepete eklendi!");
  }

  function adetDegistir(id, delta) {
    if (!Number.isInteger(delta)) return;
    const sepet = sepetiOku();
    const satir = sepet.find(urun => urun.id === id);
    if (!satir) return;
    const adet = Math.min(satir.adet + delta, satir.stok);
    if (adet <= 0) urunuSil(id);
    else {
      satir.adet = adet;
      sepetiYaz(sepet);
    }
  }

  function urunuSil(id) {
    sepetiYaz(sepetiOku().filter(urun => urun.id !== id));
  }

  function sepetiTemizle() {
    return sepetiYaz([]);
  }

  function kuponuOku() {
    try {
      return localStorage.getItem(KUPON) || "";
    } catch {
      return "";
    }
  }

  function toplamlar(sepet) {
    const araToplam = sepet.reduce((toplam, urun) => toplam + Math.round(urun.fiyat * 100) * urun.adet, 0);
    const kupon = kuponuOku();
    const indirim = kupon === "OGRENCI20" ? Math.round(araToplam * 0.20)
      : kupon === "HOSGELDIN100" ? Math.min(10000, araToplam) : 0;
    const indirimli = araToplam - indirim;
    const kargo = sepet.length && indirimli <= 150000 ? 7500 : 0;
    const kdv = Math.round(indirimli * 0.20);
    return { "ara-toplam": araToplam, indirim, kargo, kdv, "genel-toplam": indirimli + kargo + kdv };
  }

  function ozetiGoster(ozet) {
    for (const [id, tutar] of Object.entries(ozet)) {
      bul(id).textContent = (id === "indirim" && tutar ? "−" : "") + tl(tutar);
    }
    bul("kupon-etiketi").textContent = kuponuOku();
  }

  function hucre(satir, metin) {
    const td = satir.insertCell();
    if (metin !== undefined) td.textContent = metin;
    return td;
  }

  function islemButonu(metin, etiket, islem, pasif = false) {
    const buton = document.createElement("button");
    buton.type = "button";
    buton.textContent = metin;
    buton.setAttribute("aria-label", etiket);
    buton.disabled = pasif;
    buton.addEventListener("click", islem);
    return buton;
  }

  function gorseliYukle(gorsel, urun) {
    const yedek = () => {
      const yerTutucu = document.createElement("span");
      yerTutucu.className = "urun-gorsel-yedek";
      yerTutucu.textContent = urun.ad.split(" ").slice(0, 2).map(kelime => kelime[0]).join("");
      gorsel.replaceWith(yerTutucu);
    };
    gorsel.addEventListener("error", yedek, { once: true });
    try {
      const url = new URL(urun.gorsel, location.href);
      if (!["https:", "http:"].includes(url.protocol)) throw new Error();
      gorsel.src = url.href;
    } catch {
      return false;
    }
    return true;
  }

  function sepetTablosu(sepet) {
    const liste = bul("sepet-satirlari");
    const aktif = document.activeElement;
    const odak = liste.contains(aktif) ? aktif.dataset.odak : "";
    liste.replaceChildren();
    for (const urun of sepet) {
      const satir = liste.insertRow();
      const urunHucresi = hucre(satir);
      const urunBilgisi = document.createElement("div");
      urunBilgisi.className = "sepet-urun";
      const gorsel = document.createElement("img");
      gorsel.alt = "";
      gorsel.width = 76;
      gorsel.height = 54;
      urunBilgisi.append(gorsel, document.createTextNode(urun.ad));
      if (!gorseliYukle(gorsel, urun)) gorsel.remove();
      urunHucresi.append(urunBilgisi);
      const birim = Math.round(urun.fiyat * 100);
      hucre(satir, tl(birim));
      const adet = hucre(satir);
      const kontrol = document.createElement("div");
      kontrol.className = "adet-kontrol";
      const azalt = islemButonu("−", urun.ad + " adedini azalt", () => adetDegistir(urun.id, -1));
      const artir = islemButonu("+", urun.ad + " adedini artır", () => adetDegistir(urun.id, 1), urun.adet >= urun.stok);
      azalt.dataset.odak = "azalt-" + urun.id;
      artir.dataset.odak = "artir-" + urun.id;
      kontrol.append(azalt, String(urun.adet), artir);
      adet.append(kontrol);
      hucre(satir, tl(birim * urun.adet));
      const sil = islemButonu("Sil", urun.ad + " ürününü sil", () => urunuSil(urun.id));
      sil.className = "sil";
      hucre(satir).append(sil);
    }
    if (odak) {
      const buton = liste.querySelector(`[data-odak="${odak}"]`);
      if (buton?.disabled) buton.parentElement.querySelector("button").focus();
      else buton?.focus();
    }
    bul("sepet-dolu").hidden = !sepet.length;
    bul("bos-sepet").hidden = !!sepet.length;
    ozetiGoster(toplamlar(sepet));
  }

  function yenile() {
    const sepet = sepetiOku();
    if (sayac) sayac.textContent = sepet.reduce((toplam, urun) => toplam + urun.adet, 0);
    if (bul("sepet-satirlari")) sepetTablosu(sepet);
    if (bul("odeme-formu") && bul("siparis-onayi").hidden) {
      bul("odeme-dolu").hidden = !sepet.length;
      bul("bos-sepet").hidden = !!sepet.length;
      ozetiGoster(toplamlar(sepet));
    }
  }

  const kuponFormu = bul("kupon-formu");
  if (kuponFormu) {
    const kuponMesaji = bul("kupon-mesaji");
    kuponFormu.addEventListener("submit", olay => {
      olay.preventDefault();
      const kod = bul("kupon-kodu").value.trim().toUpperCase();
      if (!["OGRENCI20", "HOSGELDIN100"].includes(kod)) {
        kuponMesaji.textContent = "Geçersiz kupon kodu." + (kuponuOku() ? " Önceki kuponunuz hâlâ uygulanıyor." : "");
        kuponMesaji.className = "hata";
        return;
      }
      try {
        localStorage.setItem(KUPON, kod);
        kuponMesaji.textContent = kod + " kuponu uygulandı.";
        kuponMesaji.className = "basarili";
        yenile();
      } catch {
        kuponMesaji.textContent = "Kupon kaydedilemedi.";
        kuponMesaji.className = "hata";
      }
    });
  }

  const odemeFormu = bul("odeme-formu");
  if (odemeFormu) {
    const numara = bul("kart-numarasi");
    const kartSahibi = bul("kart-sahibi");
    const tarih = bul("son-kullanma");
    const cvv = bul("cvv");
    const kart = bul("sanal-kart");
    const gruplandir = rakamlar => (rakamlar.match(/.{1,4}/g) || []).join(" ");

    numara.addEventListener("input", () => {
      numara.value = gruplandir(numara.value.replace(/\D/g, "").slice(0, 16));
      bul("onizleme-numara").textContent = numara.value || "•••• •••• •••• ••••";
    });
    kartSahibi.addEventListener("input", () => {
      bul("onizleme-sahip").textContent = kartSahibi.value.trim() || "AD SOYAD";
    });
    tarih.addEventListener("input", () => {
      const rakamlar = tarih.value.replace(/\D/g, "").slice(0, 4);
      tarih.value = rakamlar.length > 2 ? rakamlar.slice(0, 2) + "/" + rakamlar.slice(2) : rakamlar;
      tarih.setCustomValidity("");
      bul("onizleme-tarih").textContent = tarih.value || "AA/YY";
    });
    cvv.addEventListener("focus", () => kart.classList.add("arka"));
    cvv.addEventListener("blur", () => kart.classList.remove("arka"));
    cvv.addEventListener("input", () => {
      cvv.value = cvv.value.replace(/\D/g, "").slice(0, 3);
      bul("onizleme-cvv").textContent = "•".repeat(cvv.value.length || 3);
    });

    for (const alan of [bul("ad-soyad"), bul("il"), bul("ilce"), bul("adres"), kartSahibi]) {
      alan.addEventListener("input", () => alan.setCustomValidity(""));
    }

    odemeFormu.addEventListener("submit", olay => {
      olay.preventDefault();
      for (const alan of [bul("ad-soyad"), bul("il"), bul("ilce"), bul("adres"), kartSahibi]) {
        alan.setCustomValidity(alan.value.trim() ? "" : "Bu alanı doldurun.");
      }
      const [ay, yil] = tarih.value.split("/").map(Number);
      const simdi = new Date();
      const gecmis = 2000 + yil < simdi.getFullYear() ||
        (2000 + yil === simdi.getFullYear() && ay < simdi.getMonth() + 1);
      tarih.setCustomValidity(gecmis ? "Kartın son kullanma tarihi geçmiş." : "");
      if (!odemeFormu.reportValidity()) return;

      const sepet = sepetiOku();
      if (!sepet.length) return yenile();
      const toplam = toplamlar(sepet)["genel-toplam"];
      const takip = "#SP-" + simdi.getFullYear() + "-" + (1000 + Math.floor(Math.random() * 9000));
      if (!sepetiTemizle()) return;
      const fis = bul("fis-urunleri");
      for (const urun of sepet) {
        const satir = document.createElement("li");
        satir.textContent = urun.ad + " × " + urun.adet;
        fis.append(satir);
      }
      bul("fis-takip").textContent = takip;
      bul("fis-alici").textContent = bul("ad-soyad").value.trim();
      bul("fis-toplam").textContent = tl(toplam);
      odemeFormu.reset();
      bul("bos-sepet").hidden = true;
      bul("siparis-onayi").hidden = false;
      bul("onay-baslik").focus();
      window.scrollTo(0, 0);
    });
  }

  Object.assign(window, { sepeteEkle, adetDegistir, urunuSil, sepetiTemizle });
  window.addEventListener("storage", olay => {
    if ([null, SEPET, KUPON].includes(olay.key)) yenile();
  });
  window.addEventListener("pageshow", yenile);
  yenile();
})();
