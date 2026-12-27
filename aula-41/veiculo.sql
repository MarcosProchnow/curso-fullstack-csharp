USE OficinaEstudo;
GO

INSERT INTO Clientes (Nome, Telefone)
VALUES (N'Ana Exemplo', '11900000001');

INSERT INTO Veiculos (ClienteId, Placa, Marca, Modelo, Ano)
VALUES (1, 'ABC1D23', N'Fiat', N'Uno', 2014);
