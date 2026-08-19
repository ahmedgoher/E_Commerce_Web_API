using E_Commerce_Web_API.Data;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repositories;
using E_Commerce_Web_API.Services;

namespace E_Commerce_Web_API.Repository
{
    public class PaymentRepository
        : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(AppDbContext context)
            : base(context)
        {
        }
    }
}