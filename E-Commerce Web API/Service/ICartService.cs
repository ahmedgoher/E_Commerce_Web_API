using E_Commerce_Web_API.DTOs;

namespace E_Commerce_Web_API.Service
{
    public interface ICartService
    {
        Task AddToCartAsync(int customerId, AddCartItemDto model);
        Task UpdateCartItemAsync(
    int customerId,
    int itemId,
    UpdateCartItemDto model);
        Task RemoveFromCartAsync(int customerId, int itemId);
        Task ClearCartAsync(int customerId);
    }
}
