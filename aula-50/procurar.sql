USE OficinaEstudo;
GO

SET STATISTICS IO ON;

SELECT Id, Placa, AbertaEm
FROM OrdensParaMedir
WHERE UPPER(Placa) = 'T000042';
