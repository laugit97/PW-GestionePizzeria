using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;
using PWGestionePizzeria.Services;

namespace PWGestionePizzeria.Pages
{
    public class OrdinazioneModel : PageModel
    {
        //Sessione e Fase ordinazione
        private const string SessionKey = "SessionKey";

        [BindProperty]
        public int Step { get; set; }  // 1 = Tavoli, 2 = Lista Pizze, 3 = Specifica pizza, 3 = Riepilogo Ordine

        //Proprietà caricamento dati nel Model
        public List<Tavoli> TavoliInterni { get; set; } = new List<Tavoli>();
        public List<Tavoli> TavoliEsterni { get; set; } = new List<Tavoli>();
        public List<Pizze> Pizze { get; set; } = new List<Pizze>();
        public List<Ingredienti> Ingredienti { get; set; } = new List<Ingredienti>();
        public Pizze? PizzaScelta { get; set; } = null;
        public List<Ingredienti> IngredientiPizzaScelta { get; set; } = new List<Ingredienti>();
        public List<Ingredienti> IngredientiRimanenti { get; set; } = new List<Ingredienti>();

        //Proprietà dati ricavati dal Model
        [BindProperty]
        public List<int> IdTavoliSelezionati { get; set; } = new List<int>();
        [BindProperty]
        public List<RigheOrdineDto> RigheOrdine { get; set; } =
            new List<RigheOrdineDto>();     //tutte le pizze associate all'ordine
        [BindProperty]
        public List<IngredientiRigheOrdineDto> IngrRigheOrd { get; set; } =
            new List<IngredientiRigheOrdineDto>();      //variazione associata alla riga ordine (pizza)
        [BindProperty]
        public int IdPizzaSelezionata { get; set; }

        //Ordine
        private OrdineDto OrdineCorrente { get; set; } = new OrdineDto();

        //Riepilogo Ordine
        public RiepilogoOrdineDto RiepilogoOrdine { get; set; } = new RiepilogoOrdineDto();

        //Servizi
        private readonly TavoliService _tavoliService;
        private readonly PizzeService _pizzeService;
        private readonly IngredientiService _ingredientiService;
        private readonly ComposizionePizzeService _compPizzeService;
        private readonly OrdiniService _ordiniService;
        private readonly PagamentoOrdiniService _pagamentoOrdiniService;

        public OrdinazioneModel(
            TavoliService tavoliService,
            PizzeService pizzeService,
            IngredientiService ingredientiService,
            ComposizionePizzeService compPizzeService,
            OrdiniService ordiniService,
            PagamentoOrdiniService pagamentoOrdiniService)
        {
            _tavoliService = tavoliService;
            _pizzeService = pizzeService;
            _ingredientiService = ingredientiService;
            _compPizzeService = compPizzeService;
            _ordiniService = ordiniService;
            _pagamentoOrdiniService = pagamentoOrdiniService;
        }

        public async Task OnGet()
        {
            HttpContext.Session.Remove(SessionKey);
            Step = 1;
            await CaricaDati();
        }

