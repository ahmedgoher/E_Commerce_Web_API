namespace E_Commerce_Web_API.DTOs
{
    public class ReviewReadDto
    {
        public int Id { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime ReviewDate { get; set; }

        public string UserName { get; set; } = string.Empty;
    }
}
