using PWGestionePizzeria.Enums;

namespace PWGestionePizzeria.Dtos
{
    public class TavoliDto 
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int NPosti { get; set; }
        public bool Disponibile { get; set; }
        public string Posizione { get; set; }
    }
}
