using E_Commerce_Web_API.Models;

namespace E_Commerce_Web_API.DTOs
{
    public class OrderDetailsDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string OrderStatus { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
