using Dapper;
using EmployeePortal.Models;
using EmployeePortal.Repositories;
using Microsoft.Data.SqlClient;

public class AuthRepository : IAuthRepository
{
    private readonly IConfiguration _configuration;

    public AuthRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        using var connection = new SqlConnection(
            _configuration.GetConnectionString("DefaultConnection"));

        string sql = "SELECT * FROM Users WHERE Email=@Email";

        return await connection.QueryFirstOrDefaultAsync<User>(
            sql,
            new { Email = email });
    }

    public async Task<int> Register(User user)
    {
        using var connection = new SqlConnection(
            _configuration.GetConnectionString("DefaultConnection"));

        string sql = @"
        INSERT INTO Users
        (FullName,Email,PasswordHash)
        VALUES
        (@FullName,@Email,@PasswordHash)";

        return await connection.ExecuteAsync(sql, user);
    }
}