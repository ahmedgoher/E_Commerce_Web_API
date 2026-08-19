using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.DTOs
{
    public class ProductAddDto
    {
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public IFormFile? Image { get; set; }
    }
}
