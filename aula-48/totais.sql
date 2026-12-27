USE OficinaEstudo;
GO

SELECT s.Nome, SUM(i.Quantidade * i.PrecoUnitario) AS Valor
FROM Ordens AS o
JOIN ItensOrdem AS i ON i.OrdemId = o.Id
JOIN Servicos AS s ON s.Id = i.ServicoId
WHERE o.Estado = 'Concluida'
GROUP BY s.Nome
HAVING SUM(i.Quantidade * i.PrecoUnitario) > 200
ORDER BY Valor DESC;
