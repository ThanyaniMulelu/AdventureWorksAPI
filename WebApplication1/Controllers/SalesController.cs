using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public SalesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: api/Sales
        [HttpGet]
        public IActionResult GetSalesOrders()
        {
            var connectionString = _configuration.GetConnectionString("AdventureWorksConnection");
            var orders = new List<object>();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(@"
                    SELECT TOP 20 
                        soh.SalesOrderID,
                        soh.OrderDate,
                        soh.TotalDue,
                        c.AccountNumber
                    FROM Sales.SalesOrderHeader soh
                    INNER JOIN Sales.Customer c ON soh.CustomerID = c.CustomerID", connection);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new
                        {
                            SalesOrderID = reader["SalesOrderID"],
                            OrderDate = reader["OrderDate"],
                            TotalDue = reader["TotalDue"],
                            AccountNumber = reader["AccountNumber"]
                        });
                    }
                }
            }

            return Ok(orders);
        }
    }
}