USE OficinaEstudo;
GO

SELECT c.Nome, v.Placa, o.Id AS Ordem
FROM Clientes AS c
LEFT JOIN Veiculos AS v ON v.ClienteId = c.Id
LEFT JOIN Ordens AS o ON o.VeiculoId = v.Id
  AND o.Estado = 'Concluida'
ORDER BY c.Nome, o.Id;
