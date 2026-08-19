namespace E_Commerce_Web_API.DTOs
{
    public class ProductReadDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;
    }
}
