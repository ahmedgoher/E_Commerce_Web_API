using E_Commerce_Web_API.Data;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repository;
using E_Commerce_Web_API.Services;

namespace E_Commerce_Web_API.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Category> Categories { get; private set; }
        public IProductService Products { get; private set; }
        public IOrderRepository Orders { get; private set; }
        public ICartRepository Carts { get; private set; }
        public IGenericRepository<CartItem> CartItems { get; private set; }
        public ICustomerRepository Customers { get; private set; }
        public IPaymentRepository Payments { get; }
        public IReviewRepository Reviews { get; }
        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            // تهيئة الـ Repositories وتمرير نفس الـ DbContext لهم جميعاً
            Categories = new GenericRepository<Category>(_context);
            Products = new ProductService(_context);
            Orders = new OrderRepository(_context);
            CartItems = new GenericRepository<CartItem>(_context);
            Carts = new CartRepository(_context);
            Customers = new CustomerRepository(_context);
            Payments = new PaymentRepository(context);
            Reviews = new ReviewRepository(context);
        }

        public async Task<int> CompleteAsync()
        {
            // حفظ جميع التغييرات التي تمت عبر كل الـ Repositories دفعة واحدة
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}