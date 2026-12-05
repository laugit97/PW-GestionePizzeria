using System.Data;
using Dapper;
using PWGestionePizzeria.Dtos;

namespace PWGestionePizzeria.Services
{
    public class IngredientiRigaOrdineService
    {
        private IngredientiService _ingredientiService;
        public IngredientiRigaOrdineService(IngredientiService ingredientiService)
        {
            _ingredientiService = ingredientiService;
        }

        public async Task<decimal> addIngredientiRigaOrdine(
            IDbTransaction transaction,
            int idRigaOrdine,
            decimal importoRigaOrdine,
            List<IngredientiRigheOrdineDto> ingrRigheOrd)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                throw new Exception("Impossibile salvare le variazioni di ingredienti della riga dell'ordine: connessione null");
            }

            decimal importo = importoRigaOrdine;
            foreach (IngredientiRigheOrdineDto ingrRigaOrd in ingrRigheOrd)
            {
                importo = await addIngredienteRigaOrdine(transaction, idRigaOrdine, importoRigaOrdine, ingrRigaOrd);
                importoRigaOrdine = importo;
            }

            return importo;
        }

        private async Task<decimal> addIngredienteRigaOrdine(IDbTransaction transaction, int idRigaOrdine, decimal importoRigaOrdine, IngredientiRigheOrdineDto ingrRigaOrd)
        {
            var conn = transaction.Connection;

            if (conn == null)
            {
                throw new Exception("Impossibile salvare la variazione di ingrediente della riga dell'ordine: connessione null");
            }

            string sqlInsertIngrRigaOrd = @"
                        INSERT INTO Ingredienti_righe_ordine(id_riga_ordine, id_ingrediente, variazione)
                        VALUES(@idRigaOrdine, @idIngrediente, @variazione);
                    ";

            int affectedRow = await conn.ExecuteAsync(
                sqlInsertIngrRigaOrd,
                new
                {
                    idRigaOrdine = idRigaOrdine,
                    idIngrediente = ingrRigaOrd.IdIngrediente,
                    variazione = ingrRigaOrd.Variazione
                },
                transaction);

            if (affectedRow != 1)
            {
                throw new Exception("Errore nell'inserimento della variazione di ingrediente della riga dell'ordine");
            }

            decimal prezzoIngrediente = await _ingredientiService.GetPrezzoById(transaction, ingrRigaOrd.IdIngrediente);
            switch (ingrRigaOrd.Variazione)
            {
                case 1:
                    importoRigaOrdine += prezzoIngrediente;
                    break;
                case > 1:
                    importoRigaOrdine += prezzoIngrediente * ingrRigaOrd.Variazione;
                    break;
                case -1:
                    importoRigaOrdine -= prezzoIngrediente;
                    break;
                default:
                    throw new Exception("Impossibile inserire variazione: tipo di azione (aggiunta/rimozione ingrediente) non definita");
            }

            if (importoRigaOrdine < 0)
            {
                throw new Exception("Impossibile inserire variazione: l'importo complessivo risulta negativo");
            }

            return importoRigaOrdine;
        }
    }
}