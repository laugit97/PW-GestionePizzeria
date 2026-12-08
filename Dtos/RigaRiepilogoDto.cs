namespace PWGestionePizzeria.Dtos
{
    public class RigaRiepilogoDto
    {
        public int IdPizza { get; set; }
        public string NomePizza { get; set; } = string.Empty;
        public decimal PrezzoBase { get; set; }
        public decimal Subtotale { get; set; }
        public List<IngredienteRiepilogoDto> Variazioni { get; set; } = new List<IngredienteRiepilogoDto>();
    }
}