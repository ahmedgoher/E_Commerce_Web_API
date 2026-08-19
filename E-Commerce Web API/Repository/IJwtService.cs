using E_Commerce_Web_API.Models;

namespace E_Commerce_Web_API.Services
{
    public interface IJwtService
    {
        Task<string> CreateToken(ApplicationUser user);
    }
}
