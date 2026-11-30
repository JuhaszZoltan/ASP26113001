-- Adatbázis létrehozása
CREATE DATABASE formula1DB;
GO

USE formula1DB;
GO

-- Tábla létrehozása
CREATE TABLE Drivers (
    DriverID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    LastTeam NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    WorldChampionshipTitles INT NOT NULL
);

-- Adatok feltöltése
INSERT INTO Drivers (Name, LastTeam, Age, WorldChampionshipTitles) VALUES
('Michael Schumacher', 'Mercedes', 54, 7),
('Lewis Hamilton', 'Mercedes', 39, 7),
('Sebastian Vettel', 'Aston Martin', 36, 4),
('Max Verstappen', 'Red Bull Racing', 26, 3),
('Fernando Alonso', 'Aston Martin', 42, 2),
('Kimi Raikkonen', 'Alfa Romeo', 44, 1),
('Nico Rosberg', 'Mercedes', 38, 1),
('Jenson Button', 'McLaren', 44, 1),
('Jacques Villeneuve', 'BMW Sauber', 52, 1),
('Nigel Mansell', 'McLaren', 70, 1),
('Alain Prost', 'Williams', 69, 4),
('Ayrton Senna', 'Williams', 34, 3);