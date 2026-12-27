USE OficinaEstudo;
GO

BEGIN TRANSACTION;

UPDATE Pecas SET Preco = 0;
SELECT Codigo, Preco FROM Pecas;

ROLLBACK;
SELECT Codigo, Preco FROM Pecas;
