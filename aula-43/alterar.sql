USE OficinaEstudo;
GO

UPDATE Clientes SET Telefone = '11900000022'
WHERE Id = 2;

SELECT Id, Nome, Telefone FROM Clientes
WHERE Id = 2;
