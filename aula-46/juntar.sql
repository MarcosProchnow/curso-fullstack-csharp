USE OficinaEstudo;
GO

SELECT o.Id, c.Nome AS Cliente, v.Modelo, o.Problema
FROM Ordens AS o
JOIN Veiculos AS v ON v.Id = o.VeiculoId
JOIN Clientes AS c ON c.Id = v.ClienteId
WHERE o.Estado = 'Concluida'
ORDER BY o.Id;
