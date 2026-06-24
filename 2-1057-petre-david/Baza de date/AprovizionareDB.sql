DROP TABLE IF EXISTS DetaliiComenzi;

DROP TABLE IF EXISTS Comenzi;
DROP TABLE IF EXISTS Contracte;

DROP TABLE IF EXISTS Materiale;
DROP TABLE IF EXISTS Furnizori;


CREATE TABLE Furnizori (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Nume NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(15) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Adresa NVARCHAR(200) NOT NULL
);

CREATE TABLE Materiale (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Denumire NVARCHAR(100) NOT NULL,
    Pret DECIMAL(18,2) NOT NULL,
    Stoc DECIMAL(18,2) NOT NULL,
    UnitateDeMasura NVARCHAR(20) NOT NULL
);

CREATE TABLE Contracte (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    IdFurnizor UNIQUEIDENTIFIER NOT NULL,
    DataSemnare DATETIME NOT NULL,
    DataExpirare DATETIME NOT NULL,
    Valoare DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (IdFurnizor) REFERENCES Furnizori(Id)
);

CREATE TABLE Comenzi (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    IdFurnizor UNIQUEIDENTIFIER NOT NULL,
    DataComanda DATETIME NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    ValoareTotala DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (IdFurnizor) REFERENCES Furnizori(Id)
);

CREATE TABLE DetaliiComenzi (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    IdComanda UNIQUEIDENTIFIER NOT NULL,
    IdMaterial UNIQUEIDENTIFIER NOT NULL,
    Cantitate DECIMAL(18,2) NOT NULL,
    PretUnitate DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (IdComanda) REFERENCES Comenzi(Id) ON DELETE CASCADE,
    FOREIGN KEY (IdMaterial) REFERENCES Materiale(Id)
);

DELETE FROM DetaliiComenzi;
DELETE FROM Comenzi;
DELETE FROM Contracte;
DELETE FROM Materiale;
DELETE FROM Furnizori;

DECLARE @F1 UNIQUEIDENTIFIER = NEWID(), @F2 UNIQUEIDENTIFIER = NEWID(), @F3 UNIQUEIDENTIFIER = NEWID();
DECLARE @M1 UNIQUEIDENTIFIER = NEWID(), @M2 UNIQUEIDENTIFIER = NEWID(), @M3 UNIQUEIDENTIFIER = NEWID(), 
        @M4 UNIQUEIDENTIFIER = NEWID(), @M5 UNIQUEIDENTIFIER = NEWID(), @M6 UNIQUEIDENTIFIER = NEWID(), 
        @M7 UNIQUEIDENTIFIER = NEWID(), @M8 UNIQUEIDENTIFIER = NEWID(), @M9 UNIQUEIDENTIFIER = NEWID(), @M10 UNIQUEIDENTIFIER = NEWID();
DECLARE @C1 UNIQUEIDENTIFIER = NEWID(), @C2 UNIQUEIDENTIFIER = NEWID(), @C3 UNIQUEIDENTIFIER = NEWID(), 
        @C4 UNIQUEIDENTIFIER = NEWID(), @C5 UNIQUEIDENTIFIER = NEWID(), @C6 UNIQUEIDENTIFIER = NEWID(), 
        @C7 UNIQUEIDENTIFIER = NEWID(), @C8 UNIQUEIDENTIFIER = NEWID(), @C9 UNIQUEIDENTIFIER = NEWID(), @C10 UNIQUEIDENTIFIER = NEWID();


INSERT INTO Furnizori (Id, Nume, Telefon, Email, Adresa) VALUES 
(@F1, 'Depozitul de Constructii SRL', '0722111222', 'contact@depozit.ro', 'Str. Morii nr 1, Bucuresti'),
(@F2, 'Teava si Fier SA', '0733444555', 'vanzari@teava.ro', 'Str. Industriei nr 5, Brasov'),
(@F3, 'Global Tools Logistics', '0744555666', 'office@globaltools.ro', 'Bld. Republicii nr 40, Cluj-Napoca');


