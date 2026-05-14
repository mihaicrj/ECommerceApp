using E_Commerce_API.Models.DTOs;

namespace E_Commerce_API.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);

    }
}
