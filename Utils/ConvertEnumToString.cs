using PWGestionePizzeria.Enums;

namespace PWGestionePizzeria.Utils
{
    public static class ConverEnumToString {
        public static string ConvertStatoOrdine(this StatoOrdine statoOrdine)
        {
            switch(statoOrdine)
            {
                case StatoOrdine.InAttesa: return "In Attesa";
                case StatoOrdine.InLavorazione: return "In Lavorazione";
                case StatoOrdine.Pronto: return "Pronto";
                case StatoOrdine.Consegnato: return "Consegnato";
                case StatoOrdine.Pagato: return "Pagato";
                default: throw new Exception($"{statoOrdine} non valido");
            }
        }

        public static string ConvertPosizioneTavolo(this PosizioneTavolo posizioneTavolo)
        {
            switch(posizioneTavolo)
            {
                case PosizioneTavolo.Interno: return "Interno";
                case PosizioneTavolo.Esterno: return "Esterno";
                default: throw new Exception($"{posizioneTavolo} non valido");
            }
        }
    }
}