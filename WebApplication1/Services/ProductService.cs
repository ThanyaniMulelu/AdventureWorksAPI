using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductSearchDto search)
        {
            _logger.LogInformation("Getting products with search criteria: {@Search}", search);
            
            // Validate search parameters
            if (search.Page < 1) search.Page = 1;
            if (search.PageSize < 1 || search.PageSize > 100) search.PageSize = 20;

            return await _productRepository.GetProductsAsync(search);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            _logger.LogInformation("Getting product by ID: {ProductId}", id);
            
            if (id <= 0)
            {
                throw new ArgumentException("Product ID must be greater than 0", nameof(id));
            }

            return await _productRepository.GetProductByIdAsync(id);
        }

        public async Task<PagedResult<ProductDto>> SearchProductsAsync(ProductSearchDto search)
        {
            _logger.LogInformation("Searching products with criteria: {@Search}", search);
            
            if (search.Page < 1) search.Page = 1;
            if (search.PageSize < 1 || search.PageSize > 100) search.PageSize = 20;

            return await _productRepository.SearchProductsAsync(search);
        }

        public async Task<List<string>> GetProductColorsAsync()
        {
            _logger.LogInformation("Getting product colors");
            return await _productRepository.GetProductColorsAsync();
        }

        public async Task<List<string>> GetProductCategoriesAsync()
        {
            _logger.LogInformation("Getting product categories");
            return await _productRepository.GetProductCategoriesAsync();
        }
    }
}