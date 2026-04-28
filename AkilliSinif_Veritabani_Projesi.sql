CREATE DATABASE AkilliSinifDB;
GO
USE AkilliSinifDB;
GO

CREATE TABLE Siniflar (
    SinifID INT PRIMARY KEY IDENTITY(1,1),
    SinifAdi NVARCHAR(50) NOT NULL,
    Kapasite INT,
    Kat INT
);
GO

CREATE TABLE Sensorler (
    SensorID INT PRIMARY KEY IDENTITY(1,1),
    SinifID INT FOREIGN KEY REFERENCES Siniflar(SinifID),
    SensorTipi NVARCHAR(50) NOT NULL,
    Durum NVARCHAR(20) DEFAULT 'Aktif'
);
GO

CREATE TABLE Olcumler (
    OlcumID INT PRIMARY KEY IDENTITY(1,1),
    SensorID INT FOREIGN KEY REFERENCES Sensorler(SensorID),
    Sicaklik DECIMAL(5,2),
    CO2_Degeri INT,
    DolulukDurumu BIT,
    KayitZamani DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Alarmlar (
    AlarmID INT PRIMARY KEY IDENTITY(1,1),
    OlcumID INT,
    AlarmMesaji NVARCHAR(100),
    AlarmZamani DATETIME DEFAULT GETDATE()
);
GO

INSERT INTO Siniflar (SinifAdi, Kapasite, Kat) 
VALUES ('Amfi 1', 100, 1), ('Bilgisayar Lab', 40, 2), ('Derslik 101', 50, 1);
GO

INSERT INTO Sensorler (SinifID, SensorTipi) 
VALUES (1, 'Isı ve CO2 Kombine'), (2, 'Isı ve CO2 Kombine'), (3, 'Sadece Isı Sensörü');
GO

INSERT INTO Olcumler (SensorID, Sicaklik, CO2_Degeri, DolulukDurumu) 
VALUES (1, 24.50, 850, 1), (1, 25.10, 1200, 1), (2, 21.00, 400, 0), (3, 23.50, 600, 1);
GO

CREATE VIEW Vw_SinifOlcumRaporu AS
SELECT 
    snf.SinifAdi,
    snf.Kat,
    sen.SensorTipi,
    o.Sicaklik,
    o.CO2_Degeri,
    CASE WHEN o.DolulukDurumu = 1 THEN 'Dolu' ELSE 'Boş' END AS SinifDurumu,
    o.KayitZamani
FROM Olcumler o
INNER JOIN Sensorler sen ON o.SensorID = sen.SensorID
INNER JOIN Siniflar snf ON sen.SinifID = snf.SinifID;
GO

CREATE PROCEDURE Sp_YeniOlcumEkle
    @SensorID INT,
    @Sicaklik DECIMAL(5,2),
    @CO2_Degeri INT,
    @DolulukDurumu BIT
AS
BEGIN
    INSERT INTO Olcumler (SensorID, Sicaklik, CO2_Degeri, DolulukDurumu) 
    VALUES (@SensorID, @Sicaklik, @CO2_Degeri, @DolulukDurumu);
END;
GO

CREATE TRIGGER Trg_CO2_Alarmi
ON Olcumler
AFTER INSERT
AS
BEGIN
    INSERT INTO Alarmlar (OlcumID, AlarmMesaji)
    SELECT OlcumID, 'DİKKAT! Yüksek CO2 Seviyesi (' + CAST(CO2_Degeri AS NVARCHAR(10)) + ')'
    FROM inserted
    WHERE CO2_Degeri > 1000; 
END;
GO