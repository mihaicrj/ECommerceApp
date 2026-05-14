using E_Commerce_API.Models.Domain;

namespace E_Commerce_API.Data.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<IEnumerable<Product>> GetProductsByIdsAsync(IEnumerable<int> ids);
        Task<Product?> GetProductByIdAsync(int id);
    }
}
