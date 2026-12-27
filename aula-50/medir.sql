USE OficinaEstudo;
GO

DROP TABLE IF EXISTS OrdensParaMedir;

SELECT value AS Id,
       CAST(CONCAT('T', FORMAT(value, '000000')) AS CHAR(7)) AS Placa,
       DATEADD(minute, value, CAST('2026-01-01' AS DATETIME2(0))) AS AbertaEm,
       REPLICATE('x', 100) AS Problema
INTO OrdensParaMedir
FROM GENERATE_SERIES(1, 200000);
