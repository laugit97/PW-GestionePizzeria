using System.Data.Common;
using Dapper;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class PagamentoOrdiniService
    {
        private DbService _dbService;
        private OrdiniService _ordiniService;

        public PagamentoOrdiniService(DbService dbService, OrdiniService ordiniService)
        {
            _dbService = dbService;
            _ordiniService = ordiniService;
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
                await conn.QuerySingleAsync<PagamentoOrdini>(sqlGetPagByIdOrd);

            return pagamentoOrdine;
        }

        public async Task addPagamentoOrdine(int idOrdine)
        {
            var conn = await _dbService.GetConnection();

            if(!await _ordiniService.IsPresentOrdineById(idOrdine))
            {
                throw new Exception($"Impossibile il pagamento: nessun ordine ID {idOrdine} trovato");
            }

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
    }
}