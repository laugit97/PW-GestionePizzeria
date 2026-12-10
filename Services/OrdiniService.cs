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
        private PizzeService _pizzeService;
        private TavoliService _tavoliService;
        private IngredientiService _ingredientiService;
        private IngredientiRigaOrdineService _ingrRigaOrdService;
        private PagamentoOrdiniService _pagamentoOrdiniService;

        public OrdiniService(
            DbService dbService,
            OrdineTavoliService ordTavService,
            RigheOrdineService righeOrdService,
            PizzeService pizzeService,
            TavoliService tavoliService,
            IngredientiService ingredientiService,
            IngredientiRigaOrdineService ingrRigaOrdService,
            PagamentoOrdiniService pagamentoOrdiniService
        )
        {
            _dbService = dbService;
            _ordTavService = ordTavService;
            _righeOrdService = righeOrdService;
            _pizzeService = pizzeService;
            _tavoliService = tavoliService;
            _ingredientiService = ingredientiService;
            _ingrRigaOrdService = ingrRigaOrdService;
            _pagamentoOrdiniService = pagamentoOrdiniService;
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

            string sqlGetOrdine = @"
                SELECT id AS Id, 
                    codice AS Codice, 
                    stato AS Stato, 
                    data_creazione AS DataCreazione, 
                    data_consegna AS DataConsegna 
                FROM Ordini WHERE id = @id;
               ";
            Ordini? ordine = await conn.QuerySingleOrDefaultAsync<Ordini>(sqlGetOrdine, new { id = id });

            return ordine;
        }

        public async Task UpdateStatoOrdineById(int id, string stato)
        {
            var conn = await _dbService.GetConnection();

            string sqlUpdateStato = @"
                UPDATE Ordini
                SET stato = @stato
                WHERE id = @id
            ";

            int affectedRow = await conn.ExecuteAsync(sqlUpdateStato, new { id, stato });

            if(affectedRow != 1)
            {
                throw new Exception($"Errore nell'update dello stato dell'ordine ID {id}");
            }
        }

        public async Task UpdateStatoDataConsegnaOrdineById(int id, string stato, DateTime dataConsegna)
        {
            var conn = await _dbService.GetConnection();

            string sqlUpdateStato = @"
                UPDATE Ordini
                SET stato = @stato, data_consegna = @dataConsegna
                WHERE id = @id
            ";

            int affectedRow = await conn.ExecuteAsync(sqlUpdateStato, new { id, stato, dataConsegna });

            if(affectedRow != 1)
            {
                throw new Exception($"Errore nell'update dello stato dell'ordine ID {id}");
            }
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
                    Tavoli? tavolo = await _tavoliService.GetTavoloById(transaction, idTavolo);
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

        public async Task<List<OrdineConfermatoDto>> GetRiepilogoOrdini()
        {
            var conn = await _dbService.GetConnection();

            string sqlGetOrdini = @"
                SELECT id AS Id,
                    codice AS Codice,
                    stato AS Stato,
                    data_creazione AS DataCreazione,
                    data_consegna AS DataConsegna
                FROM Ordini
                ORDER BY data_creazione DESC, id DESC;
            ";  //per visualizzare gli ordini dal più recente

            List<Ordini> ordini = (await conn.QueryAsync<Ordini>(sqlGetOrdini)).ToList();
            List<OrdineConfermatoDto> risultato = new List<OrdineConfermatoDto>();

            foreach (Ordini ordine in ordini)
            {
                List<Tavoli> tavoli = await _tavoliService.GetTavoliByIdOrdine(ordine.Id);
                List<RigheOrdine> righeOrd = await _righeOrdService.GetRigheOrdineByIdOrdine(ordine.Id);

                decimal totaleImporto;
                try
                {
                    totaleImporto = await _pagamentoOrdiniService.GetTotaleImportoByIdOrdine(ordine.Id);
                }
                catch
                {
                    totaleImporto = righeOrd.Sum(r => r.ImportoRigaOrdine);
                }

                risultato.Add(new OrdineConfermatoDto
                {
                    IdOrdine = ordine.Id,
                    Codice = ordine.Codice,
                    Stato = ordine.Stato,
                    DataCreazione = ordine.DataCreazione,
                    TavoliOrdine = tavoli,
                    TotaleImporto = totaleImporto
                });
            }

            return risultato;
        }

        public async Task<OrdineConfermatoDto> GetOrdineConfermatoByIdOrdine(int idOrdine)
        {
            Ordini? ordine = await GetOrdineById(idOrdine) ??
                throw new Exception($"Impossibile recuperare l'ordine confermato: ordine ID {idOrdine} non trovato");

            List<Tavoli> tavoliOrdine = await _tavoliService.GetTavoliByIdOrdine(idOrdine);
            if (tavoliOrdine.Count == 0)
            {
                throw new Exception($"Impossibile recuperare l'ordine confermato: non risultano tavoli associati");
            }

            List<RigheOrdine> righeOrdine = await _righeOrdService.GetRigheOrdineByIdOrdine(idOrdine);
            List<RigaRiepilogoDto> righeRiepilogo = new List<RigaRiepilogoDto>();

            foreach (RigheOrdine ro in righeOrdine)
            {
                Pizze pizza = await _pizzeService.GetPizzaById(ro.IdPizza) ??
                    throw new Exception($"Impossibile recuperare la pizza ID {ro.IdPizza} per la riga ordine {ro.Id}");

                RigaRiepilogoDto rigaOrdConf = new RigaRiepilogoDto
                {
                    IdPizza = pizza.Id,
                    NomePizza = pizza.Nome,
                    PrezzoBase = pizza.Prezzo,
                    Subtotale = ro.ImportoRigaOrdine,
                    Variazioni = new List<IngredienteRiepilogoDto>()
                };

                List<IngredientiRigheOrdine> ingredientiVariazioni =
                    await _ingrRigaOrdService.GetIngredientiRigheOrdineByIdRigaOrdine(ro.Id);

                foreach (IngredientiRigheOrdine ingRigOrd in ingredientiVariazioni)
                {
                    if (ingRigOrd.Variazione == 0) continue;    //ignoriamo il valore 0

                    Ingredienti ingrediente = await _ingredientiService.GetIngredienteById(ingRigOrd.IdIngrediente) ??
                        throw new Exception($"Impossibile recuperare l'ingrediente ID {ingRigOrd.IdIngrediente}");

                    decimal importoVariazione = 0m;
                    switch (ingRigOrd.Variazione)
                    {
                        case 1:
                            importoVariazione = ingrediente.Prezzo;
                            break;
                        case > 1:
                            importoVariazione = ingrediente.Prezzo * ingRigOrd.Variazione;
                            break;
                        case -1:
                            importoVariazione = importoVariazione - ingrediente.Prezzo;
                            break;
                        default:
                            throw new Exception("Impossibile definire importoVariazione: il valore della variazione non è valido");
                    }

                    rigaOrdConf.Variazioni.Add(new IngredienteRiepilogoDto
                    {
                        Id = ingrediente.Id,
                        Nome = ingrediente.Nome,
                        Variazione = ingRigOrd.Variazione,
                        ImportoVariazione = importoVariazione
                    });
                }

                righeRiepilogo.Add(rigaOrdConf);
            }

            decimal totaleImporto;
            try
            {
                totaleImporto = await _pagamentoOrdiniService.GetTotaleImportoByIdOrdine(idOrdine);
            }
            catch
            {
                totaleImporto = righeRiepilogo.Sum(r => r.Subtotale);
            }

            return new OrdineConfermatoDto
            {
                IdOrdine = ordine.Id,
                Codice = ordine.Codice,
                Stato = ordine.Stato,
                DataCreazione = ordine.DataCreazione,
                TavoliOrdine = tavoliOrdine,
                RigheOrdine = righeRiepilogo,
                TotaleImporto = totaleImporto
            };
        }
    }
}