CREATE TABLE Mekanlar
(
    MekanId   INTEGER PRIMARY KEY,
    Ad        NVARCHAR(100) NOT NULL,
    Adres     NVARCHAR(200) NOT NULL,
    Sehir     NVARCHAR(50)  NOT NULL,
    Kapasite  INT           NOT NULL CONSTRAINT CK_Mekanlar_Kapasite CHECK (Kapasite > 0)
);

CREATE TABLE Etkinlikler
(
    EtkinlikId  INTEGER PRIMARY KEY,
    Ad          NVARCHAR(150) NOT NULL,
    Tur         NVARCHAR(20)  NOT NULL
                CONSTRAINT CK_Etkinlikler_Tur CHECK (Tur IN ('Konser', 'Tiyatro', 'Seminer', 'Sinema')),
    Tarih       DATETIME      NOT NULL,
    MekanId     INT           NOT NULL
                CONSTRAINT FK_Etkinlikler_Mekanlar REFERENCES Mekanlar (MekanId),
    Kapasite    INT           NOT NULL CONSTRAINT CK_Etkinlikler_Kapasite CHECK (Kapasite > 0),
    TemelFiyat  DECIMAL(10,2) NOT NULL CONSTRAINT CK_Etkinlikler_Fiyat CHECK (TemelFiyat >= 0),
    Sanatci     NVARCHAR(100) NULL,   -- sadece Konser
    Yonetmen    NVARCHAR(100) NULL,   -- sadece Tiyatro
    Konusmaci   NVARCHAR(100) NULL,   -- sadece Seminer
    Aciklama    NVARCHAR(500) NULL
);

CREATE TABLE Katilimcilar
(
    KatilimciId  INTEGER PRIMARY KEY,
    AdSoyad      NVARCHAR(100) NOT NULL,
    Eposta       NVARCHAR(150) NOT NULL CONSTRAINT UQ_Katilimcilar_Eposta UNIQUE,
    Telefon      NVARCHAR(20)  NULL,
    Yas          INT           NULL CONSTRAINT CK_Katilimcilar_Yas CHECK (Yas BETWEEN 0 AND 120),
    KayitTarihi  DATETIME      NOT NULL CONSTRAINT DF_Katilimcilar_KayitTarihi DEFAULT (datetime('now', 'localtime'))
);

CREATE TABLE Biletler
(
    BiletId       INTEGER PRIMARY KEY,
    BiletNo       NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Biletler_BiletNo UNIQUE,
    EtkinlikId    INT           NOT NULL
                  CONSTRAINT FK_Biletler_Etkinlikler REFERENCES Etkinlikler (EtkinlikId),
    KatilimciId   INT           NOT NULL
                  CONSTRAINT FK_Biletler_Katilimcilar REFERENCES Katilimcilar (KatilimciId),
    Kategori      NVARCHAR(20)  NOT NULL CONSTRAINT DF_Biletler_Kategori DEFAULT ('Standart')
                  CONSTRAINT CK_Biletler_Kategori CHECK (Kategori IN ('Standart', 'VIP', 'Ogrenci')),
    KoltukNo      NVARCHAR(10)  NULL,  -- sadece Tiyatro
    Fiyat         DECIMAL(10,2) NOT NULL CONSTRAINT CK_Biletler_Fiyat CHECK (Fiyat >= 0),
    SatisTarihi   DATETIME      NOT NULL CONSTRAINT DF_Biletler_SatisTarihi DEFAULT (datetime('now', 'localtime')),
    GirisYapildi  BIT           NOT NULL CONSTRAINT DF_Biletler_GirisYapildi DEFAULT (0),
    GirisZamani   DATETIME      NULL
);

-- Aynı etkinlikte aynı koltuk iki kez satılamaz (koltuksuz biletler hariç)
CREATE UNIQUE INDEX UX_Biletler_EtkinlikKoltuk
    ON Biletler (EtkinlikId, KoltukNo)
    WHERE KoltukNo IS NOT NULL;

/* ---------- Örnek veri: 3 mekan ---------- */
INSERT INTO Mekanlar (Ad, Adres, Sehir, Kapasite) VALUES
('Kültür Merkezi Büyük Salon', 'Cumhuriyet Cad. No:12',      'İstanbul', 500),
('Şehir Tiyatrosu Sahnesi',    'Atatürk Bulvarı No:45',      'İstanbul', 250),
('Üniversite Kongre Salonu',   'Kampüs Yolu, Merkez Kampüs', 'İstanbul', 150);

/* ---------- Örnek veri: 8 etkinlik (3 konser, 3 tiyatro, 2 seminer) ----------
   "Kumdan Kaleler" geçmiş tarihli: "geçmiş etkinliğe bilet satılamaz" testi için. */
