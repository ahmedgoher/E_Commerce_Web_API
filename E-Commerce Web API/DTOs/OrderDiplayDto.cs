using E_Commerce_Web_API.Models;

namespace E_Commerce_Web_API.DTOs
{
    public class OrderDiplayDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } 
        public decimal TotalAmount { get; set; }
        public string? OrderStatus { get; set; } 
        public string? CustomerName { get; set; }
        
    }
}
