using System.Data;
using System.Data.Common;
using Dapper;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class PagamentoOrdiniService
    {
        private DbService _dbService;

        public PagamentoOrdiniService(DbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<PagamentoOrdini> GetPagamentoOrdineByIdOrdine(int idOrdine)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetPagByIdOrd = @"
                SELECT  id AS Id, 
                        codice AS Codice, 
                        id_ordine AS IdOrdine, 
                        totale_importo AS TotaleImporto, 
                        effettuato AS Effettuato, 
                        data_pagamento AS DataPagamento
                FROM Pagamento_ordini
                WHERE id_ordine = @idOrdine
            ";

            PagamentoOrdini pagamentoOrdine =
                await conn.QuerySingleAsync<PagamentoOrdini>(sqlGetPagByIdOrd, new { idOrdine });

            return pagamentoOrdine;
        }

        public async Task<decimal> GetTotaleImportoByIdOrdine(int idOrdine)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetTotaleImporto = @"
                SELECT totale_importo
                FROM Pagamento_ordini
                WHERE id_ordine = @idOrdine;
            ";

            return await conn.ExecuteScalarAsync<decimal>(sqlGetTotaleImporto, new { idOrdine });
        }

        public async Task addPagamentoOrdine(int idOrdine)
        {
            var conn = await _dbService.GetConnection();
            
            await existsOrdine(idOrdine, conn);

            //Recupero dell'importo totale
            string sqlGetImpRigOrdine = @"
                SELECT ro.importo_riga_ordine
                FROM Righe_ordine ro INNER JOIN Ordini o ON ro.id_ordine = o.id
                WHERE o.id = @idOrdine;
            ";

            IEnumerable<decimal> importiRigheOrdine =
                await conn.QueryAsync<decimal>(sqlGetImpRigOrdine, new { idOrdine = idOrdine });

            decimal totaleImporto = importiRigheOrdine.Sum();

            DateTime dataCorrente = DateTime.Now;
            string codice = "PAG-" + dataCorrente.ToString("yyyyMMdd-HHmmss-fff");

            string sqlAddPagamento = @"
                INSERT INTO Pagamento_ordini(codice, id_ordine, totale_importo)
                VALUES(@codice, @idOrdine, @totaleImporto);
                SELECT CAST(SCOPE_IDENTITY() AS int);
            ";

            int idPagamento = await conn.ExecuteScalarAsync<int>(
                sqlAddPagamento,
                new { codice, idOrdine, totaleImporto }
            );

            if (idPagamento <= 0)
            {
                throw new Exception($"Errore nell'inserimento del pagamento rispetto all'ordine ID {idOrdine}");
            }
        }

        private async Task existsOrdine(int idOrdine, IDbConnection conn)
        {
            string sqlExistsOrdine = @"
                SELECT CASE WHEN EXISTS (SELECT 1 FROM Ordini WHERE id = @idOrdine)
                THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
                END;
            ";

            bool existsOrdine = await conn.ExecuteScalarAsync<bool>(sqlExistsOrdine, new { idOrdine });
            if (!existsOrdine)
            {
                throw new Exception($"Impossibile il pagamento: nessun ordine ID {idOrdine} trovato");
            }
        }

        public async Task updateEffettuatoPagamento(int idOrdine, DateTime dataPagamento)
        {
            var conn = await _dbService.GetConnection();

            await existsOrdine(idOrdine, conn);

            string sqlUpdateEffettuato = @"
                UPDATE Pagamento_ordini
                SET data_pagamento = @dataPagamento, effettuato = 1
                WHERE id_ordine = @idOrdine;
            ";

            int affectedRow = await conn.ExecuteAsync(sqlUpdateEffettuato, new { idOrdine, dataPagamento });

            if(affectedRow != 1)    //A un ordine è associato un solo pagamento, quindi deve essere aggiornato un solo record
            {
                throw new Exception("Errore nell'aggiornamento del pagamento (effettuato e data pagamento)");
            }
        }
    }
}