        public async Task<IActionResult> OnPostAsync(string? azione)
        {
            OrdineCorrente = LeggiSessioneOrdine();

            switch (Step)
            {
                case 1: //Selezione dei tavoli
                    if (azione != null && azione == "configura-tavoli")
                    {
                        if (IdTavoliSelezionati.Count == 0)
                        {
                            ModelState.AddModelError(string.Empty, "Seleziona almeno un tavolo");
                            await CaricaDati();
                            return Page();
                        }

                        OrdineCorrente.IdTavoliAssegnati = IdTavoliSelezionati;
                        SalvaSessioneOrdine(OrdineCorrente);

                        ModelState.Remove(nameof(Step));
                        Step = 2;
                    }

                    if (azione != null && azione == "indietro-azioni")
                    {
                        ModelState.Remove(nameof(Step));

                        return RedirectToPage("/Azioni");
                    }
                    break;

                case 2: //Selezione della pizza dalla lista
                    if (azione != null && azione == "configura-pizze")
                    {
                        if (IdPizzaSelezionata <= 0)
                        {
                            ModelState.AddModelError(string.Empty, "Seleziona una pizza");
                            await CaricaDati();
                            return Page();
                        }

                        IngrRigheOrd.Clear();

                        ModelState.Remove(nameof(Step));
                        Step = 3;
                    }

                    if (azione != null && azione == "indietro-tavoli")
                    {
                        ModelState.Remove(nameof(Step));
                        ModelState.Remove(nameof(IdTavoliSelezionati));
                        IdTavoliSelezionati = new List<int>();

                        Step = 1;
                    }

                    break;

                case 3: //Aggiunta della pizza (o torna indietro alla lista delle pizze)
                    if (azione != null && azione == "indietro-pizze")
                    {
                        ModelState.Remove(nameof(Step));
                        ModelState.Remove(nameof(IdPizzaSelezionata));
                        IdPizzaSelezionata = 0;

                        Step = 2;
                        break;
                    }

                    if (azione != null && azione == "aggiungi-riga-ordine")
                    {
                        if (OrdineCorrente.RigheOrdine == null)
                        {
                            OrdineCorrente.RigheOrdine = new List<RigheOrdineDto>();
                        }

                        RigheOrdineDto rigaOrd = new RigheOrdineDto();
                        rigaOrd.IdPizza = IdPizzaSelezionata;
                        rigaOrd.Ingredienti = IngrRigheOrd.Where(i => i.Variazione != 0).ToList();

                        OrdineCorrente.RigheOrdine.Add(rigaOrd);

                        SalvaSessioneOrdine(OrdineCorrente);

                        ModelState.Remove(nameof(Step));
                        Step = 4;
                    }

                    break;

                case 4: // Riepilogo e conferma
                    if (azione != null && azione == "aggiungi-pizza")
                    {
                        ModelState.Remove(nameof(Step));
                        ModelState.Remove(nameof(IdPizzaSelezionata));
                        IdPizzaSelezionata = 0;

                        Step = 2;
                        break;
                    }

                    if (azione != null && azione == "conferma-ordine")
                    {
                        int idOrdineCorrente = await _ordiniService.AddOrdine(OrdineCorrente);
                        await _pagamentoOrdiniService.addPagamentoOrdine(idOrdineCorrente);

                        HttpContext.Session.Remove(SessionKey);

                        return RedirectToPage("/Ordini/OrdineConfermato", new { idOrdine = idOrdineCorrente });
                    }

                    if (azione != null && azione.StartsWith("rimuovi-riga-"))
                    {
                        string index = azione.Substring("rimuovi-riga-".Length);
                        if (int.TryParse(index, out int indiceRiga) &&
                            OrdineCorrente.RigheOrdine != null &&
                            indiceRiga >= 0 &&
                            indiceRiga < OrdineCorrente.RigheOrdine.Count)
                        {
                            OrdineCorrente.RigheOrdine.RemoveAt(indiceRiga);
                            SalvaSessioneOrdine(OrdineCorrente);

                            ModelState.Remove(nameof(Step));

                            if (OrdineCorrente.RigheOrdine.Count == 0)
                            {
                                ModelState.Remove(nameof(IdPizzaSelezionata));
                                IdPizzaSelezionata = 0;

                                Step = 2;
                            }
                            else
                            {
                                Step = 4;
                            }
                        }

                        break;
                    }

                    break;

                default:
                    throw new Exception("Errore");
            }

            await CaricaDati();
            return Page();
        }

