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

        public VisualizzaOrdiniModel(OrdiniService ordiniService, RigheOrdineService righeOrdineService)
        {
            _ordiniService = ordiniService;
            _righeOrdineService = righeOrdineService;
        }

        public async Task OnGet()
        {
            Ordini = await _ordiniService.GetRiepilogoOrdini();

            foreach(OrdineConfermatoDto ordine in Ordini)
            {
                List<RigheOrdine> righe = await _righeOrdineService.GetRigheOrdineByIdOrdine(ordine.IdOrdine);
                NumPizzeOrdini[ordine.IdOrdine] = righe.Count;
            }
        }
    }
}