INSERT INTO Materiale (Id, Denumire, Pret, Stoc, UnitateDeMasura) VALUES 
(@M1, 'Ciment Holcim 40kg', 28.50, 500, 'Sac'),
(@M2, 'Teava metalica 20mm', 15.00, 300, 'Metru'),
(@M3, 'Caramida Porotherm', 4.20, 2000, 'Bucata'),
(@M4, 'Glet Meseriasul 20kg', 19.90, 150, 'Sac'),
(@M5, 'Placa gips-carton', 32.00, 100, 'Bucata'),
(@M6, 'Profil metalic CD60', 11.50, 400, 'Metru'),
(@M7, 'Polistiren expandat 10cm', 65.00, 80, 'Pachet'),
(@M8, 'Adeziv polistiren', 22.00, 250, 'Sac'),
(@M9, 'Vopsea lavabila alba 15L', 145.00, 40, 'Gleata'),
(@M10, 'Set suruburi autofiletante', 0.15, 10000, 'Bucata');


INSERT INTO Contracte (IdFurnizor, DataSemnare, DataExpirare, Valoare) VALUES 
(@F1, '2025-01-10', '2026-01-10', 150000.00),
(@F1, '2025-02-15', '2026-02-15', 75000.00),
(@F1, '2025-05-20', '2025-12-20', 30000.00),
(@F2, '2024-11-01', '2025-11-01', 500000.00),
(@F2, '2025-03-01', '2026-03-01', 120000.00),
(@F2, '2025-06-10', '2025-09-10', 45000.00),
(@F3, '2025-01-05', '2026-01-05', 90000.00),
(@F3, '2025-04-12', '2026-04-12', 110000.00),
(@F3, '2025-07-22', '2025-10-22', 25000.00),
(@F3, '2025-08-14', '2026-02-14', 65000.00);

UPDATE Contracte SET Valoare = 25000.00 WHERE Valoare = 0; -- acopera eventuale mici scapari


INSERT INTO Comenzi (Id, IdFurnizor, DataComanda, Status, ValoareTotala) VALUES 
(@C1, @F1, '2026-01-15', 'Livrata', 2850.00),
(@C2, @F1, '2026-02-20', 'In procesare', 4200.00),
(@C3, @F1, '2026-03-05', 'Anulata', 1990.00),
(@C4, @F2, '2026-01-22', 'Livrata', 1500.00),
(@C5, @F2, '2026-02-11', 'Livrata', 2300.00),
(@C6, @F2, '2026-04-02', 'In asteptare', 4600.00),
(@C7, @F3, '2026-01-18', 'Livrata', 6500.00),
(@C8, @F3, '2026-02-28', 'Livrata', 5800.00),
(@C9, @F3, '2026-03-12', 'In procesare', 1450.00),
(@C10, @F3, '2026-04-19', 'Livrata', 1500.00);


INSERT INTO DetaliiComenzi (IdComanda, IdMaterial, Cantitate, PretUnitate) VALUES 
(@C1, @M1, 100, 28.50), -- Comanda 1: 100 saci ciment
(@C2, @M3, 1000, 4.20), -- Comanda 2: 1000 caramizi
(@C3, @M4, 100, 19.90), -- Comanda 3: 100 saci glet
(@C4, @M2, 100, 15.00), -- Comanda 4: 100m teava
(@C5, @M6, 200, 11.50), -- Comanda 5: 200 proflie metalice
(@C6, @M2, 200, 15.00), -- Comanda 6: contine tevi...
(@C6, @M6, 139.13, 11.50), -- ...si profile (valoare cumulata aprox 4600)
(@C7, @M7, 100, 65.00), -- Comanda 7: 100 pachete polistiren
(@C8, @M5, 100, 32.00), -- Comanda 8: contine gips-carton...
(@C8, @M8, 118.18, 22.00), -- ...si adeziv
(@C9, @M9, 10, 145.00), -- Comanda 9: 10 galeti vopsea
(@C10, @M10, 10000, 0.15);-- Comanda 10: 10000 suruburi



