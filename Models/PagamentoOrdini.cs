using PWGestionePizzeria.Enums;

namespace PWGestionePizzeria.Models
{
    public class PagamentoOrdini
    {
        public int Id { get; set; }
        public string Codice { get; set; }
        public int IdOrdine { get; set; }
        public decimal TotaleImporto { get; set; }
        public bool Effettuato { get; set; }
        public DateTime? DataPagamento { get; set; }
    }
}