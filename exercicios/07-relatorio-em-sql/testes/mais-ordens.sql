-- Três ordens a mais, para provar o relatório. Execute logo depois de dados-de-estudo.sql.
-- Para voltar ao começo, execute dados-de-estudo.sql de novo.
USE OficinaEstudo;
GO

SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

INSERT INTO Ordens (VeiculoId, Problema, Estado, AbertaEm, ConcluidaEm)
VALUES (5, N'Aberta em janeiro, concluída em fevereiro', 'Concluida', '2027-01-30T15:00:00', '2027-02-01T09:00:00'),
       (1, N'Concluída em março de outro ano', 'Concluida', '2026-03-09T08:00:00', '2026-03-10T10:00:00'),
       (4, N'Concluída fora do período', 'Concluida', '2027-03-30T08:00:00', '2027-04-02T10:00:00');

INSERT INTO ItensOrdem (OrdemId, ServicoId, PecaId, Quantidade, PrecoUnitario)
VALUES (9, 1, NULL, 1, 120.00), (10, NULL, 3, 4, 165.00), (11, NULL, 3, 4, 165.00);

COMMIT;
PRINT '3 ordens a mais';
