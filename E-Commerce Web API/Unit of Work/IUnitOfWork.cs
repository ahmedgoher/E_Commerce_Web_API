using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repository;
using E_Commerce_Web_API.Service;
using E_Commerce_Web_API.Services;

namespace E_Commerce_Web_API.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        // 1. تعريف الـ Repositories لكل الجداول
        IGenericRepository<Category> Categories { get; }
        IProductService Products { get; }
        IOrderRepository Orders { get; }
        IGenericRepository<CartItem> CartItems { get; }
        ICartRepository Carts { get; }
        ICustomerRepository Customers { get; }
        IPaymentRepository Payments { get; }
        IReviewRepository Reviews { get; }
        // 2. الدالة الموحدة لحفظ كل التغيرات دفعة واحدة
        Task<int> CompleteAsync();
    }
}