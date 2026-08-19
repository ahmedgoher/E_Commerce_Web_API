using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Web_API.DTOs
{
    public class CustomerReadDto
    {
        public int Id { get; set; }

        
        public string FullName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
