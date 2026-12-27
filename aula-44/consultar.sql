USE OficinaEstudo;
GO

SELECT TOP (3) Id, Estado, AbertaEm
FROM Ordens
ORDER BY AbertaEm DESC;
