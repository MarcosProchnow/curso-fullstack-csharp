USE OficinaEstudo;
GO

INSERT INTO Clientes (Nome, Telefone)
OUTPUT inserted.Id, inserted.Nome
VALUES (N'José Modelo', '11900000002'),
       (N'Clara Teste', '1130000003');
