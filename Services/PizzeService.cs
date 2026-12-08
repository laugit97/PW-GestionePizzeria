using System.Data;
using Dapper;
using PWGestionePizzeria.Models;

namespace PWGestionePizzeria.Services
{
    public class PizzeService
    {
        private DbService _dbService;

        public PizzeService(DbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<List<Pizze>> GetPizze()
        {
            var conn = await _dbService.GetConnection();

            string sqlGetPizze = "SELECT id, nome, prezzo FROM Pizze";
            IEnumerable<Pizze> pizze = await conn.QueryAsync<Pizze>(sqlGetPizze);

            return pizze.ToList();
        }

        public async Task<Pizze> GetPizzaById(int id)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetPizza = "SELECT * FROM Pizze WHERE id = @id";
            Pizze pizza = await conn.QuerySingleAsync<Pizze>(sqlGetPizza, new { id = id });

            return pizza;
        }

        public async Task<Pizze> GetPizzaById(IDbTransaction transaction, int id)
        {
            try
            {
                var conn = transaction.Connection;

                string sqlGetPizza = "SELECT * FROM Pizze WHERE id = @id";
                Pizze pizza = await conn.QuerySingleAsync<Pizze>(sqlGetPizza, new { id = id }, transaction);

                return pizza;
            }
            catch(Exception)
            {
                throw;
            }
        }

        public async Task<decimal> GetPrezzoById(int id)
        {
            var conn = await _dbService.GetConnection();

            string sqlGetPrezzoPizza = "SELECT prezzo FROM Pizze WHERE id = @id";
            decimal prezzo = await conn.ExecuteScalarAsync<decimal>(sqlGetPrezzoPizza, new { id = id });

            return prezzo;
        }

        public async Task<decimal> GetPrezzoById(IDbTransaction transaction, int id)
        {
            var conn = transaction.Connection;

            string sqlGetPrezzoPizza = "SELECT prezzo FROM Pizze WHERE id = @id";
            decimal prezzo = await conn.ExecuteScalarAsync<decimal>(sqlGetPrezzoPizza, new { id = id }, transaction);

            return prezzo;
        }
    }
}
