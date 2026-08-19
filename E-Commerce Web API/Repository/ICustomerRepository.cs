using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Services;

namespace E_Commerce_Web_API.Repository
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<IEnumerable<Customer>> GetAllWithUserAsync();
        Task<Customer> GetByIdWithUserAsync(int id);
        Task<Customer?> GetByUserIdAsync(string userId);
    }
}
