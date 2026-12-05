using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Dtos
{
    public class RigheOrdineDto
    {
        public int IdPizza { get; set; }
        public List<IngredientiRigheOrdineDto> Ingredienti { get; set; }
    }
}