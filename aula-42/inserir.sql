USE OficinaEstudo;
GO

DECLARE @clienteId INT;

INSERT INTO Clientes (Nome, Telefone, Email)
VALUES (N'Ana Exemplo', '11900000001', N'ana@exemplo.test');
SET @clienteId = SCOPE_IDENTITY();

INSERT INTO Veiculos (ClienteId, Placa, Marca, Modelo, Ano)
VALUES (@clienteId, 'ABC1D23', N'Fiat', N'Uno', 2014);

SELECT Id, Nome, Telefone, Email FROM Clientes;
SELECT ClienteId, Placa, Modelo FROM Veiculos;
