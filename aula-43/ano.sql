USE OficinaEstudo;
GO

UPDATE Veiculos SET Ano = Ano + 1
OUTPUT deleted.Ano AS Antes, inserted.Ano AS Depois
WHERE Placa = 'ABC1D23';
