using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Services;

namespace E_Commerce_Web_API.Repository
{
    public interface IOrderRepository: IGenericRepository<Order>
    {
        Task<IEnumerable<Order>> GetAllWithCustomerAsync();
        Task<Order> GetByIDWithAllinfoAsync(int id);
        Task<Order> GetOrderByID(int id);
        Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId);
    }
}
