using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.Models
{
    public class Customer
    {
        public int Id { get; set; }

        // الربط مع ApplicationUser
        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        // بيانات خاصة بالـ E-Commerce
        public string Address { get; set; } = string.Empty;

        // العلاقات
        public Cart? Cart { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}