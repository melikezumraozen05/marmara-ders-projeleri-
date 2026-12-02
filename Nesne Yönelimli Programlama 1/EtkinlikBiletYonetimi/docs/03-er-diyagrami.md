# 3. ER Diyagramı

```mermaid
erDiagram
    Mekanlar ||--o{ Etkinlikler : "barındırır"
    Etkinlikler ||--o{ Biletler : "satılır"
    Katilimcilar ||--o{ Biletler : "satın alır"

    Mekanlar {
        int MekanId PK
        nvarchar Ad
        nvarchar Adres
        nvarchar Sehir
        int Kapasite
    }
    Etkinlikler {
        int EtkinlikId PK
        nvarchar Ad
        nvarchar Tur "Konser / Tiyatro / Seminer"
        datetime Tarih
        int MekanId FK
        int Kapasite
        decimal TemelFiyat
        nvarchar Sanatci "sadece Konser"
        nvarchar Yonetmen "sadece Tiyatro"
        nvarchar Konusmaci "sadece Seminer"
        nvarchar Aciklama
    }
    Katilimcilar {
        int KatilimciId PK
        nvarchar AdSoyad
        nvarchar Eposta UK
        nvarchar Telefon
        int Yas
        datetime KayitTarihi
    }
    Biletler {
        int BiletId PK
        nvarchar BiletNo UK
        int EtkinlikId FK
        int KatilimciId FK
        nvarchar Kategori "Standart / VIP / Ogrenci"
        nvarchar KoltukNo "sadece Tiyatro"
        decimal Fiyat
        datetime SatisTarihi
        bit GirisYapildi
        datetime GirisZamani
    }
```

## Tasarım kararları

- **Tek etkinlik tablosu + `Tur` sütunu:** Konser, tiyatro ve seminer ayrı tablolar yerine tek `Etkinlikler` tablosunda tutulur. Hangi C# sınıfının (`Konser`, `Tiyatro`, `Seminer`) oluşturulacağına `Tur` sütununa bakılarak karar verilir. Türe özel alanlar (`Sanatci`, `Yonetmen`, `Konusmaci`) boş bırakılabilir.
- **İlişkiler:** Bir mekanda birden çok etkinlik olur (1–N). Bir etkinliğin birden çok bileti olur (1–N). Bir katılımcı birden çok bilet alabilir (1–N). `Biletler` tablosu, etkinlik ile katılımcı arasındaki çoka çok ilişkiyi kurar.
- **Kısıtlar:**
  - `Tur` yalnızca `Konser`, `Tiyatro`, `Seminer` olabilir (CHECK).
  - `Kategori` yalnızca `Standart`, `VIP`, `Ogrenci` olabilir (CHECK).
  - Kapasite ve fiyat negatif olamaz (CHECK).
  - `Eposta` ve `BiletNo` tekildir (UNIQUE).
  - Aynı etkinlikte aynı koltuk iki kez satılamaz (filtrelenmiş UNIQUE indeks).
- **Giriş kontrolü için:** `GirisYapildi` ve `GirisZamani` sütunları şimdiden eklendi; Hafta 4'teki giriş ekranında kullanılacak.
