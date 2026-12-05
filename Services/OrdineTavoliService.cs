using System.Data;
using Dapper;

namespace PWGestionePizzeria.Services
{
    public class OrdineTavoliService
    {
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