        private async Task CaricaDati()
        {
            if (Step == 1)
            {
                var tavoli = await _tavoliService.GetTavoli();
                TavoliInterni = tavoli.Where(tavolo => tavolo.Posizione.Equals("Interno")).ToList();
                TavoliEsterni = tavoli.Where(tavolo => tavolo.Posizione.Equals("Esterno")).ToList();
            }

            if (Step == 2)
            {
                Pizze = (await _pizzeService.GetPizze()).ToList();
            }

            if (Step == 3 && IdPizzaSelezionata > 0)
            {
                PizzaScelta = await _pizzeService.GetPizzaById(IdPizzaSelezionata);
                Ingredienti = await _ingredientiService.GetIngredienti();
                IngredientiPizzaScelta = await _compPizzeService.GetIngredientiByIdPizza(IdPizzaSelezionata);

                var idsIngredientiPizza = IngredientiPizzaScelta.Select(i => i.Id).ToList();
                IngredientiRimanenti = Ingredienti
                    .Where(ingr => !idsIngredientiPizza.Contains(ingr.Id))
                    .ToList();
            }

            if (Step == 4)
            {
                RiepilogoOrdine = await GetDatiRiepilogoOrdine();

            }
        }

        private async Task<RiepilogoOrdineDto> GetDatiRiepilogoOrdine()
        {
            RiepilogoOrdineDto riepOrd = new RiepilogoOrdineDto();

            //Tavoli ordine
            if (OrdineCorrente.IdTavoliAssegnati != null)
            {
                foreach (int idTavolo in OrdineCorrente.IdTavoliAssegnati)
                {
                    Tavoli? tavolo = await _tavoliService.GetTavoloById(idTavolo);
                    if (tavolo != null)
                    {
                        riepOrd.TavoliOrdine.Add(tavolo);
                    }
                }
            }

            //Pizze con variazioni associate
            decimal prezzoTotale = 0m;
            if (OrdineCorrente.RigheOrdine != null)
            {
                foreach (RigheOrdineDto ro in OrdineCorrente.RigheOrdine)
                {
                    Pizze pizza = await _pizzeService.GetPizzaById(ro.IdPizza);
                    decimal subtotaleRiga = pizza.Prezzo;

                    RigaRiepilogoDto rigaRiep = new RigaRiepilogoDto
                    {
                        IdPizza = pizza.Id,
                        NomePizza = pizza.Nome,
                        PrezzoBase = pizza.Prezzo
                    };

                    if (ro.Ingredienti != null)
                    {
                        foreach (IngredientiRigheOrdineDto ingr in ro.Ingredienti)
                        {
                            if (ingr.Variazione == 0) continue;

                            Ingredienti ingrediente = await _ingredientiService.GetIngredienteById(ingr.IdIngrediente);

                            decimal deltaPrezzo = ingr.Variazione switch
                            {
                                1 => ingrediente.Prezzo,
                                > 1 => ingrediente.Prezzo * ingr.Variazione,
                                -1 => -ingrediente.Prezzo,
                                _ => throw new Exception("Variazione ingrediente non valida.")
                            };

                            subtotaleRiga += deltaPrezzo;

                            rigaRiep.Variazioni.Add(new IngredienteRiepilogoDto
                            {
                                Id = ingrediente.Id,
                                Nome = ingrediente.Nome,
                                Variazione = ingr.Variazione,
                                ImportoVariazione = deltaPrezzo
                            });
                        }
                    }

                    if (subtotaleRiga < 0)
                    {
                        throw new Exception("Errore: il subtotale della pizza non può essere minore di 0.");
                    }

                    rigaRiep.Subtotale = subtotaleRiga;
                    riepOrd.RigheOrdine.Add(rigaRiep);
                    prezzoTotale += subtotaleRiga;
                }
            }

            if (prezzoTotale < 0)
            {
                throw new Exception("Errore: il prezzo totale non può essere minore di 0.");
            }

            riepOrd.TotaleOrdine = prezzoTotale;
            return riepOrd;
        }


        //Metodi privati per mantenere i dati in Sessione
        private void SalvaSessioneOrdine(OrdineDto ordineCorrente)
        {
            HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(ordineCorrente));
        }

        private OrdineDto LeggiSessioneOrdine()
        {
            var sessione = HttpContext.Session.GetString(SessionKey);
            return string.IsNullOrEmpty(sessione)
                ? new OrdineDto()
                : JsonSerializer.Deserialize<OrdineDto>(sessione) ?? new OrdineDto();
        }
    }
}
