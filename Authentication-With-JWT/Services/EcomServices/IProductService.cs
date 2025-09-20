using Authentication_With_JWT.Models.EcomModels;

namespace Authentication_With_JWT.Services.EcomServices
{
    public interface IProductService
    {
        Task<Product> CreateAsync(Product product);
        Task<Product?> GetByCodeAsync(string productCode);
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> UpdateAsync(string productCode, Product product);
        Task<bool> DeleteAsync(string productCode);
    }
}
