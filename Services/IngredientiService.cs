using System.Data;
using Dapper;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class IngredientiService
    {
        private DbService _dbService;

        public IngredientiService(DbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<List<Ingredienti>> GetIngredienti()
        {
            var conn = await _dbService.GetConnection();

            string sqlGetIngredienti = "SELECT id, nome, prezzo FROM Ingredienti";
            IEnumerable<Ingredienti> ingredienti = await conn.QueryAsync<Ingredienti>(sqlGetIngredienti);

            return ingredienti.ToList();
        }

        public async Task<Ingredienti> GetIngredienteById(int id)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetIngrediente = "SELECT * FROM Ingredienti WHERE id = @id";
            Ingredienti ingrediente = await conn.QuerySingleAsync<Ingredienti>(sqlGetIngrediente, new { id = id });

            return ingrediente;
        }

        public async Task<decimal> GetPrezzoById(int id)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetPrezzoIngrediente = "SELECT prezzo FROM Ingredienti WHERE id = @id";
            decimal prezzo = await conn.ExecuteScalarAsync<decimal>(sqlGetPrezzoIngrediente, new { id = id });

            return prezzo;
        }

        public async Task<decimal> GetPrezzoById(IDbTransaction transaction, int id)
        {
            try
            {
                var conn = transaction.Connection;

                string sqlGetPrezzoIngrediente = "SELECT prezzo FROM Ingredienti WHERE id = @id";
                decimal prezzo = await conn.ExecuteScalarAsync<decimal>(sqlGetPrezzoIngrediente, new { id = id }, transaction);

                return prezzo;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}