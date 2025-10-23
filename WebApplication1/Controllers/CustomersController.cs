using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CustomersController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: api/Customers
        [HttpGet]
        public IActionResult GetCustomers()
        {
            var connectionString = _configuration.GetConnectionString("AdventureWorksConnection");
            var customers = new List<object>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT TOP 20 CustomerID, AccountNumber FROM Sales.Customer", connection);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new
                        {
                            CustomerID = reader["CustomerID"],
                            AccountNumber = reader["AccountNumber"]
                        });
                    }
                }
            }

            return Ok(customers);
        }
    }
}