using Dapper;
using PWGestionePizzeria.Dtos;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class ComposizionePizzeService
    {
        private DbService _dbService;

        public ComposizionePizzeService(DbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<List<ComposizionePizzeDto>> GetComposizionePizze()
        {
            var conn = await _dbService.GetConnection();

            string sqlGetCompPizze = @"
                SELECT id_pizza AS IdPizza, id_ingrediente AS IdIngrediente 
                FROM Composizione_pizze;
            ";

            IEnumerable<ComposizionePizzeDto> compPizze = 
                await conn.QueryAsync<ComposizionePizzeDto>(sqlGetCompPizze);

            return compPizze.ToList();
        }

        public async Task<List<Ingredienti>> GetIngredientiByIdPizza(int idPizza)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetIngrPizze = @"
                SELECT i.id, i.nome, i.prezzo 
                FROM Composizione_pizze cp INNER JOIN Ingredienti i 
                    ON i.id = cp.id_ingrediente
                WHERE cp.id_pizza = @idPizza;
            ";

            IEnumerable<Ingredienti> ingredientiPizza = 
                await conn.QueryAsync<Ingredienti>(sqlGetIngrPizze, new { idPizza });

            return ingredientiPizza.ToList();
        }
    }
}