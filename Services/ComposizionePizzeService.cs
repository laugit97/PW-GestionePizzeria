using Dapper;
using PWGestionePizzeria.Dtos;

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
    }
}