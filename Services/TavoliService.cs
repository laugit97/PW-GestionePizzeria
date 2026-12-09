using System.Data;
using Dapper;
using PWGestionePizzeria.Dtos;

namespace PWGestionePizzeria.Services
{
    public class TavoliService
    {
        private DbService _dbService;

        public TavoliService(DbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<List<TavoliDto>> GetTavoli()
        {
            var conn = await _dbService.GetConnection();

            string sqlGetTavoli = "SELECT id, nome, n_posti AS NPosti, disponibile, posizione FROM Tavoli;";
            IEnumerable<TavoliDto> tavoli = await conn.QueryAsync<TavoliDto>(sqlGetTavoli);

            return tavoli.ToList();
        }

        public async Task<TavoliDto?> GetTavoloById(int id)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetTavolo = @"
                SELECT id, nome, n_posti AS NPosti, disponibile, posizione 
                FROM Tavoli 
                WHERE id = @id
            ";
            
            TavoliDto? tavolo =
                await conn.QuerySingleOrDefaultAsync<TavoliDto>(
                    sqlGetTavolo,
                    new { id = id }
                );

            return tavolo;
        }

        public async Task<TavoliDto?> GetTavoloById(IDbTransaction transaction, int id)
        {
            try
            {
                var conn = transaction.Connection;

                string sqlGetTavolo = "SELECT id, nome, n_posti, disponibile, posizione FROM Tavoli WHERE id = @id";
                TavoliDto? tavolo = await conn.QuerySingleOrDefaultAsync<TavoliDto>(
                    sqlGetTavolo,
                    new { id = id },
                    transaction);

                return tavolo;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<TavoliDto>> GetTavoliByIdOrdine(int idOrdine)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetTavoliOrdine = @"
                SELECT t.id, t.nome, t.n_posti AS NPosti, t.disponibile, t.posizione
                FROM Tavoli t INNER JOIN Ordine_tavoli ot ON ot.id_tavolo = t.id
                WHERE ot.id_ordine = @idOrdine
            ";

            return (await conn.QueryAsync<TavoliDto>(sqlGetTavoliOrdine, new { idOrdine })).ToList();
        }

        public async Task UpdateDisponibileById(IDbTransaction transaction, int id, bool disponibilita)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                conn = await _dbService.GetConnection();
            }

            TavoliDto? tavolo = await GetTavoloById(transaction, id);

            if (tavolo == null)
            {
                throw new Exception($"Tavolo con id {id} non esiste");
            }

            string sqlUpdateDisp = "UPDATE Tavoli SET disponibile = @disponibilita WHERE id = @id";
            int affectedRow = await conn.ExecuteAsync(
                sqlUpdateDisp,
                new { id = id, disponibilita = disponibilita },
                transaction);

            if (affectedRow != 1)
            {
                throw new Exception("Errore nell'aggiornamento della disponibilità del tavolo");
            }
        }
    }
}