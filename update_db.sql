USE AkilliSinifDB;
GO

-- 1. Alter Olcumler table to include new columns
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Olcumler]') AND name = 'Nem')
BEGIN
    ALTER TABLE [dbo].[Olcumler] ADD [Nem] DECIMAL(5, 2) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Olcumler]') AND name = 'IsikOrani')
BEGIN
    ALTER TABLE [dbo].[Olcumler] ADD [IsikOrani] INT NULL;
END
GO

-- 2. Alter View Vw_SinifOlcumRaporu
CREATE OR ALTER VIEW [dbo].[Vw_SinifOlcumRaporu] AS
SELECT 
    sn.SinifAdi,
    se.SensorTipi,
    o.Sicaklik,
    o.CO2_Degeri,
    o.Nem,
    o.IsikOrani,
    CASE 
        WHEN o.CO2_Degeri > 1000 THEN 'Dolu'
        WHEN se.Durum = 'Pasif' THEN 'Kapalı'
        ELSE 'Boş'
    END AS SinifDurumu,
    o.KayitZamani
FROM 
    Siniflar sn
JOIN 
    Sensorler se ON sn.SinifID = se.SinifID
LEFT JOIN 
    Olcumler o ON se.SensorID = o.SensorID;
GO

-- 3. Alter Stored Procedure Sp_YeniOlcumEkle
CREATE OR ALTER PROCEDURE [dbo].[Sp_YeniOlcumEkle]
    @SensorID INT,
    @Sicaklik DECIMAL(5,2),
    @CO2_Degeri INT,
    @Nem DECIMAL(5,2) = NULL,
    @IsikOrani INT = NULL,
    @DolulukDurumu BIT
AS
BEGIN
    INSERT INTO Olcumler (SensorID, Sicaklik, CO2_Degeri, Nem, IsikOrani, KayitZamani)
    VALUES (@SensorID, @Sicaklik, @CO2_Degeri, @Nem, @IsikOrani, GETDATE());
END;
GO

-- 4. Seed New Classrooms if not exist
IF NOT EXISTS(SELECT 1 FROM Siniflar WHERE SinifAdi = 'Kutuphane')
    INSERT INTO Siniflar (SinifAdi) VALUES ('Kutuphane');

IF NOT EXISTS(SELECT 1 FROM Siniflar WHERE SinifAdi = 'Toplanti Odasi')
    INSERT INTO Siniflar (SinifAdi) VALUES ('Toplanti Odasi');

IF NOT EXISTS(SELECT 1 FROM Siniflar WHERE SinifAdi = 'Makine Lab')
    INSERT INTO Siniflar (SinifAdi) VALUES ('Makine Lab');

-- 5. Add Sensors to New Classrooms
DECLARE @LibId INT = (SELECT SinifID FROM Siniflar WHERE SinifAdi = 'Kutuphane');
DECLARE @MeetId INT = (SELECT SinifID FROM Siniflar WHERE SinifAdi = 'Toplanti Odasi');
DECLARE @LabId INT = (SELECT SinifID FROM Siniflar WHERE SinifAdi = 'Makine Lab');

IF @LibId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM Sensorler WHERE SinifID = @LibId)
    INSERT INTO Sensorler (SinifID, SensorTipi, Durum) VALUES (@LibId, 'Kapsamli Sensor Node', 'Aktif');

IF @MeetId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM Sensorler WHERE SinifID = @MeetId)
    INSERT INTO Sensorler (SinifID, SensorTipi, Durum) VALUES (@MeetId, 'Kapsamli Sensor Node', 'Aktif');

IF @LabId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM Sensorler WHERE SinifID = @LabId)
    INSERT INTO Sensorler (SinifID, SensorTipi, Durum) VALUES (@LabId, 'Kapsamli Sensor Node', 'Aktif');

-- 6. Add some initial dummy data for new metrics to existing records to avoid Nulls in old records
UPDATE Olcumler SET Nem = ROUND(40 + (RAND(CHECKSUM(NEWID())) * 20), 2) WHERE Nem IS NULL;
UPDATE Olcumler SET IsikOrani = ROUND(200 + (RAND(CHECKSUM(NEWID())) * 600), 0) WHERE IsikOrani IS NULL;
GO
