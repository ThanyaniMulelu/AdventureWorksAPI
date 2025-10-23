using Microsoft.Data.SqlClient;
using Dapper;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AdventureWorksConnection") 
                ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductSearchDto search)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var baseQuery = @"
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
                    ps.Name as SubcategoryName,
                    CASE 
                        WHEN p.StandardCost > 0 THEN ((p.ListPrice - p.StandardCost) / p.StandardCost) * 100 
                        ELSE NULL 
                    END as ProfitMargin,
                    CASE 
                        WHEN p.SellEndDate IS NULL OR p.SellEndDate > GETDATE() THEN 1 
                        ELSE 0 
                    END as IsActive
                FROM Production.Product p
                LEFT JOIN Production.ProductSubcategory ps ON p.ProductSubcategoryID = ps.ProductSubcategoryID
                LEFT JOIN Production.ProductCategory pc ON ps.ProductCategoryID = pc.ProductCategoryID
                WHERE 1=1";

            var countQuery = "SELECT COUNT(*) FROM Production.Product p WHERE 1=1";
            var whereClauses = new List<string>();
            var parameters = new DynamicParameters();

            // Build where clauses
            if (!string.IsNullOrEmpty(search.Color))
            {
                whereClauses.Add("p.Color = @Color");
                parameters.Add("Color", search.Color);
            }

            if (search.MinPrice.HasValue)
            {
                whereClauses.Add("p.ListPrice >= @MinPrice");
                parameters.Add("MinPrice", search.MinPrice.Value);
            }

            if (search.MaxPrice.HasValue)
            {
                whereClauses.Add("p.ListPrice <= @MaxPrice");
                parameters.Add("MaxPrice", search.MaxPrice.Value);
            }

            // Add where clauses to queries
            var whereClause = whereClauses.Any() ? " AND " + string.Join(" AND ", whereClauses) : "";
            baseQuery += whereClause + " ORDER BY p.Name OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
            countQuery += whereClause;

            // Add paging parameters
            parameters.Add("Offset", (search.Page - 1) * search.PageSize);
            parameters.Add("PageSize", search.PageSize);

            // Execute queries
            var products = (await connection.QueryAsync<ProductDto>(baseQuery, parameters)).ToList();
            var totalCount = await connection.ExecuteScalarAsync<int>(countQuery, parameters);

            return new PagedResult<ProductDto>
            {
                Items = products,
                TotalCount = totalCount,
                Page = search.Page,
                PageSize = search.PageSize
            };
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            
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
                    ps.Name as SubcategoryName,
                    CASE 
                        WHEN p.StandardCost > 0 THEN ((p.ListPrice - p.StandardCost) / p.StandardCost) * 100 
                        ELSE NULL 
                    END as ProfitMargin,
                    CASE 
                        WHEN p.SellEndDate IS NULL OR p.SellEndDate > GETDATE() THEN 1 
                        ELSE 0 
                    END as IsActive
                FROM Production.Product p
                LEFT JOIN Production.ProductSubcategory ps ON p.ProductSubcategoryID = ps.ProductSubcategoryID
                LEFT JOIN Production.ProductCategory pc ON ps.ProductCategoryID = pc.ProductCategoryID
                WHERE p.ProductID = @Id";

            return await connection.QueryFirstOrDefaultAsync<ProductDto>(query, new { Id = id });
        }

        public async Task<PagedResult<ProductDto>> SearchProductsAsync(ProductSearchDto search)
        {
            using var connection = new SqlConnection(_connectionString);
            
            var baseQuery = @"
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
                    ps.Name as SubcategoryName,
                    CASE 
                        WHEN p.StandardCost > 0 THEN ((p.ListPrice - p.StandardCost) / p.StandardCost) * 100 
                        ELSE NULL 
                    END as ProfitMargin,
                    CASE 
                        WHEN p.SellEndDate IS NULL OR p.SellEndDate > GETDATE() THEN 1 
                        ELSE 0 
                    END as IsActive
                FROM Production.Product p
                LEFT JOIN Production.ProductSubcategory ps ON p.ProductSubcategoryID = ps.ProductSubcategoryID
                LEFT JOIN Production.ProductCategory pc ON ps.ProductCategoryID = pc.ProductCategoryID
                WHERE 1=1";

            var countQuery = "SELECT COUNT(*) FROM Production.Product p WHERE 1=1";
            var whereClauses = new List<string>();
            var parameters = new DynamicParameters();

            // Search term
            if (!string.IsNullOrEmpty(search.SearchTerm))
            {
                whereClauses.Add("p.Name LIKE @SearchTerm");
                parameters.Add("SearchTerm", $"%{search.SearchTerm}%");
            }

            // Add other filters (same as GetProductsAsync)
            if (!string.IsNullOrEmpty(search.Color))
            {
                whereClauses.Add("p.Color = @Color");
                parameters.Add("Color", search.Color);
            }

            var whereClause = whereClauses.Any() ? " AND " + string.Join(" AND ", whereClauses) : "";
            baseQuery += whereClause + " ORDER BY p.Name OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
            countQuery += whereClause;

            parameters.Add("Offset", (search.Page - 1) * search.PageSize);
            parameters.Add("PageSize", search.PageSize);

            var products = (await connection.QueryAsync<ProductDto>(baseQuery, parameters)).ToList();
            var totalCount = await connection.ExecuteScalarAsync<int>(countQuery, parameters);

            return new PagedResult<ProductDto>
            {
                Items = products,
                TotalCount = totalCount,
                Page = search.Page,
                PageSize = search.PageSize
            };
        }

        public async Task<List<string>> GetProductColorsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            
            var query = "SELECT DISTINCT Color FROM Production.Product WHERE Color IS NOT NULL ORDER BY Color";
            return (await connection.QueryAsync<string>(query)).ToList();
        }

        public async Task<List<string>> GetProductCategoriesAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            
            var query = "SELECT Name FROM Production.ProductCategory ORDER BY Name";
            return (await connection.QueryAsync<string>(query)).ToList();
        }
    }
}