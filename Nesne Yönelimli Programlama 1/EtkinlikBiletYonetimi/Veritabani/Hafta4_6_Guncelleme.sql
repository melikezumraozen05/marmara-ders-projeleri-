-- Var olan SQL Server veritabanındaki kayıtları koruyarak sinema türünü etkinleştirir.
USE EtkinlikBiletDB;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.CK_Etkinlikler_Tur', N'C') IS NOT NULL
    ALTER TABLE dbo.Etkinlikler DROP CONSTRAINT CK_Etkinlikler_Tur;
ALTER TABLE dbo.Etkinlikler WITH CHECK ADD CONSTRAINT CK_Etkinlikler_Tur
    CHECK (Tur IN (N'Konser', N'Tiyatro', N'Seminer', N'Sinema'));
COMMIT TRANSACTION;
GO
