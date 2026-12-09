namespace PWGestionePizzeria.Dtos
{
    public class OrdineDto
    {
        public List<int> IdTavoliAssegnati { get; set; }     //lista tavoli assegnati all'ordine
        public List<RigheOrdineDto> RigheOrdine { get; set; }
    }
}