namespace E_Commerce_Web_API.Models
{
    public class Cart
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign Key للعميل (Customer)
        public int CustomerId { get; set; } 
        public Customer? Customer { get; set; }

        // عناصر السلة (One-to-Many)
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
