using E_Commerce_Web_API.Data;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repositories;
using E_Commerce_Web_API.Services;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Web_API.Repository
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context)
            : base(context)
        {

        }
        public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId)
        {
            return await _context.Reviews
                .Where(r => r.ProductId == productId)
                .Include(r => r.User)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<bool> ExistsAsync(int productId, string userId)
        {
            return await _context.Reviews
                .AnyAsync(r => r.ProductId == productId && r.UserId == userId);
        }
    }
}
