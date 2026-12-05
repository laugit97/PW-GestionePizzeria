using PWGestionePizzeria.Enums;

namespace PWGestionePizzeria.Models
{
    public class Ordini
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public StatoOrdine Stato { get; set; }
        public DateTime DataCreazione { get; set; }
        public DateTime? DataConsegna { get; set; }
    }
}