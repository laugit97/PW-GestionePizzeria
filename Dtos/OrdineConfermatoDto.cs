using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Dtos
{
    public class OrdineConfermatoDto
    {
        public int IdOrdine { get; set; }
        public string Codice { get; set; }
        public string Stato { get; set; }
        public DateTime DataCreazione { get; set; }
        public List<TavoliDto> TavoliOrdine { get; set; } = new();
        public List<RigaRiepilogoDto> RigheOrdine { get; set; } = new();
        public decimal TotaleImporto { get; set; }
    }
}