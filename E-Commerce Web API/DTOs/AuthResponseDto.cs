namespace E_Commerce_Web_API.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;

        public DateTime ExpireAt { get; set; }
    }
}
