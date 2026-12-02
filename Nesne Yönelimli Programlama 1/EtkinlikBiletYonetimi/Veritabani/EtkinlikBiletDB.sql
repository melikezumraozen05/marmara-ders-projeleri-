/* =====================================================================
   Etkinlik ve Bilet Yönetimi - Veritabanı Scripti (Hafta 1)
   Sunucu : SQL Server / LocalDB  ->  (localdb)\MSSQLLocalDB
   İçerik : 4 tablo + 3 mekan, 8 etkinlik, 10 katılımcı, 12 bilet

   Script tekrar çalıştırılabilir: tablolar silinip yeniden oluşturulur,
   bu yüzden veritabanına sonradan eklenen veriler de silinir.
   ===================================================================== */

IF DB_ID(N'EtkinlikBiletDB') IS NULL
    CREATE DATABASE EtkinlikBiletDB;
GO

USE EtkinlikBiletDB;
GO

/* ---------- Eski tabloları sil (önce bağımlı olanlar) ---------- */
IF OBJECT_ID(N'dbo.Biletler', N'U')     IS NOT NULL DROP TABLE dbo.Biletler;
IF OBJECT_ID(N'dbo.Etkinlikler', N'U')  IS NOT NULL DROP TABLE dbo.Etkinlikler;
IF OBJECT_ID(N'dbo.Katilimcilar', N'U') IS NOT NULL DROP TABLE dbo.Katilimcilar;
IF OBJECT_ID(N'dbo.Mekanlar', N'U')     IS NOT NULL DROP TABLE dbo.Mekanlar;
GO

/* ---------- Tablolar ---------- */

CREATE TABLE dbo.Mekanlar
(
    MekanId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Mekanlar PRIMARY KEY,
    Ad        NVARCHAR(100) NOT NULL,
    Adres     NVARCHAR(200) NOT NULL,
    Sehir     NVARCHAR(50)  NOT NULL,
    Kapasite  INT           NOT NULL CONSTRAINT CK_Mekanlar_Kapasite CHECK (Kapasite > 0)
);

CREATE TABLE dbo.Etkinlikler
(
    EtkinlikId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Etkinlikler PRIMARY KEY,
    Ad          NVARCHAR(150) NOT NULL,
    Tur         NVARCHAR(20)  NOT NULL
                CONSTRAINT CK_Etkinlikler_Tur CHECK (Tur IN (N'Konser', N'Tiyatro', N'Seminer')),
    Tarih       DATETIME      NOT NULL,
    MekanId     INT           NOT NULL
                CONSTRAINT FK_Etkinlikler_Mekanlar REFERENCES dbo.Mekanlar (MekanId),
    Kapasite    INT           NOT NULL CONSTRAINT CK_Etkinlikler_Kapasite CHECK (Kapasite > 0),
    TemelFiyat  DECIMAL(10,2) NOT NULL CONSTRAINT CK_Etkinlikler_Fiyat CHECK (TemelFiyat >= 0),
    Sanatci     NVARCHAR(100) NULL,   -- sadece Konser
    Yonetmen    NVARCHAR(100) NULL,   -- sadece Tiyatro
    Konusmaci   NVARCHAR(100) NULL,   -- sadece Seminer
    Aciklama    NVARCHAR(500) NULL
);

CREATE TABLE dbo.Katilimcilar
(
    KatilimciId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Katilimcilar PRIMARY KEY,
    AdSoyad      NVARCHAR(100) NOT NULL,
    Eposta       NVARCHAR(150) NOT NULL CONSTRAINT UQ_Katilimcilar_Eposta UNIQUE,
    Telefon      NVARCHAR(20)  NULL,
    Yas          INT           NULL CONSTRAINT CK_Katilimcilar_Yas CHECK (Yas BETWEEN 0 AND 120),
    KayitTarihi  DATETIME      NOT NULL CONSTRAINT DF_Katilimcilar_KayitTarihi DEFAULT (GETDATE())
);

