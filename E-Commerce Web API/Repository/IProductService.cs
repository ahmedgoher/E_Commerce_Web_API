using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Models;

namespace E_Commerce_Web_API.Services
{
    public interface IProductService : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllWithCategoryAsync();

        // دالة لجلب منتج واحد بالتفصيل عن طريق الـ ID
        Task<Product?> GetByIdWithCategoryAsync(int id);
        Task<PaginationDto<Product>> GetFilteredProductsAsync(
    string? searchTerm,
    int? categoryId,
    decimal? minPrice,
    decimal? maxPrice,
    int pageNumber = 1,
    int pageSize = 10);
    }
}
