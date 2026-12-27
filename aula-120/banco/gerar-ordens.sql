-- Gera 300 mil ordens fictícias para medir consultas. Use só em um banco separado e vazio.
SET NOCOUNT, XACT_ABORT ON;
IF DB_NAME() = 'Oficina' OR EXISTS (SELECT 1 FROM Ordens)
    THROW 50000, 'Use um banco de medição, sem ordens. Nada foi alterado.', 1;

BEGIN TRANSACTION;

INSERT Clientes (Nome, Telefone)
SELECT CONCAT('Cliente ', FORMAT(value, '00000')), CONCAT('119', FORMAT(value, '00000000'))
FROM GENERATE_SERIES(1, 5000);

INSERT Veiculos (ClienteId, Placa, Marca, Modelo, Ano)
SELECT Id, CONCAT('TST', FORMAT(Id, '0000')), 'Marca Teste', CONCAT('Modelo ', Id % 20), 2005 + Id % 20
FROM Clientes;

INSERT Servicos (Nome, Preco) VALUES ('Troca de óleo', 120), ('Revisão dos freios', 280), ('Alinhamento e balanceamento', 150);
INSERT Pecas (Codigo, Nome, Preco, Estoque, EstoqueMinimo)
VALUES ('T1', 'Filtro de óleo', 38.50, 100, 10), ('T2', 'Pastilha de freio', 165, 100, 10), ('T3', 'Óleo do motor', 42.90, 100, 10);

DECLARE @primeiroVeiculo int = (SELECT MIN(Id) FROM Veiculos);
DECLARE @primeiroServico int = (SELECT MIN(Id) FROM Servicos);
DECLARE @primeiraPeca int = (SELECT MIN(Id) FROM Pecas);
DECLARE @inicio datetimeoffset = '2024-01-01T12:00:00+00:00';

-- três anos de ordens. A cada 100: 94 concluídas, 4 canceladas, 1 aprovada e 1 aberta
INSERT Ordens (VeiculoId, Problema, Estado, AbertaEm, PrevisaoEntrega, Subtotal, Desconto, Total, ConcluidaEm, CanceladaEm)
SELECT @primeiroVeiculo + n.value * 7 % 5000, 'Ordem gerada para medição', e.Estado, a.AbertaEm,
       CAST(DATEADD(day, 3, a.AbertaEm) AS date), 0, 0, 0,
       IIF(e.Estado = 'Concluida', DATEADD(day, 2, a.AbertaEm), NULL),
       IIF(e.Estado = 'Cancelada', DATEADD(day, 1, a.AbertaEm), NULL)
FROM GENERATE_SERIES(1, 300000) n
CROSS APPLY (SELECT DATEADD(minute, n.value * 5, @inicio) AbertaEm) a
CROSS APPLY (SELECT CASE WHEN n.value % 100 < 94 THEN 'Concluida' WHEN n.value % 100 < 98 THEN 'Cancelada'
                         WHEN n.value % 100 = 98 THEN 'Aprovada' ELSE 'Aberta' END Estado) e
ORDER BY n.value;

INSERT ItensOrdem (OrdemId, ServicoId, Descricao, PrecoUnitario, Quantidade)
SELECT o.Id, s.Id, s.Nome, s.Preco, 1 FROM Ordens o JOIN Servicos s ON s.Id = @primeiroServico + o.Id % 3;

INSERT ItensOrdem (OrdemId, PecaId, Descricao, PrecoUnitario, Quantidade)
SELECT o.Id, p.Id, p.Nome, p.Preco, 1 + o.Id % 4 FROM Ordens o JOIN Pecas p ON p.Id = @primeiraPeca + o.Id % 3;

-- os mesmos totais e o mesmo desconto da regra R5.5
UPDATE o SET Subtotal = t.Subtotal, Desconto = d.Desconto, Total = t.Subtotal - d.Desconto
FROM Ordens o
JOIN (SELECT OrdemId, SUM(PrecoUnitario * Quantidade) Subtotal FROM ItensOrdem GROUP BY OrdemId) t ON t.OrdemId = o.Id
CROSS APPLY (SELECT ROUND(t.Subtotal * CASE WHEN t.Subtotal >= 1000 THEN 0.10 WHEN t.Subtotal >= 500 THEN 0.05 ELSE 0 END, 2) Desconto) d;

COMMIT;
SELECT Estado, COUNT(*) Ordens FROM Ordens GROUP BY Estado;
