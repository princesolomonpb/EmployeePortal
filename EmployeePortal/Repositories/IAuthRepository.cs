using EmployeePortal.Models;

namespace EmployeePortal.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmail(string email);
        Task<int> Register(User user);
    }
}
