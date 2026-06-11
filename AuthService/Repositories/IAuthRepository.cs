using AuthService.Models;

namespace AuthService.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task<int> Register(User user);
    }
}
