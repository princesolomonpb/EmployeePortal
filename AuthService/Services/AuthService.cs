using BCrypt.Net;
using AuthService.DTOS;
using AuthService.Helpers;
using AuthService.Models;
using AuthService.Repositories;

namespace AuthService.Services
{
    public class AuthServiceManager : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        private readonly IConfiguration _configuration;

        public AuthServiceManager(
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