CREATE TABLE dbo.Biletler
(
    BiletId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Biletler PRIMARY KEY,
    BiletNo       NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Biletler_BiletNo UNIQUE,
    EtkinlikId    INT           NOT NULL
                  CONSTRAINT FK_Biletler_Etkinlikler REFERENCES dbo.Etkinlikler (EtkinlikId),
    KatilimciId   INT           NOT NULL
                  CONSTRAINT FK_Biletler_Katilimcilar REFERENCES dbo.Katilimcilar (KatilimciId),
    Kategori      NVARCHAR(20)  NOT NULL CONSTRAINT DF_Biletler_Kategori DEFAULT (N'Standart')
                  CONSTRAINT CK_Biletler_Kategori CHECK (Kategori IN (N'Standart', N'VIP', N'Ogrenci')),
    KoltukNo      NVARCHAR(10)  NULL,  -- sadece Tiyatro
    Fiyat         DECIMAL(10,2) NOT NULL CONSTRAINT CK_Biletler_Fiyat CHECK (Fiyat >= 0),
    SatisTarihi   DATETIME      NOT NULL CONSTRAINT DF_Biletler_SatisTarihi DEFAULT (GETDATE()),
    GirisYapildi  BIT           NOT NULL CONSTRAINT DF_Biletler_GirisYapildi DEFAULT (0),
    GirisZamani   DATETIME      NULL
);
GO

-- Aynı etkinlikte aynı koltuk iki kez satılamaz (koltuksuz biletler hariç)
CREATE UNIQUE INDEX UX_Biletler_EtkinlikKoltuk
    ON dbo.Biletler (EtkinlikId, KoltukNo)
    WHERE KoltukNo IS NOT NULL;
GO

/* ---------- Örnek veri: 3 mekan ---------- */
INSERT INTO dbo.Mekanlar (Ad, Adres, Sehir, Kapasite) VALUES
(N'Kültür Merkezi Büyük Salon', N'Cumhuriyet Cad. No:12',      N'İstanbul', 500),
(N'Şehir Tiyatrosu Sahnesi',    N'Atatürk Bulvarı No:45',      N'İstanbul', 250),
(N'Üniversite Kongre Salonu',   N'Kampüs Yolu, Merkez Kampüs', N'İstanbul', 150);

/* ---------- Örnek veri: 8 etkinlik (3 konser, 3 tiyatro, 2 seminer) ----------
   "Kumdan Kaleler" geçmiş tarihli: "geçmiş etkinliğe bilet satılamaz" testi için. */
INSERT INTO dbo.Etkinlikler (Ad, Tur, Tarih, MekanId, Kapasite, TemelFiyat, Sanatci, Yonetmen, Konusmaci, Aciklama) VALUES
(N'Kış Konseri - Akustik Gece', N'Konser',  '2026-12-19 20:30', 1, 500, 350.00, N'Deniz Akustik Grubu', NULL, NULL, N'Akustik pop ve halk ezgileri'),
(N'Yılbaşı Caz Gecesi',         N'Konser',  '2026-12-30 21:00', 1, 400, 450.00, N'Kuartet Mavi',        NULL, NULL, N'Yeni yıla caz ile merhaba'),
(N'Bahar Rock Festivali',       N'Konser',  '2027-03-14 19:00', 1, 500, 300.00, N'Gece Yolcuları',      NULL, NULL, N'Yerli rock grupları aynı sahnede'),
(N'Hamlet',                     N'Tiyatro', '2026-12-12 20:00', 2, 250, 200.00, NULL, N'Selin Kara',   NULL, N'Shakespeare uyarlaması, 2 perde'),
(N'Cimri',                      N'Tiyatro', '2027-01-16 20:00', 2, 250, 180.00, NULL, N'Murat Ersoy',  NULL, N'Molière komedisi'),
(N'Kumdan Kaleler',             N'Tiyatro', '2026-11-21 20:00', 2, 200, 150.00, NULL, N'Ece Tan',      NULL, N'Geçmiş etkinlik (test verisi)'),
(N'Yapay Zekâya Giriş',         N'Seminer', '2026-12-17 14:00', 3, 150, 100.00, NULL, NULL, N'Dr. Ali Yıldız',  N'Temel kavramlar ve örnek uygulamalar'),
(N'Girişimcilik ve Kariyer',    N'Seminer', '2027-02-25 13:30', 3, 120,  80.00, NULL, NULL, N'Zeynep Arslan',   N'Öğrencilere yönelik kariyer semineri');

