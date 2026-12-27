-- Mede o faturamento de um mês sem e com o índice por data de conclusão. Use no banco de medição.
SET NOCOUNT ON;
IF DB_NAME() = 'Oficina' THROW 50000, 'Use o banco de medição. Nada foi alterado.', 1;
GO
-- repete a consulta e divide: uma execução só é rápida demais para o relógio
CREATE OR ALTER PROCEDURE #Medir @quando varchar(20), @vezes int AS
BEGIN
    DECLARE @vez int = 0, @total decimal(18, 2), @comeco datetime2, @paginas bigint;
    WHILE @vez <= @vezes
    BEGIN
        -- a primeira vez fica fora da conta: ela monta o plano e carrega as páginas
        IF @vez = 1 SELECT @comeco = SYSDATETIME(), @paginas = logical_reads FROM sys.dm_exec_requests WHERE session_id = @@SPID;
        SELECT @total = SUM(Total) FROM Ordens
        WHERE ConcluidaEm >= '2026-03-01T03:00:00+00:00' AND ConcluidaEm < '2026-04-01T03:00:00+00:00' OPTION (MAXDOP 1);
        SET @vez += 1;
    END;
    SELECT @quando Medida, @total Faturamento, @vezes Vezes,
        CAST(DATEDIFF_BIG(microsecond, @comeco, SYSDATETIME()) / 1000.0 / @vezes AS decimal(9, 3)) MediaMs,
        (logical_reads - @paginas) / @vezes PaginasLidas
    FROM sys.dm_exec_requests WHERE session_id = @@SPID;
END;
GO
DROP INDEX IF EXISTS IX_Ordens_ConcluidaEm ON Ordens;
EXEC #Medir 'sem o índice', 100;
CREATE INDEX IX_Ordens_ConcluidaEm ON Ordens (ConcluidaEm) INCLUDE (Total);
EXEC #Medir 'com o índice', 2000;
