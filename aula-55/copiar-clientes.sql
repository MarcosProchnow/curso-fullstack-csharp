USE Oficina;
GO

INSERT INTO Clientes (Nome, Telefone, Email)
SELECT Nome, Telefone, Email
FROM OficinaEstudo.dbo.Clientes
ORDER BY Id;

SELECT Id, Nome, Telefone FROM Clientes;
SELECT MigrationId FROM __EFMigrationsHistory;
