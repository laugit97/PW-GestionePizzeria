using System.Data;
using Dapper;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;
using PWGestionePizzeria.Utils;

namespace PWGestionePizzeria.Services
{
    public class OrdiniService
    {
        private DbService _dbService;
        private OrdineTavoliService _ordTavService;
        private RigheOrdineService _righeOrdService;
        private TavoliService _tavoliService;

        public OrdiniService(
            DbService dbService,
            OrdineTavoliService ordTavService,
            RigheOrdineService righeOrdService,
            TavoliService tavoliService)
        {
            _dbService = dbService;
            _ordTavService = ordTavService;
            _righeOrdService = righeOrdService;
            _tavoliService = tavoliService;
        }

        public async Task<List<Ordini>> GetOrdini()
        {
            var conn = await _dbService.GetConnection();

            string sqlGetOrdini = "SELECT * FROM Ordini";
            IEnumerable<Ordini> ordini = await conn.QueryAsync<Ordini>(sqlGetOrdini);

            return ordini.ToList();
        }

        public async Task<Ordini?> GetOrdineById(int id)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetOrdine = "SELECT * FROM Ordini WHERE id = @id";
            Ordini? ordine = await conn.QuerySingleOrDefaultAsync<Ordini>(sqlGetOrdine, new { id = id });

            return ordine;
        }

        public async Task<bool> IsPresentOrdineById(int id)
        {
            var conn = await _dbService.GetConnection();

            string sqlExistsOrdine = @"
                SELECT CASE WHEN EXISTS (SELECT 1 FROM Ordini WHERE id = @id)
                THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
                END;
            ";

            return await conn.ExecuteScalarAsync<bool>(sqlExistsOrdine, new { id = id });
        }

        public async Task<int> AddOrdine(OrdineDto dto)
        {
            if (dto.IdTavoliAssegnati == null || dto.IdTavoliAssegnati.Count < 1)
            {
                throw new Exception("Impossibile salvare l'ordine: nessun tavolo selezionato");
            }

            if (dto.RigheOrdine == null || dto.RigheOrdine.Count < 1)
            {
                throw new Exception("Impossibile salvare l'ordine: nessuna pizza definita per la comanda");
            }

            var conn = await _dbService.GetConnection();
            var transaction = conn.BeginTransaction();
            try
            {
                DateTime dataCorrente = DateTime.Now;

                string codice = "ORD-" + dataCorrente.ToString("yyyyMMdd-HHmmss-fff");
                string stato = Enums.StatoOrdine.InAttesa.ConvertStatoOrdine();
                DateTime dataCreazione = dataCorrente;

                string sqlInsertOrdine = @"
                    INSERT INTO Ordini (codice, stato, data_creazione)
                    VALUES (@codice, @stato, @dataCreazione);
                    SELECT CAST(SCOPE_IDENTITY() AS int);";     //per recuperare l'id dell'ordine

                int idOrdine = await conn.ExecuteScalarAsync<int>(
                    sqlInsertOrdine,
                    new { codice = codice, stato = stato, dataCreazione = dataCreazione },
                    transaction);

                if (idOrdine <= 0)
                {
                    throw new Exception("Errore nell'inserimento dell'ordine");
                }

                //add associazione tavoli
                foreach (int idTavolo in dto.IdTavoliAssegnati)
                {
                    //check tavoli liberi
                    TavoliDto? tavolo = await _tavoliService.GetTavoloById(transaction, idTavolo);
                    if (tavolo == null)
                    {
                        throw new Exception($"Impossibile salvare l'ordine: tavolo con id {idTavolo} inesistente");
                    }

                    bool disponibilita = tavolo.Disponibile;
                    if (!disponibilita)
                    {
                        throw new Exception($"Impossibile salvare l'ordine: tavolo con id {idTavolo} risulta già occupato");
                    }
                    else
                    {
                        await _ordTavService.addTavoloOrdine(transaction, idOrdine, idTavolo);
                    }

                    await _tavoliService.UpdateDisponibileById(transaction, idTavolo, false);
                }

                //add associazione righe ordine
                await _righeOrdService.addRigheOrdine(transaction, idOrdine, dto.RigheOrdine);

                transaction.Commit();

                return idOrdine;
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw; // rilanciamo l'eccezione originale per dare evidenza del fallimento nell'inserimento dell'ordine
            }
            finally
            {
                transaction.Dispose();
            }
        }
    }
}