USE OficinaEstudo;
GO

SELECT c.Nome
FROM Clientes AS c
WHERE NOT EXISTS (
    SELECT 1
    FROM Veiculos AS v
    JOIN Ordens AS o ON o.VeiculoId = v.Id
    WHERE v.ClienteId = c.Id
)
ORDER BY c.Nome;
