USE Gestione_Pizzeria;
GO

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Eliminazione dati dalle tabelle figlie (dipendenti)
    DELETE FROM Ingredienti_righe_ordine;
    DELETE FROM Righe_ordine;
    DELETE FROM Pagamento_ordini;
    DELETE FROM Ordine_tavoli;
    DELETE FROM Composizione_pizze;

    -- 2. Eliminazione dati dalle tabelle principali
    DELETE FROM Ordini;
    DELETE FROM Tavoli;
    DELETE FROM Ingredienti;
    DELETE FROM Pizze;

    -- 3. Reset degli ID auto-incrementali (IDENTITY) per ripartire da 1
    DBCC CHECKIDENT ('Righe_ordine', RESEED, 0);
    DBCC CHECKIDENT ('Pagamento_ordini', RESEED, 0);
    DBCC CHECKIDENT ('Ordini', RESEED, 0);
    DBCC CHECKIDENT ('Tavoli', RESEED, 0);
    DBCC CHECKIDENT ('Ingredienti', RESEED, 0);
    DBCC CHECKIDENT ('Pizze', RESEED, 0);

    COMMIT TRANSACTION;
    PRINT 'Tutti i dati sono stati eliminati e gli ID resettati con successo.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Errore durante la pulizia: ' + ERROR_MESSAGE();
END CATCH;
GO