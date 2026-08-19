using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Services;

namespace E_Commerce_Web_API.Repository
{
    public interface IReviewRepository:IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetByProductIdAsync(int productId);
        Task<bool> ExistsAsync(int productId, string userId);
    }
}
