using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;
using PWGestionePizzeria.Services;

namespace PWGestionePizzeria.Pages
{
    public class VisualizzaOrdiniModel : PageModel
    {
        public List<OrdineConfermatoDto> Ordini { get; set; } = new();
        public Dictionary<int, int> NumPizzeOrdini { get; set; } = new();
        private readonly OrdiniService _ordiniService;
        private readonly RigheOrdineService _righeOrdineService;
        private readonly PagamentoOrdiniService _pagamentoOrdiniService;
        private readonly OrdineTavoliService _ordineTavoliService;
        private readonly TavoliService _tavoliService;

        public VisualizzaOrdiniModel(
            OrdiniService ordiniService, 
            RigheOrdineService righeOrdineService, 
            PagamentoOrdiniService pagamentoOrdiniService,
            OrdineTavoliService ordineTavoliService,
            TavoliService tavoliService)
        {
            _ordiniService = ordiniService;
            _righeOrdineService = righeOrdineService;
            _pagamentoOrdiniService = pagamentoOrdiniService;
            _ordineTavoliService = ordineTavoliService;
            _tavoliService = tavoliService;
        }

        public async Task OnGet()
        {
            await CaricaDati();
        }

        public async Task<IActionResult> OnPostCambiaStato(int idOrdine, string nuovoStato)
        {
            switch(nuovoStato)
            {
                case "In Preparazione":
                    //update stato ordine In preparazione
                    await _ordiniService.UpdateStatoOrdineById(idOrdine, nuovoStato);
                    break;
                case "Pronto":
                    //update stato ordine Pronto
                    await _ordiniService.UpdateStatoOrdineById(idOrdine, nuovoStato);
                    break;
                case "Consegnato":
                    //update stato ordine Consegnato
                    //update data consegna ordine
                    await _ordiniService.UpdateStatoDataConsegnaOrdineById(idOrdine, nuovoStato, DateTime.Now);
                    break;
                case "Pagato":
                    //update stato ordine Pagato
                    await _ordiniService.UpdateStatoOrdineById(idOrdine, nuovoStato);
                    
                    //update data pagamento + effettuato Pagamento
                    await _pagamentoOrdiniService.updateEffettuatoPagamento(idOrdine, DateTime.Now);
                    
                    //update disponibilità Tavoli
                    List<Tavoli> tavoliOrdine = await _tavoliService.GetTavoliByIdOrdine(idOrdine);
                    foreach(Tavoli t in tavoliOrdine)
                    {
                        await _tavoliService.UpdateDisponibileById(t.Id, true);
                    }
                    break;
            }


            return RedirectToPage();
        }
        private async Task CaricaDati()
        {
            Ordini = await _ordiniService.GetRiepilogoOrdini();

            foreach (OrdineConfermatoDto ordine in Ordini)
            {
                List<RigheOrdine> righe = await _righeOrdineService.GetRigheOrdineByIdOrdine(ordine.IdOrdine);
                NumPizzeOrdini[ordine.IdOrdine] = righe.Count;
            }
        }
    }
}
