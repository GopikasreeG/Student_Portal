using System.Data;
using Microsoft.Data.SqlClient;
using StudentPortal.Api.Models;

namespace StudentPortal.Api.Data;

/// <summary>
/// Pure ADO.NET repository (no ORM): SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter + DataSet,
/// parameterized queries and one stored procedure.
/// </summary>
public class CourseRepository : ICourseRepository
{
    private readonly string _connectionString;

    public CourseRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");
    }

    // Disconnected access: SqlDataAdapter + DataSet
    public Task<IEnumerable<Course>> GetAllAsync()
    {
        const string sql = "SELECT Id, Title, Description, Credits, CreatedAt FROM dbo.Courses ORDER BY Id";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(sql, connection);
        using var adapter = new SqlDataAdapter(command);

        var dataSet = new DataSet();
        adapter.Fill(dataSet, "Courses");

        var courses = dataSet.Tables["Courses"]!.Rows
            .Cast<DataRow>()
            .Select(r => new Course
            {
                Id = (int)r["Id"],
                Title = (string)r["Title"],
                Description = r["Description"] as string,
                Credits = (int)r["Credits"],
                CreatedAt = (DateTime)r["CreatedAt"]
            })
            .ToList();

        return Task.FromResult<IEnumerable<Course>>(courses);
    }

    // Connected, forward-only access: SqlDataReader
    public async Task<Course?> GetByIdAsync(int id)
    {
        const string sql = "SELECT Id, Title, Description, Credits, CreatedAt FROM dbo.Courses WHERE Id = @Id";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync()) return null;

        return new Course
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Title = reader.GetString(reader.GetOrdinal("Title")),
            Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
            Credits = reader.GetInt32(reader.GetOrdinal("Credits")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    // Stored procedure
    public async Task<int> CreateAsync(Course course)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.usp_CreateCourse", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)course.Description ?? DBNull.Value;
        command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Course course)
    {
        const string sql = @"UPDATE dbo.Courses
                             SET Title = @Title, Description = @Description, Credits = @Credits
                             WHERE Id = @Id";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = course.Id;
        command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = course.Title;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)course.Description ?? DBNull.Value;
        command.Parameters.Add("@Credits", SqlDbType.Int).Value = course.Credits;

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Courses WHERE Id = @Id";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }
}
