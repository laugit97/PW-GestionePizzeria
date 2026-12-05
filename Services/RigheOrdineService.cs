using System.Data;
using Dapper;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class RigheOrdineService
    {
        private PizzeService _pizzeService;
        private IngredientiRigaOrdineService _ingrRigaOrdService;

        public RigheOrdineService(PizzeService pizzeService, IngredientiRigaOrdineService ingrRigaOrdService)
        {
            _pizzeService = pizzeService;
            _ingrRigaOrdService = ingrRigaOrdService;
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
                new
                {
                    idOrdine = idOrdine,
                    idPizza = idPizza,
                    importo = importoRigaOrdine
                },
                transaction
                );

            if (idRigaOrdine <= 0)
            {
                throw new Exception("Errore nell'inserimento della riga dell'ordine");
            }

            decimal importoVariazione = importoRigaOrdine;
            if (ingrRigheOrd != null && ingrRigheOrd.Count > 0)
            {
                importoVariazione = await _ingrRigaOrdService.addIngredientiRigaOrdine(
                    transaction,
                    idRigaOrdine,
                    importoRigaOrdine,
                    ingrRigheOrd);
                importoRigaOrdine = importoVariazione;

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