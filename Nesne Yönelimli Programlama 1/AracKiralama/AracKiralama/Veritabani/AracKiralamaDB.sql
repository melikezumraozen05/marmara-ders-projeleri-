IF DB_ID(N'AracKiralamaDB') IS NULL
    CREATE DATABASE AracKiralamaDB;
GO
USE AracKiralamaDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @KilitSonucu int;
EXEC @KilitSonucu = sys.sp_getapplock
    @Resource = N'AracKiralama.Sema', @LockMode = N'Exclusive',
    @LockOwner = N'Transaction', @LockTimeout = 10000;
IF @KilitSonucu < 0
    THROW 50001, N'Veritabanı kurulum kilidi alınamadı.', 1;

IF OBJECT_ID(N'dbo.Araclar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Araclar
    (
        AracId int IDENTITY(1,1) CONSTRAINT PK_Araclar PRIMARY KEY,
        Marka nvarchar(50) NOT NULL,
        Model nvarchar(50) NOT NULL,
        Renk nvarchar(30) NOT NULL,
        UretimYili int NOT NULL CONSTRAINT CK_Araclar_Yil CHECK (UretimYili >= 1886),
        GunlukUcret decimal(10,2) NOT NULL CONSTRAINT CK_Araclar_Ucret CHECK (GunlukUcret > 0),
        KapiSayisi int NOT NULL CONSTRAINT CK_Araclar_Kapi CHECK (KapiSayisi BETWEEN 1 AND 6),
        YakitTuru nvarchar(30) NOT NULL
            CONSTRAINT CK_Araclar_Yakit CHECK (YakitTuru IN (N'Benzin', N'Dizel', N'Hibrit', N'Elektrik')),
        VitesTuru nvarchar(30) NOT NULL
            CONSTRAINT CK_Araclar_Vites CHECK (VitesTuru IN (N'Manuel', N'Otomatik')),
        Durum nvarchar(20) NOT NULL
            CONSTRAINT DF_Araclar_Durum DEFAULT N'Müsait'
            CONSTRAINT CK_Araclar_Durum CHECK (Durum IN (N'Müsait', N'Kirada'))
    );
END;

IF OBJECT_ID(N'dbo.Kiralamalar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kiralamalar
    (
        KiralamaId int IDENTITY(1,1) CONSTRAINT PK_Kiralamalar PRIMARY KEY,
        AracId int NOT NULL CONSTRAINT FK_Kiralamalar_Araclar REFERENCES dbo.Araclar(AracId),
        MusteriAdSoyad nvarchar(100) NOT NULL,
        Telefon nvarchar(20) NOT NULL,
        BaslangicTarihi date NOT NULL,
        GunSayisi int NOT NULL CONSTRAINT CK_Kiralamalar_Gun CHECK (GunSayisi >= 1),
        ToplamUcret decimal(10,2) NOT NULL
            CONSTRAINT CK_Kiralamalar_Toplam CHECK (ToplamUcret >= 0),
        TeslimDurumu nvarchar(20) NOT NULL
            CONSTRAINT DF_Kiralamalar_Durum DEFAULT N'Kirada'
            CONSTRAINT CK_Kiralamalar_Durum CHECK (TeslimDurumu IN (N'Kirada', N'Teslim Edildi'))
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Kiralamalar') AND name = N'UX_Kiralamalar_Aktif')
    CREATE UNIQUE INDEX UX_Kiralamalar_Aktif ON dbo.Kiralamalar(AracId)
        WHERE TeslimDurumu = N'Kirada';

COMMIT TRANSACTION;
GO
