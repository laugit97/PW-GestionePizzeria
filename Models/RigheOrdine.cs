namespace PWGestionePizzeria.Models
{
    public class RigheOrdine
    {
        public int Id { get; set; }
        public int IdOrdine { get; set; }
        public int IdPizza { get; set; }
        public decimal ImportoRigaOrdine { get; set; }
    }
}