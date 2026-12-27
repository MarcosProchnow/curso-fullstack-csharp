USE OficinaEstudo;
GO

SELECT s.Nome AS Servico, i.Quantidade, i.PrecoUnitario,
       i.Quantidade * i.PrecoUnitario AS Total
FROM ItensOrdem AS i
JOIN Servicos AS s ON s.Id = i.ServicoId
WHERE i.OrdemId = 1;
