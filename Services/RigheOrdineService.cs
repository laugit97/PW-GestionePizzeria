using System.Data;
using Dapper;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class RigheOrdineService
    {
        private DbService _dbService;
        private PizzeService _pizzeService;
        private IngredientiRigaOrdineService _ingrRigaOrdService;

        public RigheOrdineService(DbService dbService, PizzeService pizzeService, IngredientiRigaOrdineService ingrRigaOrdService)
        {
            _dbService = dbService;
            _pizzeService = pizzeService;
            _ingrRigaOrdService = ingrRigaOrdService;
        }

        public async Task<List<RigheOrdine>> GetRigheOrdineByIdOrdine(int idOrdine)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetRigheOrdine = @"
                SELECT id, id_ordine AS IdOrdine, id_pizza AS IdPizza, importo_riga_ordine AS ImportoRigaOrdine
                FROM Righe_ordine WHERE id_ordine = @idOrdine;
            ";

            return (await conn.QueryAsync<RigheOrdine>(sqlGetRigheOrdine, new { idOrdine })).ToList();
        }

        public async Task addRigheOrdine(IDbTransaction transaction, int idOrdine, List<RigheOrdineDto> righeOrdine)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                throw new Exception("Impossibile salvare la riga dell'ordine: connessione null");
            }

            foreach(RigheOrdineDto rigaOrdine in righeOrdine)
            {
                await addRigaOrdine(transaction, idOrdine, rigaOrdine.IdPizza, rigaOrdine.Ingredienti);
            }
        }

        public async Task addRigaOrdine(IDbTransaction transaction, int idOrdine, int idPizza, List<IngredientiRigheOrdineDto> ingrRigheOrd)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                throw new Exception("Impossibile salvare la riga dell'ordine: connessione null");
            }

            decimal importoRigaOrdine = await _pizzeService.GetPrezzoById(transaction, idPizza);

            string sqlInsertRigaOrdine = @"
                INSERT INTO Righe_ordine(id_ordine, id_pizza, importo_riga_ordine) 
                VALUES (@idOrdine, @idPizza, @importo);
                SELECT CAST(SCOPE_IDENTITY() AS int)";

            int idRigaOrdine = await conn.ExecuteScalarAsync<int>(
                sqlInsertRigaOrdine,
                new { idOrdine = idOrdine, idPizza = idPizza, importo = importoRigaOrdine },
                transaction
                );

            if (idRigaOrdine <= 0)
            {
                throw new Exception("Errore nell'inserimento della riga dell'ordine");
            }

            if (ingrRigheOrd != null && ingrRigheOrd.Count > 0)
            {
                decimal importoVariazione = await _ingrRigaOrdService.addIngredientiRigaOrdine(
                    transaction,
                    idRigaOrdine,
                    importoRigaOrdine,
                    ingrRigheOrd);

                await updateImportoRigaOrdineById(transaction, idRigaOrdine, importoVariazione);
            }
        }

        public async Task updateImportoRigaOrdineById(IDbTransaction transaction, int id, decimal nuovoImporto)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                throw new Exception("Impossibile modifica l'importo della riga dell'ordine: connessione null");
            }

            string sqlUpdateImportoRigaOrdine = @"
                        UPDATE Righe_ordine 
                        SET importo_riga_ordine = @importoVariazione 
                        WHERE id = @idRigaOrdine;
                ";

            int affectedRow = await conn.ExecuteAsync(
                sqlUpdateImportoRigaOrdine,
                new
                {
                    idRigaOrdine = id,
                    importoVariazione = nuovoImporto
                },
                transaction);

            if (affectedRow != 1)
            {
                throw new Exception("Impossibile salvare la riga dell'ordine: aggiornamento dell'importo fallito");
            }
        }
    }
}