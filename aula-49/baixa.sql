USE OficinaEstudo;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

UPDATE Pecas SET Estoque = Estoque - 1
WHERE Codigo = 'OLEO-5W30';

UPDATE Pecas SET Estoque = Estoque - 1
WHERE Codigo = 'PAST-D01';

UPDATE Ordens SET Estado = 'Aprovada'
WHERE Id = 8;

COMMIT;
GO

SELECT Codigo, Estoque FROM Pecas;
