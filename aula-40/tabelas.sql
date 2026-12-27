USE OficinaEstudo;
GO

DROP TABLE IF EXISTS Veiculos, Clientes;

CREATE TABLE Clientes (
    Id INT IDENTITY(1, 1) NOT NULL,
    Nome NVARCHAR(100) NOT NULL,
    Telefone VARCHAR(11) NOT NULL,
    Email NVARCHAR(200) NULL
);

CREATE TABLE Veiculos (
    Id INT IDENTITY(1, 1) NOT NULL,
    ClienteId INT NOT NULL,
    Placa CHAR(7) NOT NULL,
    Marca NVARCHAR(40) NOT NULL,
    Modelo NVARCHAR(60) NOT NULL,
    Ano INT NOT NULL
);
