USE Gestione_Pizzeria;
GO

-- Controllo Ordini presenti nel DB
SELECT  o.id AS ID_ORDINE,
        o.codice AS CODICE_ORDINE,
        o.stato AS STATO_ORDINE,
        o.data_creazione AS DATA_CREAZIONE_ORDINE,
        o.data_consegna AS DATA_CONSEGNA_ORDINE,
        t.id AS ID_TAVOLO,
        t.nome AS NOME_TAVOLO,
        t.posizione AS POSIZIONE_TAVOLO,
        t.disponibile AS DISPONIBILITA_ATTUALE_TAVOLO,
        ro.id AS ID_RIGA_ORDINE,
        p.nome AS NOME_PIZZA,
        p.prezzo AS PREZZO_PIZZA,
        ro.importo_riga_ordine AS IMPORTO_RIGA_ORDINE,
        ing.nome AS NOME_INGREDIENTE,
        ing.prezzo AS PREZZO_INGREDIENTE,
        iro.variazione AS VARIAZIONE_INGREDIENTE,
        po.codice AS CODICE_PAGAMENTO,
        po.totale_importo AS TOTALE_PAGAMENTO,
        po.effettuato AS PAGAMENTO_EFFETTUATO,
        po.data_pagamento AS DATA_PAGAMENTO
FROM Ordini o
LEFT JOIN Ordine_tavoli ot ON o.id = ot.id_ordine
LEFT JOIN Tavoli t ON t.id = ot.id_tavolo
LEFT JOIN Righe_ordine ro ON ro.id_ordine = o.id
LEFT JOIN Pizze p ON p.id = ro.id_pizza
LEFT JOIN Ingredienti_righe_ordine iro ON iro.id_riga_ordine = ro.id
LEFT JOIN Ingredienti ing ON ing.id = iro.id_ingrediente
LEFT JOIN Pagamento_ordini po ON po.id_ordine = o.id;