USE OficinaEstudo;
GO

-- 1. Faturamento de janeiro a março de 2027
-- Os três meses já estão aqui. Ligue a eles as ordens concluídas e os itens.
SELECT m.Mes
FROM (VALUES (1), (2), (3)) AS m (Mes)
ORDER BY m.Mes;

-- 2. Cliente que mais gastou no período
