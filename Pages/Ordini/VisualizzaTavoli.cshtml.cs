using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;
using PWGestionePizzeria.Services;

namespace PWGestionePizzeria.Pages
{
    public class VisualizzaTavoliModel : PageModel
    {
        private readonly TavoliService _tavoliService;
        private readonly OrdineTavoliService _ordineTavoliService;
        public List<TavoliDto> Tavoli { get; set; } = new();
        public List<TavoliPerOrdineDto> TavoliOrdine { get; set; } = new();

        public VisualizzaTavoliModel(TavoliService tavoliService, OrdineTavoliService ordineTavoliService)
        {
            _tavoliService = tavoliService;
            _ordineTavoliService = ordineTavoliService;
        }
        public async Task OnGet()
        {
            Tavoli = await _tavoliService.GetTavoli();
            TavoliOrdine = await _ordineTavoliService.GetIdCodiceOrdineByIdTavoli(Tavoli.Select(t => t.Id).ToList());
        }
    }
}
