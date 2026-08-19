using E_Commerce_Web_API.Data;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Services;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Web_API.Repository
{
    public class OrderRepository:GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context)
            : base(context)
        {
            
        }

        public async Task<IEnumerable<Order>> GetAllWithCustomerAsync()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .ThenInclude(c => c.User)
                .ToListAsync();
        }
    
        public async Task<Order> GetByIDWithAllinfoAsync(int id)
        {
            return await _context.Orders
        .Include(o => o.Customer)
        .ThenInclude(c => c.User)
        .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.Product)
        .FirstOrDefaultAsync(o => o.Id == id);
        }
        public async Task<Order> GetOrderByID(int id)
        {
            return await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        }
        public async Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
