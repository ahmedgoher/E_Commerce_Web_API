using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Web_API.Services
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity); // 👈 مش بياخد SaveChanges
        void Update(T entity);   // 👈 التعديل متزامن
        void Delete(T entity);   // 👈 الحذف متزامن
    }
}
