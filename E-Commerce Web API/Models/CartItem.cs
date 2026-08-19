using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Range(1, 100, ErrorMessage = "الكمية يجب أن تكون على الأقل 1")]
        public int Quantity { get; set; }

        // Foreign Key للسلة
        public int CartId { get; set; }
        public Cart? Cart { get; set; }

        // Foreign Key للمنتج
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
