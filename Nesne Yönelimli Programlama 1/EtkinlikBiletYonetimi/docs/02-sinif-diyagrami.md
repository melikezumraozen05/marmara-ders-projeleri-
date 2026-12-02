# 2. Sınıf Diyagramı

```mermaid
classDiagram
    class Etkinlik {
        +int EtkinlikId
        +string Ad
        +string Tur
        +DateTime Tarih
        +int MekanId
        +int Kapasite
        +decimal TemelFiyat
        +string Aciklama
        +BiletFiyatiHesapla(string kategori) decimal
        +KapasiteKontrol(int satilanBilet) bool
    }
    class Konser {
        +string Sanatci
        +BiletFiyatiHesapla(string kategori) decimal
    }
    class Tiyatro {
        +string Yonetmen
        +BiletFiyatiHesapla(string kategori) decimal
        +KapasiteKontrol(int satilanBilet) bool
    }
    class Seminer {
        +string Konusmaci
        +BiletFiyatiHesapla(string kategori) decimal
    }
    class Mekan {
        +int MekanId
        +string Ad
        +string Adres
        +string Sehir
        +int Kapasite
    }
    class Katilimci {
        +int KatilimciId
        +string AdSoyad
        +string Eposta
        +string Telefon
        +int? Yas
    }
    class Bilet {
        +int BiletId
        +string BiletNo
        +int EtkinlikId
        +int KatilimciId
        +string Kategori
        +string KoltukNo
        +decimal Fiyat
        +DateTime SatisTarihi
        +bool GirisYapildi
        +DateTime? GirisZamani
    }

    Etkinlik <|-- Konser
    Etkinlik <|-- Tiyatro
    Etkinlik <|-- Seminer
    Mekan "1" --> "*" Etkinlik : barındırır
    Etkinlik "1" --> "*" Bilet : satılır
    Katilimci "1" --> "*" Bilet : satın alır
```

## Sınıfların açıklaması

| Sınıf | Görevi | İlgili OOP konusu |
|---|---|---|
| `Etkinlik` | Tüm etkinliklerin ortak özellikleri. `BiletFiyatiHesapla()` ve `KapasiteKontrol()` `virtual` olacak. | Taban sınıf, kapsülleme |
| `Konser` | VIP bilet fiyatı farklı hesaplanır. | Kalıtım, `override` |
| `Tiyatro` | Koltuk bazlı satış yapılır, koltuk kontrolü eklenir. | Kalıtım, `override` |
| `Seminer` | Öğrenci indirimi uygulanır. | Kalıtım, `override` |
| `Mekan` | Etkinliğin yapıldığı yer ve kapasitesi. | Sınıf, özellikler |
| `Katilimci` | Bilet alan kişi. İki kurucusu olacak: `(ad, eposta)` ve `(ad, eposta, telefon, yas)`. | Kurucu aşırı yükleme |
| `Bilet` | Bir katılımcının bir etkinlik için aldığı bilet. | İlişkiler |

## Sonraki haftalarda eklenecek sınıflar

- `VeriTabani` (Hafta 2): Veritabanı bağlantısı ve parametreli sorgular.
- `KapasiteDoluException` (Hafta 3): Kapasite dolunca fırlatılacak özel hata.
- `Gelir` (Hafta 4): `+`, `-`, `<`, `>`, `==`, `!=` operatörleri.