INSERT INTO Etkinlikler (Ad, Tur, Tarih, MekanId, Kapasite, TemelFiyat, Sanatci, Yonetmen, Konusmaci, Aciklama) VALUES
('Kış Konseri - Akustik Gece', 'Konser',  datetime('now', 'localtime', 'start of day', '+2 days', '+19 hours'), 1, 500, 350.00, 'Deniz Akustik Grubu', NULL, NULL, 'Akustik pop ve halk ezgileri'),
('Yılbaşı Caz Gecesi',         'Konser',  datetime('now', 'localtime', 'start of day', '+6 days', '+19 hours'), 1, 400, 450.00, 'Kuartet Mavi',        NULL, NULL, 'Yeni yıla caz ile merhaba'),
('Bahar Rock Festivali',       'Konser',  datetime('now', 'localtime', 'start of day', '+90 days', '+19 hours'), 1, 500, 300.00, 'Gece Yolcuları',      NULL, NULL, 'Yerli rock grupları aynı sahnede'),
('Hamlet',                     'Tiyatro', datetime('now', 'localtime', 'start of day', '+4 days', '+19 hours'), 2, 250, 200.00, NULL, 'Selin Kara',   NULL, 'Shakespeare uyarlaması, 2 perde'),
('Cimri',                      'Tiyatro', datetime('now', 'localtime', 'start of day', '+20 days', '+19 hours'), 2, 250, 180.00, NULL, 'Murat Ersoy',  NULL, 'Molière komedisi'),
('Kumdan Kaleler',             'Tiyatro', datetime('now', 'localtime', 'start of day', '-10 days', '+19 hours'), 2, 200, 150.00, NULL, 'Ece Tan',      NULL, 'Geçmiş etkinlik (test verisi)'),
('Yapay Zekâya Giriş',         'Seminer', datetime('now', 'localtime', 'start of day', '+3 days', '+19 hours'), 3, 150, 100.00, NULL, NULL, 'Dr. Ali Yıldız',  'Temel kavramlar ve örnek uygulamalar'),
('Girişimcilik ve Kariyer',    'Seminer', datetime('now', 'localtime', 'start of day', '+14 days', '+19 hours'), 3, 120,  80.00, NULL, NULL, 'Zeynep Arslan',   'Öğrencilere yönelik kariyer semineri');

/* ---------- Örnek veri: 10 katılımcı ---------- */
INSERT INTO Katilimcilar (AdSoyad, Eposta, Telefon, Yas) VALUES
('Ayşe Yılmaz',    'ayse.yilmaz@example.com',    '0555 000 00 01', 24),
('Mehmet Demir',   'mehmet.demir@example.com',   '0555 000 00 02', 31),
('Elif Kaya',      'elif.kaya@example.com',      '0555 000 00 03', 20),
('Can Öztürk',     'can.ozturk@example.com',     '0555 000 00 04', 42),
('Zehra Çelik',    'zehra.celik@example.com',    '0555 000 00 05', 27),
('Burak Şahin',    'burak.sahin@example.com',    '0555 000 00 06', 35),
('Selin Aydın',    'selin.aydin@example.com',    '0555 000 00 07', 22),
('Emre Koç',       'emre.koc@example.com',       NULL,              NULL),
('Deniz Arslan',   'deniz.arslan@example.com',   '0555 000 00 09', 19),
('Gizem Polat',    'gizem.polat@example.com',    '0555 000 00 10', 21);

/* ---------- Örnek veri: 12 bilet ----------
   Taslak fiyat kuralları: Konser VIP = temel fiyat x 2, Seminer öğrenci = %50 indirim.
   Geçmiş etkinliğin biletlerinde giriş yapılmış olarak işaretlendi. */
INSERT INTO Biletler (BiletNo, EtkinlikId, KatilimciId, Kategori, KoltukNo, Fiyat, SatisTarihi, GirisYapildi, GirisZamani) VALUES
('TKT-0001', 1,  1, 'Standart', NULL,   350.00, datetime('now','localtime','-2 days'), 0, NULL),
('TKT-0002', 1,  2, 'VIP',      NULL,   700.00, datetime('now','localtime','-3 days'), 0, NULL),
('TKT-0003', 1,  3, 'Standart', NULL,   350.00, datetime('now','localtime','-4 days'), 0, NULL),
('TKT-0004', 2,  4, 'VIP',      NULL,   900.00, datetime('now','localtime','-5 days'), 0, NULL),
('TKT-0005', 4,  5, 'Standart', 'A-12', 200.00, datetime('now','localtime','-6 days'), 0, NULL),
('TKT-0006', 4,  6, 'Standart', 'A-13', 200.00, datetime('now','localtime','-7 days'), 0, NULL),
('TKT-0007', 5,  1, 'Standart', 'C-05', 180.00, datetime('now','localtime','-8 days'), 0, NULL),
('TKT-0008', 6,  7, 'Standart', 'B-03', 150.00, datetime('now','localtime','-15 days'), 1, datetime('now','localtime','-10 days')),
('TKT-0009', 6,  8, 'Standart', 'B-04', 150.00, datetime('now','localtime','-15 days'), 1, datetime('now','localtime','-10 days')),
('TKT-0010', 7,  9, 'Ogrenci',  NULL,    50.00, datetime('now','localtime','-11 days'), 0, NULL),
('TKT-0011', 7, 10, 'Standart', NULL,   100.00, datetime('now','localtime','-12 days'), 0, NULL),
('TKT-0012', 8,  3, 'Ogrenci',  NULL,    40.00, datetime('now','localtime','-13 days'), 0, NULL);

INSERT INTO Etkinlikler (Ad, Tur, Tarih, MekanId, Kapasite, TemelFiyat, Yonetmen, Aciklama)
VALUES ('Kampüste Film Gecesi', 'Sinema', datetime('now', 'localtime', 'start of day', '+5 days', '+18 hours'),
        2, 80, 150, NULL, 'Örnek sinema seansı');
INSERT INTO Biletler (BiletNo, EtkinlikId, KatilimciId, Kategori, KoltukNo, Fiyat, SatisTarihi)
VALUES ('TKT-DEMO-SINEMA', (SELECT EtkinlikId FROM Etkinlikler WHERE Ad = 'Kampüste Film Gecesi'),
        1, 'Standart', 'A-01', 150, datetime('now','localtime'));
