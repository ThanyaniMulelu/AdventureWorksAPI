using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IProductService
    {
        Task<PagedResult<ProductDto>> GetProductsAsync(ProductSearchDto search);
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<PagedResult<ProductDto>> SearchProductsAsync(ProductSearchDto search);
        Task<List<string>> GetProductColorsAsync();
        Task<List<string>> GetProductCategoriesAsync();
    }
}