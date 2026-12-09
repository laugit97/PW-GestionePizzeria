using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Services;

namespace PWGestionePizzeria.Pages
{
    public class OrdineConfermatoModel : PageModel
    {
        public OrdineConfermatoDto OrdineConfermato { get; set; } = new OrdineConfermatoDto();
        private readonly OrdiniService _ordiniService;

        public OrdineConfermatoModel(OrdiniService ordiniService)
        {
            _ordiniService = ordiniService;
        }

        public async Task<IActionResult> OnGetAsync(int idOrdine)
        {
            if (idOrdine <= 0)
            {
                return RedirectToPage("/Azioni");
            }

            try
            {
                OrdineConfermato = await _ordiniService.GetOrdineConfermatoByIdOrdine(idOrdine);
                return Page();
            }
            catch
            {
                return RedirectToPage("/Azioni");
            }
        }
    }
}