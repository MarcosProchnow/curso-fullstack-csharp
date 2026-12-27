-- Cria de novo as tabelas de estudo, com serviços, peças e ordens.
-- Pode ser executado quantas vezes você quiser: tudo volta ao começo.
-- Só mexe no banco OficinaEstudo. Os dados são inventados.
USE OficinaEstudo;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

DROP TABLE IF EXISTS ItensOrdem, Ordens, Pecas, Servicos, Veiculos, Clientes;

CREATE TABLE Clientes (
    Id       INT IDENTITY(1, 1) CONSTRAINT PK_Clientes PRIMARY KEY,
    Nome     NVARCHAR(100) NOT NULL,
    Telefone VARCHAR(11)   NOT NULL,
    Email    NVARCHAR(200) NULL
);

CREATE TABLE Veiculos (
    Id        INT IDENTITY(1, 1) CONSTRAINT PK_Veiculos PRIMARY KEY,
    ClienteId INT          NOT NULL CONSTRAINT FK_Veiculos_Clientes REFERENCES Clientes (Id),
    Placa     CHAR(7)      NOT NULL CONSTRAINT UQ_Veiculos_Placa UNIQUE,
    Marca     NVARCHAR(40) NOT NULL,
    Modelo    NVARCHAR(60) NOT NULL,
    Ano       INT          NOT NULL
);

CREATE TABLE Servicos (
    Id    INT IDENTITY(1, 1) CONSTRAINT PK_Servicos PRIMARY KEY,
    Nome  NVARCHAR(100)  NOT NULL,
    Preco DECIMAL(10, 2) NOT NULL
);

CREATE TABLE Pecas (
    Id            INT IDENTITY(1, 1) CONSTRAINT PK_Pecas PRIMARY KEY,
    Codigo        VARCHAR(20)    NOT NULL CONSTRAINT UQ_Pecas_Codigo UNIQUE,
    Nome          NVARCHAR(100)  NOT NULL,
    Preco         DECIMAL(10, 2) NOT NULL,
    Estoque       INT            NOT NULL CONSTRAINT CK_Pecas_Estoque CHECK (Estoque >= 0),
    EstoqueMinimo INT            NOT NULL
);

CREATE TABLE Ordens (
    Id          INT IDENTITY(1, 1) CONSTRAINT PK_Ordens PRIMARY KEY,
    VeiculoId   INT           NOT NULL CONSTRAINT FK_Ordens_Veiculos REFERENCES Veiculos (Id),
    Problema    NVARCHAR(500) NOT NULL,
    Estado      VARCHAR(10)   NOT NULL CONSTRAINT CK_Ordens_Estado CHECK (Estado IN ('Aberta', 'Aprovada', 'Concluida', 'Cancelada')),
    AbertaEm    DATETIME2(0)  NOT NULL,
    ConcluidaEm DATETIME2(0)  NULL
);

-- cada item é um serviço ou uma peça, e guarda o preço do dia
CREATE TABLE ItensOrdem (
    Id            INT IDENTITY(1, 1) CONSTRAINT PK_ItensOrdem PRIMARY KEY,
    OrdemId       INT            NOT NULL CONSTRAINT FK_ItensOrdem_Ordens REFERENCES Ordens (Id),
    ServicoId     INT            NULL CONSTRAINT FK_ItensOrdem_Servicos REFERENCES Servicos (Id),
    PecaId        INT            NULL CONSTRAINT FK_ItensOrdem_Pecas REFERENCES Pecas (Id),
    Quantidade    INT            NOT NULL,
    PrecoUnitario DECIMAL(10, 2) NOT NULL
);

INSERT INTO Clientes (Nome, Telefone, Email)
VALUES (N'Ana Exemplo', '11900000001', N'ana@exemplo.test'),
       (N'José Modelo', '11900000002', NULL),
       (N'Clara Teste', '1130000003', N'clara@exemplo.test'),
       (N'Bruno Fictício', '11900000004', NULL),
       (N'Carla Amostra', '11900000005', N'carla@exemplo.test');

INSERT INTO Veiculos (ClienteId, Placa, Marca, Modelo, Ano)
VALUES (1, 'ABC1D23', N'Fiat', N'Uno', 2014),
       (2, 'DEF4567', N'Volkswagen', N'Gol', 2010),
       (2, 'GHI8J90', N'Honda', N'CG 160', 2021),
       (3, 'JKL2M34', N'Chevrolet', N'Onix', 2019),
       (5, 'MNO5P67', N'Renault', N'Kwid', 2020);

INSERT INTO Servicos (Nome, Preco)
VALUES (N'Troca de óleo', 120.00), (N'Revisão dos freios', 280.00), (N'Alinhamento e balanceamento', 150.00);

INSERT INTO Pecas (Codigo, Nome, Preco, Estoque, EstoqueMinimo)
VALUES ('OLEO-5W30', N'Óleo 5W30, 1 litro', 45.90, 24, 8),
       ('FILTRO-01', N'Filtro de óleo', 38.50, 6, 4),
       ('PAST-D01', N'Pastilha de freio dianteira', 165.00, 1, 2);

INSERT INTO Ordens (VeiculoId, Problema, Estado, AbertaEm, ConcluidaEm)
VALUES (1, N'Troca de óleo dos 10 mil km', 'Concluida', '2027-01-12T08:30:00', '2027-01-12T16:00:00'),
       (2, N'Barulho ao frear', 'Concluida', '2027-01-20T09:00:00', '2027-01-22T11:30:00'),
       (4, N'Carro puxando para a direita', 'Concluida', '2027-01-28T14:00:00', '2027-01-31T23:00:00'),
       (3, N'Troca de óleo', 'Concluida', '2027-03-03T10:00:00', '2027-03-04T09:15:00'),
       (1, N'Freio baixo', 'Concluida', '2027-03-08T08:00:00', '2027-03-10T17:40:00'),
       (2, N'Alinhar a direção', 'Cancelada', '2027-03-09T13:00:00', NULL),
       (4, N'Troca de óleo', 'Aprovada', '2027-03-11T09:20:00', NULL),
       (2, N'Freio fazendo barulho de novo', 'Aberta', '2027-03-12T10:10:00', NULL);

INSERT INTO ItensOrdem (OrdemId, ServicoId, PecaId, Quantidade, PrecoUnitario)
VALUES (1, 1, NULL, 1, 120.00), (1, NULL, 1, 4, 45.90), (1, NULL, 2, 1, 38.50),
       (2, 2, NULL, 1, 280.00), (2, NULL, 3, 2, 165.00),
       (3, 3, NULL, 1, 150.00),
       (4, 1, NULL, 1, 120.00), (4, NULL, 1, 1, 45.90),
       (5, 2, NULL, 1, 280.00),
       (6, 3, NULL, 1, 150.00),
       (7, 1, NULL, 1, 120.00), (7, NULL, 2, 1, 38.50),
       (8, 2, NULL, 1, 280.00), (8, NULL, 1, 1, 45.90), (8, NULL, 3, 2, 165.00);

COMMIT;
SELECT Estado, COUNT(*) AS Ordens FROM Ordens GROUP BY Estado ORDER BY Estado;
