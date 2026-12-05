IF NOT EXISTS (
	SELECT * 
	FROM sys.databases 
	WHERE name = 'Gestione_Pizzeria'
)
BEGIN
    CREATE DATABASE Gestione_Pizzeria;
END
GO

USE Gestione_Pizzeria;

CREATE TABLE Pizze (
	id INT IDENTITY(1,1) NOT NULL,
	nome VARCHAR(40) NOT NULL,
	prezzo DECIMAL(10,2) NOT NULL,

	CONSTRAINT pk_pizze PRIMARY KEY(id),
	CONSTRAINT uq_pizze_nome UNIQUE(nome),
	CONSTRAINT chk_pizze_prezzo CHECK (prezzo >= 0)
);
GO

CREATE TABLE Ingredienti (
	id INT IDENTITY(1,1) NOT NULL,
	nome VARCHAR(40) NOT NULL,
	prezzo DECIMAL(10,2) NOT NULL,

	CONSTRAINT pk_ingredienti PRIMARY KEY(id),
	CONSTRAINT uq_ingredienti_nome UNIQUE(nome),
	CONSTRAINT chk_ingredienti_prezzo CHECK (prezzo >= 0)
);
GO

CREATE TABLE Composizione_pizze (
	id_pizza INT NOT NULL,
	id_ingrediente INT NOT NULL,

	CONSTRAINT pk_composizione_pizze PRIMARY KEY(id_pizza, id_ingrediente),
	CONSTRAINT fk_composizione_pizze_id_pizza FOREIGN KEY(id_pizza) REFERENCES Pizze(id),
	CONSTRAINT fk_composizione_pizze_id_ingrediente FOREIGN KEY(id_ingrediente) REFERENCES Ingredienti(id)
);
GO

CREATE TABLE Tavoli (
	id INT IDENTITY(1,1) NOT NULL,
	nome VARCHAR(10) NOT NULL,
	n_posti INT NOT NULL CONSTRAINT df_tavoli_n_posti DEFAULT 1,
	disponibile BIT NOT NULL CONSTRAINT df_tavoli_disponibile DEFAULT 1,	-- tavolo appena creato risulta disponibile
	posizione VARCHAR(20) NOT NULL CONSTRAINT df_tavoli_posizione DEFAULT 'Interno',

	CONSTRAINT pk_tavoli PRIMARY KEY(id),
	CONSTRAINT uq_tavoli_nome UNIQUE(nome),
	CONSTRAINT chk_tavoli_n_posti CHECK (n_posti > 0),
	CONSTRAINT chk_tavoli_posizione CHECK (posizione IN ('Interno', 'Esterno'))
);
GO

CREATE TABLE Ordini (
	id INT IDENTITY(1,1) NOT NULL,
	codice VARCHAR(40) NOT NULL,	-- nome univoco con cui riferirsi all'ordine
	stato VARCHAR(20) NOT NULL CONSTRAINT df_ordini_stato DEFAULT 'In attesa',
	data_creazione DATETIME2 NOT NULL CONSTRAINT df_ordini_data_creazione DEFAULT SYSDATETIME(),	-- assegna di default data esatta che coincide col momento della creazione dell'ordine
	data_consegna DATETIME2 NULL,

	CONSTRAINT pk_ordini PRIMARY KEY(id),
	CONSTRAINT uq_ordini_codice UNIQUE(codice),
	CONSTRAINT chk_ordini_stato CHECK (stato IN ('In attesa', 'In preparazione', 'Pronto', 'Consegnato', 'Pagato')),
	CONSTRAINT chk_ordini_stato_data_consegna CHECK (
		(data_consegna IS NULL AND stato NOT IN ('Consegnato', 'Pagato')) OR 
		(data_consegna IS NOT NULL AND stato NOT IN ('In attesa', 'In preparazione', 'Pronto'))
	),
	CONSTRAINT chk_ordini_data_range CHECK (data_consegna IS NULL OR data_consegna > data_creazione)
);
GO

CREATE TABLE Ordine_tavoli (
	id_ordine INT NOT NULL,
	id_tavolo INT NOT NULL,

	CONSTRAINT pk_ordine_tavoli PRIMARY KEY(id_ordine, id_tavolo),
	CONSTRAINT fk_ordine_tavoli_id_ordine FOREIGN KEY(id_ordine) REFERENCES Ordini(id),
	CONSTRAINT fk_ordine_tavoli_id_tavolo FOREIGN KEY(id_tavolo) REFERENCES Tavoli(id)
);
GO

CREATE TABLE Pagamento_ordini (
	id INT IDENTITY(1,1) NOT NULL,
	codice VARCHAR(40) NOT NULL,	-- nome univoco con cui riferirsi al pagamento
	id_ordine INT NOT NULL,
	totale_importo DECIMAL(10,2) NOT NULL,
	effettuato BIT NOT NULL CONSTRAINT df_pagamento_ordini_effettuato DEFAULT 0,
	data_pagamento DATETIME2 NULL,	-- se pagamento non è stato effettuato, data_pagamento non è ancora presente

	CONSTRAINT pk_pagamento_ordini PRIMARY KEY(id),
	CONSTRAINT uq_pagamento_ordini_codice UNIQUE(codice),
	CONSTRAINT uq_fk_pagamento_ordini_id_ordine UNIQUE(id_ordine),	-- associamo un solo pagamento per ordine
	CONSTRAINT fk_pagamento_ordini_id_ordine FOREIGN KEY(id_ordine) REFERENCES Ordini(id),
	CONSTRAINT chk_pagamento_ordini_totale_importo CHECK (totale_importo >= 0),
	CONSTRAINT chk_pagamento_ordini_effettuato_data_pagamento CHECK (
		(effettuato = 0 AND data_pagamento IS NULL) OR (effettuato = 1 AND data_pagamento IS NOT NULL)
	)
);
GO

CREATE TABLE Righe_ordine (
	id INT IDENTITY(1,1) NOT NULL,
	id_ordine INT NOT NULL,
	id_pizza INT NOT NULL,
	importo_riga_ordine DECIMAL(10,2) NOT NULL,

	CONSTRAINT pk_righe_ordine PRIMARY KEY(id),
	CONSTRAINT fk_righe_ordine_id_ordine FOREIGN KEY(id_ordine) REFERENCES Ordini(id),
	CONSTRAINT fk_righe_ordine_id_pizza FOREIGN KEY(id_pizza) REFERENCES Pizze(id),
	CONSTRAINT chk_righe_ordine_importo_riga_ordine CHECK (importo_riga_ordine >= 0)
);
GO

CREATE TABLE Ingredienti_righe_ordine (
	id_riga_ordine INT NOT NULL,
	id_ingrediente INT NOT NULL,
	variazione SMALLINT	NOT NULL, -- -1 per rimozione ingrediente, 1 per aggiunta ingrediente (> 1 per aggiunta extra)

	CONSTRAINT pk_ingredienti_righe_ordine PRIMARY KEY(id_riga_ordine, id_ingrediente),
	CONSTRAINT fk_ingredienti_righe_ordine_id_riga_ordine FOREIGN KEY(id_riga_ordine) REFERENCES Righe_ordine(id),
	CONSTRAINT fk_ingredienti_righe_ordine_id_ingrediente FOREIGN KEY(id_ingrediente) REFERENCES Ingredienti(id),
	CONSTRAINT chk_ingredienti_righe_ordine_variazione CHECK(variazione = -1 OR variazione > 0)
);
GO