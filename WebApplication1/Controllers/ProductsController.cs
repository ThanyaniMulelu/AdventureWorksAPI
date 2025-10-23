using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IConfiguration configuration, ILogger<ProductsController> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                _logger.LogInformation("Getting products - Page {Page}, PageSize {PageSize}", page, pageSize);
                
                var connectionString = _configuration.GetConnectionString("AdventureWorksConnection");
                var products = new List<object>();

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    
                    var query = @"
                        SELECT 
                            ProductID, 
                            Name, 
                            ProductNumber, 
                            Color, 
                            ListPrice,
                            StandardCost,
                            Size,
                            Weight
                        FROM Production.Product 
                        ORDER BY ProductID
                        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Offset", (page - 1) * pageSize);
                    command.Parameters.AddWithValue("@PageSize", pageSize);
                    
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            products.Add(new
                            {
                                ProductID = reader["ProductID"],
                                Name = reader["Name"],
                                ProductNumber = reader["ProductNumber"],
                                Color = reader["Color"] == DBNull.Value ? null : reader["Color"],
                                ListPrice = reader["ListPrice"],
                                StandardCost = reader["StandardCost"],
                                Size = reader["Size"] == DBNull.Value ? null : reader["Size"],
                                Weight = reader["Weight"] == DBNull.Value ? null : reader["Weight"],
                                ProfitMargin = CalculateProfitMargin(reader["ListPrice"], reader["StandardCost"])
                            });
                        }
                    }
                }

                _logger.LogInformation("Retrieved {Count} products", products.Count);
                return Ok(new { 
                    Page = page, 
                    PageSize = pageSize, 
                    TotalCount = products.Count,
                    Products = products 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting products");
                return StatusCode(500, new { message = "An error occurred while retrieving products", error = ex.Message });
            }
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                _logger.LogInformation("Getting product with ID {ProductId}", id);

                if (id <= 0)
                {
                    return BadRequest(new { message = "Product ID must be greater than 0" });
                }

                var connectionString = _configuration.GetConnectionString("AdventureWorksConnection");

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    var query = @"
                        SELECT 
                            p.ProductID, 
                            p.Name, 
                            p.ProductNumber, 
                            p.Color, 
                            p.ListPrice,
                            p.StandardCost,
                            p.Size,
                            p.Weight,
                            p.SellStartDate,
                            p.SellEndDate,
                            pc.Name as CategoryName,
                            ps.Name as SubcategoryName
                        FROM Production.Product p
                        LEFT JOIN Production.ProductSubcategory ps ON p.ProductSubcategoryID = ps.ProductSubcategoryID
                        LEFT JOIN Production.ProductCategory pc ON ps.ProductCategoryID = pc.ProductCategoryID
                        WHERE p.ProductID = @Id";

                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", id);
                    
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var product = new
                            {
                                ProductID = reader["ProductID"],
                                Name = reader["Name"],
                                ProductNumber = reader["ProductNumber"],
                                Color = reader["Color"] == DBNull.Value ? null : reader["Color"],
                                ListPrice = reader["ListPrice"],
                                StandardCost = reader["StandardCost"],
                                Size = reader["Size"] == DBNull.Value ? null : reader["Size"],
                                Weight = reader["Weight"] == DBNull.Value ? null : reader["Weight"],
                                SellStartDate = reader["SellStartDate"],
                                SellEndDate = reader["SellEndDate"] == DBNull.Value ? null : reader["SellEndDate"],
                                Category = reader["CategoryName"] == DBNull.Value ? null : reader["CategoryName"],
                                Subcategory = reader["SubcategoryName"] == DBNull.Value ? null : reader["SubcategoryName"],
                                ProfitMargin = CalculateProfitMargin(reader["ListPrice"], reader["StandardCost"]),
                                IsActive = reader["SellEndDate"] == DBNull.Value || (DateTime)reader["SellEndDate"] > DateTime.Now
                            };
                            
                            _logger.LogInformation("Product {ProductId} retrieved successfully", id);
                            return Ok(product);
                        }
                    }
                }

                _logger.LogWarning("Product with ID {ProductId} not found", id);
                return NotFound(new { message = $"Product with ID {id} not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting product with ID {ProductId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the product", error = ex.Message });
            }
        }

        // GET: api/Products/search?term=mountain
        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string term, [FromQuery] string color = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(term))
                {
                    return BadRequest(new { message = "Search term is required" });
                }

                _logger.LogInformation("Searching products with term: {Term}, color: {Color}", term, color);

                var connectionString = _configuration.GetConnectionString("AdventureWorksConnection");
                var products = new List<object>();

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    
                    var query = @"
                        SELECT TOP 50 
                            ProductID, 
                            Name, 
                            ProductNumber, 
                            Color, 
                            ListPrice,
                            StandardCost
                        FROM Production.Product 
                        WHERE Name LIKE @Term 
                          AND (@Color IS NULL OR Color = @Color)
                          AND SellEndDate IS NULL
                        ORDER BY Name";

                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Term", $"%{term}%");
                    command.Parameters.AddWithValue("@Color", string.IsNullOrEmpty(color) ? (object)DBNull.Value : color);
                    
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            products.Add(new
                            {
                                ProductID = reader["ProductID"],
                                Name = reader["Name"],
                                ProductNumber = reader["ProductNumber"],
                                Color = reader["Color"] == DBNull.Value ? null : reader["Color"],
                                ListPrice = reader["ListPrice"],
                                StandardCost = reader["StandardCost"],
                                ProfitMargin = CalculateProfitMargin(reader["ListPrice"], reader["StandardCost"])
                            });
                        }
                    }
                }

                _logger.LogInformation("Search returned {Count} products", products.Count);
                return Ok(new { 
                    SearchTerm = term, 
                    ColorFilter = color,
                    Results = products 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching products with term: {Term}", term);
                return StatusCode(500, new { message = "An error occurred while searching products", error = ex.Message });
            }
        }

        // GET: api/Products/categories
        [HttpGet("categories")]
        public async Task<IActionResult> GetProductCategories()
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("AdventureWorksConnection");
                var categories = new List<object>();

                using (var connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    
                    var query = @"
                        SELECT 
                            pc.ProductCategoryID,
                            pc.Name as CategoryName,
                            ps.ProductSubcategoryID,
                            ps.Name as SubcategoryName
                        FROM Production.ProductCategory pc
                        LEFT JOIN Production.ProductSubcategory ps ON pc.ProductCategoryID = ps.ProductCategoryID
                        ORDER BY pc.Name, ps.Name";

                    var command = new SqlCommand(query, connection);
                    
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            categories.Add(new
                            {
                                CategoryID = reader["ProductCategoryID"],
                                CategoryName = reader["CategoryName"],
                                SubcategoryID = reader["ProductSubcategoryID"] == DBNull.Value ? null : reader["ProductSubcategoryID"],
                                SubcategoryName = reader["SubcategoryName"] == DBNull.Value ? null : reader["SubcategoryName"]
                            });
                        }
                    }
                }

                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting product categories");
                return StatusCode(500, new { message = "An error occurred while retrieving product categories", error = ex.Message });
            }
        }

        private static decimal? CalculateProfitMargin(object listPrice, object standardCost)
        {
            try
            {
                if (listPrice == DBNull.Value || standardCost == DBNull.Value)
                    return null;

                var price = Convert.ToDecimal(listPrice);
                var cost = Convert.ToDecimal(standardCost);

                if (cost == 0) return null;
                
                return ((price - cost) / cost) * 100;
            }
            catch
            {
                return null;
            }
        }
    }
}