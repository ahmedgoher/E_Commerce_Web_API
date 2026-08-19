using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.Models
{
    public class Review
    {
        [Key] // 👈 بيحدد إن ده الـ Primary Key
        public int Id { get; set; }

        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; } // من 1 لـ 5

        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Foreign Key للمنتج
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        // Foreign Key للمستخدم/العميل
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
    }
}
