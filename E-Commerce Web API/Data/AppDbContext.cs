using E_Commerce_Web_API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity;
namespace E_Commerce_Web_API.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
       public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
       public virtual DbSet<Cart> Carts { get; set; }
       public virtual DbSet<CartItem> CartItems { get; set; }
       public virtual DbSet<Category> Categories { get; set; }
       public virtual DbSet<Customer> Customers { get; set; }
       public virtual DbSet<Order> Orders { get; set; }
       public virtual DbSet<OrderItem> OrderItems { get; set; }
       public virtual DbSet<Product> Products { get; set; }
       public virtual DbSet<Review> Reviews { get; set; }
       public virtual DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ب) العميل والسلة (One-to-One)
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.Cart)
                .WithOne(cart => cart.Customer)
                .HasForeignKey<Cart>(cart => cart.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // ج) الطلب والعميل (One-to-Many مع منع المسح التلقائي المتبادل)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // يمنع مسح العميل لو له طلبات مسجلة للحفاظ على السجلات المالية
            modelBuilder.Entity<Review>()
    .HasKey(r => r.Id); // 👈 تحديد الـ Primary Key صراحةً
            // د) عناصر الطلب والمنتج
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================
            // 3. تحديد دقة الأسعار والخصومات (Decimal Precision)
            // ==========================================
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);



        }

    }
}
