using E_Commerce_Web_API.Data;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Services;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Web_API.Repository
{
    public class CustomerRepository
    : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(AppDbContext context)
            : base(context)
        {
        }
        public async Task<Customer?> GetByUserIdAsync(string userId)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
        public async Task<IEnumerable<Customer>> GetAllWithUserAsync()
        {
            return await _context.Customers
                .Include(c => c.User)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Customer> GetByIdWithUserAsync(int id)
        {
            return await _context.Customers.Include(c => c.User)
        .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
