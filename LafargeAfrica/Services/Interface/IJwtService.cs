using LafargeAfrica.Models;

namespace LafargeAfrica.Services.Interface
{
    public interface IJwtService
    {
        Task<string> GenerateToken(User user);
    }
}
