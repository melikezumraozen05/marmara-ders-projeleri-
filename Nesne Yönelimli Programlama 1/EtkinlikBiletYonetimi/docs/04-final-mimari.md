# Sınıflar ve veritabanı

```mermaid
classDiagram
    direction TB
    Etkinlik <|-- Konser
    Etkinlik <|-- Seminer
    Etkinlik <|-- Tiyatro
    Tiyatro <|-- Sinema
    Mekan "1" --> "*" Etkinlik
    Etkinlik "1" --> "*" Bilet
    Katilimci "1" --> "*" Bilet
    class Etkinlik {
        +BiletFiyatiHesapla(kategori) decimal
        +KapasiteKontrol(satilanBilet, koltukNo) bool
    }
```

```mermaid
erDiagram
    MEKANLAR ||--o{ ETKINLIKLER : "barındırır"
    ETKINLIKLER ||--o{ BILETLER : "satılır"
    KATILIMCILAR ||--o{ BILETLER : "alır"
    MEKANLAR {
        int MekanId PK
        int Kapasite
    }
    ETKINLIKLER {
        int EtkinlikId PK
        int MekanId FK
        string Tur
        datetime Tarih
        int Kapasite
    }
    BILETLER {
        int BiletId PK
        int EtkinlikId FK
        int KatilimciId FK
        string BiletNo UK
        string KoltukNo
        datetime SatisTarihi
        bool GirisYapildi
        datetime GirisZamani
    }
    KATILIMCILAR {
        int KatilimciId PK
        string Eposta UK
    }
```

| OOP konusu | Örnek |
|---|---|
| Kalıtım ve çok biçimlilik | `Konser` ve `Seminer`, `Etkinlik` fiyat kuralını değiştirir. `Sinema` tiyatronun koltuk kuralını kullanır. |
| Kurucu aşırı yükleme | `Katilimci` için temel ve ayrıntılı kurucular |
| Operatörler | `Gelir` değerinde toplama, çıkarma, karşılaştırma ve değer eşitliği |
| Kaynak yönetimi | `VeriTabani` bağlantıları ve işlemleri, giriş köprüsü ve Bluetooth portu |
| Hata yönetimi | `KapasiteDoluException`, dolu etkinlikte satışın durması |

Bilet numarası QR içine yazılır. Kullanım durumu ve giriş saati veritabanında saklanır. Gişede seçilen etkinlikle eşleşen ve kullanılmamış bilet tek işlemde onaylanır. Satış tahmini, gündelik adetlere doğrusal regresyon uygular. Giriş güvenliği veya kimlik doğrulama kararlarını tahmin modeli vermez.
