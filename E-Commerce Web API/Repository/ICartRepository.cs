using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Services;

namespace E_Commerce_Web_API.Repository
{
    public interface ICartRepository: IGenericRepository<Cart>
    {
         Task<Cart?> GetByCustomerIdAsync(int id);
        Task<CartItem?> GetCartItemAsync(int cartId, int productId);
        Task<CartItem?> GetCartItemByIdAsync(int itemId);
    }
}
