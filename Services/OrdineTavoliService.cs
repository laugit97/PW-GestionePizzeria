using System.Data;
using Dapper;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class OrdineTavoliService
    {
        private DbService _dbService;

        public OrdineTavoliService(DbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<List<TavoliDto>> GetTavoliByIdOrdine(int idOrdine)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetTavoliOrdine = @"
                SELECT * FROM Ordine_tavoli WHERE id_ordine = @idOrdine;
            ";

            IEnumerable<TavoliDto> tavoliOrdine = 
                await conn.QueryAsync<TavoliDto>(sqlGetTavoliOrdine, new { idOrdine });

            return tavoliOrdine.ToList();
        }

        public async Task<List<TavoliPerOrdineDto>> GetIdCodiceOrdineByIdTavoli(List<int> idTavoli)
        {
            var conn = await _dbService.GetConnection();

            List<TavoliPerOrdineDto> tavoliPerOrdine = new List<TavoliPerOrdineDto>();
            foreach(int idTavolo in idTavoli)
            {
                TavoliPerOrdineDto tavoloOrdine = await GetIdCodiceOrdineByIdTavolo(idTavolo);
                if(tavoloOrdine != null)
                {
                    tavoliPerOrdine.Add(tavoloOrdine);
                }
            }

            return tavoliPerOrdine;
        }

        public async Task<TavoliPerOrdineDto> GetIdCodiceOrdineByIdTavolo(int idTavolo)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetIdCodiceOrdine = @"
                SELECT ot.id_ordine AS IdOrdine, o.codice AS CodiceOrdine, ot.id_tavolo AS IdTavolo
                FROM Ordine_tavoli ot INNER JOIN Ordini o ON o.id = ot.id_ordine
                WHERE ot.id_tavolo = @idTavolo
            ";

            TavoliPerOrdineDto tavoliPerOrdine =
                await conn.QuerySingleOrDefaultAsync<TavoliPerOrdineDto>(sqlGetIdCodiceOrdine, new { idTavolo });

            return tavoliPerOrdine;
        }

        public async Task addTavoliOrdine(IDbTransaction transaction, int idOrdine, List<int> idTavoli)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                throw new Exception("Impossibile salvare il tavolo associato all'ordine: connessione null");
            }

            foreach(int idTavolo in idTavoli)
            {
                await addTavoloOrdine(transaction, idOrdine, idTavolo);
            }
        }
        public async Task addTavoloOrdine(IDbTransaction transaction, int idOrdine, int idTavolo)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                throw new Exception("Impossibile salvare il tavolo associato all'ordine: connessione null");
            }

            string sqlInsertTavOrd = @"
                INSERT INTO Ordine_Tavoli(id_ordine, id_tavolo) 
                VALUES (@idOrdine, @idTavolo);
            ";

            int affectedRow = await conn.ExecuteAsync(
                sqlInsertTavOrd,
                new { idOrdine = idOrdine, idTavolo = idTavolo },
                transaction
                );

            if (affectedRow != 1)
            {
                throw new Exception("Errore nell'inserimento del tavolo per l'ordine");
            }
        }
    }
}