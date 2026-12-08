namespace PWGestionePizzeria.Dtos
{
    public class IngredienteRiepilogoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Variazione { get; set; }
        public decimal ImportoVariazione { get; set; }
    }
}