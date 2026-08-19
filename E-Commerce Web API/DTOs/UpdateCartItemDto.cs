using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.DTOs
{
    public class UpdateCartItemDto
    {
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
