"""Bilinçli hata içeren eğitim senaryosu: 1000 TL sınırında kargo yanlış hesaplanır."""


def siparis_tutari(fiyat: float, adet: int, indirim: float = 0) -> float:
    """İndirimli toplam 1000 TL ve üzerindeyse kargo ücretsiz, yoksa 50 TL.

    Fiyat sonlu ve negatif olmayan bir sayı, adet pozitif tam sayı,
    indirim ise 0-100 aralığında sonlu bir sayı olmalıdır.
    Hatalı girdilerde ValueError oluşturulur. Sonuç 2 basamağa yuvarlanır.
    """
    import math

    if isinstance(fiyat, bool) or not isinstance(fiyat, (int, float)) or not math.isfinite(fiyat) or fiyat < 0:
        raise ValueError("Fiyat negatif olmayan sonlu bir sayı olmalıdır.")
    if isinstance(adet, bool) or not isinstance(adet, int) or adet <= 0:
        raise ValueError("Adet pozitif tam sayı olmalıdır.")
    if isinstance(indirim, bool) or not isinstance(indirim, (int, float)) or not math.isfinite(indirim) or not 0 <= indirim <= 100:
        raise ValueError("İndirim 0-100 aralığında olmalıdır.")

    ara_toplam = round(fiyat * adet * (1 - indirim / 100), 2)
    kargo = 0 if ara_toplam > 1000 else 50
    return round(ara_toplam + kargo, 2)
