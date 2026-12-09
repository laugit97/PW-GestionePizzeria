using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Dtos
{
    public class RiepilogoOrdineDto
    {
        public List<Tavoli> TavoliOrdine { get; set; } = new List<Tavoli>();
        public List<RigaRiepilogoDto> RigheOrdine { get; set; } = new List<RigaRiepilogoDto>();
        public decimal TotaleOrdine { get; set; }
    }
}