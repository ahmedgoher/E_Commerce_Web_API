using E_Commerce_Web_API.Data;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Services;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Web_API.Repository
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        public CartRepository(AppDbContext context)
            : base(context)
        {
            
        }
        public async Task<CartItem?> GetCartItemAsync(int cartId, int productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(x =>
                    x.CartId == cartId &&
                    x.ProductId == productId);
        }
        public async Task<CartItem?> GetCartItemByIdAsync(int itemId)
        {
            return await _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.Id == itemId);
        }
        public async Task<Cart?> GetByCustomerIdAsync(int id)
        {
            return await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        
    }
}
