using System.Data;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Models;

namespace StudentPortal.Api.Data;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"SELECT Id, Name, DateOfBirth, Designation, Email, PasswordHash
                             FROM dbo.Users WHERE Email = @Email";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync()) return null;

        return new User
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            DateOfBirth = reader.GetDateTime(2),
            Designation = reader.GetString(3),
            Email = reader.GetString(4),
            PasswordHash = reader.GetString(5)
        };
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.Users WHERE Email = @Email";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;

        await connection.OpenAsync();
        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"INSERT INTO dbo.Users (Name, DateOfBirth, Designation, Email, PasswordHash)
                             VALUES (@Name, @Dob, @Designation, @Email, @PasswordHash);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
        command.Parameters.Add("@Dob", SqlDbType.Date).Value = user.DateOfBirth.Date;
        command.Parameters.Add("@Designation", SqlDbType.NVarChar, 10).Value = user.Designation;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = user.Email;
        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 512).Value = user.PasswordHash;

        await connection.OpenAsync();
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }
}
