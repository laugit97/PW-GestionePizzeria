namespace PWGestionePizzeria.Dtos
{
    public class RiepilogoOrdineDto
    {
        public List<TavoliDto> TavoliOrdine { get; set; } = new List<TavoliDto>();
        public List<RigaRiepilogoDto> RigheOrdine { get; set; } = new List<RigaRiepilogoDto>();
        public decimal TotaleOrdine { get; set; }
    }
}