USE Gestione_Pizzeria;
GO

--------------------------------------------------------------------------------

-- INSERIMENTO DATI

-- 1. Inserimento Ingredienti
INSERT INTO Ingredienti (nome, prezzo) VALUES
('Pomodoro', 0.50),
('Mozzarella', 1.00),
('Basilico', 0.20),
('Salame piccante', 1.50),
('Prosciutto cotto', 1.50),
('Funghi champignon', 1.20),
('Carciofi', 1.50),
('Olive nere', 1.00),
('Acciughe', 1.50),
('Origano', 0.20),
('Gorgonzola', 1.50),
('Fontina', 1.50),
('Parmigiano', 1.00),
('Rucola', 0.80),
('Prosciutto crudo', 2.00),
('Scaglie di grana', 1.50),
('Wurstel', 1.20),
('Patatine fritte', 1.50);
GO

-- 2. Inserimento Pizze
INSERT INTO Pizze (nome, prezzo) VALUES
('Marinara', 5.00),
('Margherita', 6.00),
('Diavola', 7.50),
('Prosciutto e Funghi', 8.00),
('Capricciosa', 8.50),
('Quattro Formaggi', 8.50),
('Crudo e Rucola', 9.00),
('Americana', 8.00),
('Napoli', 7.00);
GO

-- 3. Inserimento Composizione_pizze
INSERT INTO Composizione_pizze (id_pizza, id_ingrediente)
SELECT p.id, i.id
FROM Pizze p CROSS JOIN Ingredienti i
WHERE 
    -- Marinara: Pomodoro, Origano
    (p.nome = 'Marinara' AND i.nome IN ('Pomodoro', 'Origano'))
    OR
    -- Margherita: Pomodoro, Mozzarella, Basilico
    (p.nome = 'Margherita' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Basilico'))
    OR
    -- Diavola: Pomodoro, Mozzarella, Salame piccante
    (p.nome = 'Diavola' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Salame piccante'))
    OR
    -- Prosciutto e Funghi: Pomodoro, Mozzarella, Prosciutto cotto, Funghi champignon
    (p.nome = 'Prosciutto e Funghi' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Prosciutto cotto', 'Funghi champignon'))
    OR
    -- Capricciosa: Pomodoro, Mozzarella, Prosciutto cotto, Funghi champignon, Carciofi, Olive nere
    (p.nome = 'Capricciosa' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Prosciutto cotto', 'Funghi champignon', 'Carciofi', 'Olive nere'))
    OR
    -- Quattro Formaggi: Mozzarella, Gorgonzola, Fontina, Parmigiano
    (p.nome = 'Quattro Formaggi' AND i.nome IN ('Mozzarella', 'Gorgonzola', 'Fontina', 'Parmigiano'))
    OR
    -- Crudo e Rucola: Pomodoro, Mozzarella, Prosciutto crudo, Rucola, Scaglie di grana
    (p.nome = 'Crudo e Rucola' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Prosciutto crudo', 'Rucola', 'Scaglie di grana'))
    OR
    -- Americana: Pomodoro, Mozzarella, Wurstel, Patatine fritte
    (p.nome = 'Americana' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Wurstel', 'Patatine fritte'))
    OR
    -- Napoli: Pomodoro, Mozzarella, Acciughe, Origano
    (p.nome = 'Napoli' AND i.nome IN ('Pomodoro', 'Mozzarella', 'Acciughe', 'Origano'));
GO

-- 4. Inserimento Tavoli
INSERT INTO Tavoli (nome, n_posti, disponibile, posizione) VALUES
('T01', 2, 1, 'Interno'),
('T02', 2, 1, 'Interno'),
('T03', 4, 1, 'Interno'),
('T04', 4, 0, 'Interno'), -- Tavolo occupato
('T05', 6, 1, 'Interno'),
('T06', 8, 1, 'Interno'),
('E01', 2, 1, 'Esterno'),
('E02', 4, 1, 'Esterno'),
('E03', 4, 0, 'Esterno'), -- Tavolo occupato
('E04', 6, 1, 'Esterno');
GO

--------------------------------------------------------------------------------

-- CONTROLLO DATI ATTESI

-- Check numero atteso di record per ogni Tabella con dati inseriti
SELECT 'Ingredienti' AS Tabella, COUNT(*) AS Record_Presenti, 18 AS Record_Attesi FROM Ingredienti
    UNION ALL
SELECT 'Pizze', COUNT(*), 9 FROM Pizze
    UNION ALL
SELECT 'Composizione_pizze', COUNT(*), 35 FROM Composizione_pizze
    UNION ALL
SELECT 'Tavoli', COUNT(*), 10 FROM Tavoli;
GO

-- Pizze senza alcun ingrediente associato - Risultato atteso: vuoto
SELECT p.id, p.nome
FROM Pizze p
    LEFT JOIN Composizione_pizze cp ON p.id = cp.id_pizza
WHERE cp.id_pizza IS NULL;

-- Ingredienti non presenti in nessuna pizza - Risultato atteso: vuoto (ad ora tutti gli ingredienti sono associati ad almeno una pizza)
SELECT i.id, i.nome, i.prezzo
FROM Ingredienti i
    LEFT JOIN Composizione_pizze cp ON i.id = cp.id_ingrediente
WHERE cp.id_ingrediente IS NULL;
GO

--------------------------------------------------------------------------------

-- VISUALIZZAZIONE DATI TABELLE POPOLATE

SELECT * FROM Pizze;
SELECT * FROM Ingredienti;
SELECT * FROM Tavoli;
SELECT * FROM Composizione_pizze;
SELECT * FROM Ordini;
SELECT * FROM Ordine_tavoli;
SELECT * FROM Righe_ordine;
SELECT * FROM Ingredienti_righe_ordine;
SELECT * FROM Pagamento_ordini;
GO

SELECT p.id, p.nome, i.id, i.nome
FROM Composizione_pizze cp 
    INNER JOIN Ingredienti i ON i.id = cp.id_ingrediente
    INNER JOIN Pizze p ON p.id = cp.id_pizza
ORDER BY p.id, i.id;
GO