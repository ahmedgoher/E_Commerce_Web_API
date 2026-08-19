namespace E_Commerce_Web_API.DTOs
{
    public class CartReadDto
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public List<CartItemReadDto> Items { get; set; } = new();
    }
}
