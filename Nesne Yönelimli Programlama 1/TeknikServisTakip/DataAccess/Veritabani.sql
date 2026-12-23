CREATE TABLE IF NOT EXISTS Musteriler (
    Id INTEGER PRIMARY KEY,
    AdSoyad TEXT NOT NULL,
    Telefon TEXT NOT NULL,
    Eposta TEXT NOT NULL DEFAULT '',
    Adres TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Personeller (
    Id INTEGER PRIMARY KEY,
    AdSoyad TEXT NOT NULL,
    Telefon TEXT NOT NULL,
    PersonelNo TEXT NOT NULL UNIQUE,
    Uzmanlik TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Cihazlar (
    Id INTEGER PRIMARY KEY,
    MusteriId INTEGER NOT NULL REFERENCES Musteriler(Id),
    CihazTuru INTEGER NOT NULL CHECK (CihazTuru IN (1, 2)),
    Marka TEXT NOT NULL CHECK (length(trim(Marka)) > 0),
    Model TEXT NOT NULL CHECK (length(trim(Model)) > 0),
    SeriNo TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK (length(SeriNo) BETWEEN 4 AND 40),
    EkBilgi TEXT NOT NULL CHECK (length(trim(EkBilgi)) > 0),
    Islemci TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS IsEmirleri (
    Id INTEGER PRIMARY KEY,
    CihazId INTEGER NOT NULL REFERENCES Cihazlar(Id),
    PersonelId INTEGER NOT NULL REFERENCES Personeller(Id),
    ArizaAciklamasi TEXT NOT NULL CHECK (length(trim(ArizaAciklamasi)) >= 10),
    Durum INTEGER NOT NULL CHECK (Durum IN (1, 2, 3, 4)),
    TeslimTarihi TEXT NOT NULL,
    TahminiUcret NUMERIC NOT NULL CHECK (TahminiUcret BETWEEN 0 AND 99999999.99),
    YapilanIslem TEXT NOT NULL DEFAULT '',
    CHECK (Durum <> 4 OR length(trim(YapilanIslem)) > 0)
);

CREATE TRIGGER IF NOT EXISTS TamamlananEmriBekletme
BEFORE UPDATE OF Durum ON IsEmirleri
WHEN OLD.Durum = 4 AND NEW.Durum = 1
BEGIN
    SELECT RAISE(ABORT, 'Tamamlanan iş emri tekrar Bekliyor durumuna alınamaz.');
END;

INSERT OR IGNORE INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik) VALUES
    ('Deniz Kaya', '05550100101', 'PRS-001', 'Bilgisayar'),
    ('Ece Demir', '05550100102', 'PRS-002', 'Mobil Cihaz');
