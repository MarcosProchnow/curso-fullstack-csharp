USE OficinaEstudo;
GO

SELECT name AS Indice, type_desc AS Tipo
FROM sys.indexes
WHERE object_id = OBJECT_ID('Veiculos');