/* ---------- Örnek veri: 10 katılımcı ---------- */
INSERT INTO dbo.Katilimcilar (AdSoyad, Eposta, Telefon, Yas) VALUES
(N'Ayşe Yılmaz',    N'ayse.yilmaz@example.com',    N'0555 000 00 01', 24),
(N'Mehmet Demir',   N'mehmet.demir@example.com',   N'0555 000 00 02', 31),
(N'Elif Kaya',      N'elif.kaya@example.com',      N'0555 000 00 03', 20),
(N'Can Öztürk',     N'can.ozturk@example.com',     N'0555 000 00 04', 42),
(N'Zehra Çelik',    N'zehra.celik@example.com',    N'0555 000 00 05', 27),
(N'Burak Şahin',    N'burak.sahin@example.com',    N'0555 000 00 06', 35),
(N'Selin Aydın',    N'selin.aydin@example.com',    N'0555 000 00 07', 22),
(N'Emre Koç',       N'emre.koc@example.com',       NULL,              NULL),
(N'Deniz Arslan',   N'deniz.arslan@example.com',   N'0555 000 00 09', 19),
(N'Gizem Polat',    N'gizem.polat@example.com',    N'0555 000 00 10', 21);

/* ---------- Örnek veri: 12 bilet ----------
   Taslak fiyat kuralları: Konser VIP = temel fiyat x 2, Seminer öğrenci = %50 indirim.
   Geçmiş etkinliğin biletlerinde giriş yapılmış olarak işaretlendi. */
INSERT INTO dbo.Biletler (BiletNo, EtkinlikId, KatilimciId, Kategori, KoltukNo, Fiyat, SatisTarihi, GirisYapildi, GirisZamani) VALUES
(N'TKT-0001', 1,  1, N'Standart', NULL,   350.00, '2026-11-25 10:15', 0, NULL),
(N'TKT-0002', 1,  2, N'VIP',      NULL,   700.00, '2026-11-25 10:20', 0, NULL),
(N'TKT-0003', 1,  3, N'Standart', NULL,   350.00, '2026-11-26 14:05', 0, NULL),
(N'TKT-0004', 2,  4, N'VIP',      NULL,   900.00, '2026-11-27 11:40', 0, NULL),
(N'TKT-0005', 4,  5, N'Standart', N'A-12', 200.00, '2026-11-28 16:30', 0, NULL),
(N'TKT-0006', 4,  6, N'Standart', N'A-13', 200.00, '2026-11-28 16:32', 0, NULL),
(N'TKT-0007', 5,  1, N'Standart', N'C-05', 180.00, '2026-11-29 12:00', 0, NULL),
(N'TKT-0008', 6,  7, N'Standart', N'B-03', 150.00, '2026-11-10 09:45', 1, '2026-11-21 19:42'),
(N'TKT-0009', 6,  8, N'Standart', N'B-04', 150.00, '2026-11-10 09:47', 1, '2026-11-21 19:47'),
(N'TKT-0010', 7,  9, N'Ogrenci',  NULL,    50.00, '2026-11-30 13:10', 0, NULL),
(N'TKT-0011', 7, 10, N'Standart', NULL,   100.00, '2026-11-30 13:25', 0, NULL),
(N'TKT-0012', 8,  3, N'Ogrenci',  NULL,    40.00, '2026-12-01 15:00', 0, NULL);
GO

/* ---------- Kontrol: kayıt sayıları ---------- */
SELECT 'Mekanlar' AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Mekanlar
UNION ALL SELECT 'Etkinlikler',  COUNT(*) FROM dbo.Etkinlikler
UNION ALL SELECT 'Katilimcilar', COUNT(*) FROM dbo.Katilimcilar
UNION ALL SELECT 'Biletler',     COUNT(*) FROM dbo.Biletler;
GO
