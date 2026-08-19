using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.DTOs
{
    public class ReviewAddDto
    {
        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;
    }
}
