using BCrypt.Net;
using EmployeePortal.DTOS;
using EmployeePortal.Helpers;
using EmployeePortal.Models;
using EmployeePortal.Repositories;

namespace EmployeePortal.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        private readonly IConfiguration _configuration;

        public AuthService(
            IAuthRepository authRepository,
            IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;
        }

        public async Task<bool> Register(RegisterDto registerDto)
        {
            var existingUser =
                await _authRepository.GetUserByEmail(registerDto.Email);

            if (existingUser != null)
                throw new Exception("Email already exists");

            var user = new User
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password)
            };

            await _authRepository.Register(user);

            return true;
        }
        
        public async Task<string?> Login(LoginDto loginDto)
        {
            var user = await _authRepository.GetUserByEmail(loginDto.Email);

            if (user == null)
                return null;

            bool validPassword =
                BCrypt.Net.BCrypt.Verify(
                    loginDto.Password,
                    user.PasswordHash);

            if (!validPassword)
                return null;

            return JwtHelper.GenerateToken(
                user.Email,
                _configuration);
        }
    }
}