using System.Data;
using Microsoft.Data.SqlClient;
using WedApi.Properties;
using Dapper;

namespace WedApi;

public class StaffRepository : IStaffRepository
{
    private readonly string _connectionString;

    public StaffRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }
    
    private IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public async Task GetAll(Staff staff)
    {
        using var connection = CreateConnection();
        using var command = connection.CreateCommand();
    }
    
    public async Task<int> Create(Staff staff)
    {
        using var connection = CreateConnection();
        string sql = @"
        INSERT INTO Staff (StaffId, FullName, Birthday, Gender)
        VALUES (@StaffId, @FullName, @Birthday, @Gender);";

        var result = await connection.ExecuteAsync(sql, staff);
        return result;
    }

    
    public async Task<IEnumerable<Staff>> GetAll()
    {
        using var connection = CreateConnection();
        var sql = "SELECT StaffId, FullName, Birthday, Gender FROM Staff";
        return await connection.QueryAsync<Staff>(sql);
    }
    
    

    // public async Task<int> AddAsync(Staff staff)
    // {
    //     using var connection = new SqlConnection(connectionString);
    //     await connection.OpenAsync();
    //
    //     string sql = @"
    //     INSERT INTO Staff (StaffId, FullName, Birthday, Gender)
    //     VALUES (@StaffId, @FullName, @Birthday, @Gender);";
    //
    //     var result = await connection.ExecuteAsync(sql, staff);
    //     return result;  // returns number of affected rows
    // }

    // public int AddAsync(Staff staff)
    // {
    //     using var connection = CreateConnection();
    //
    //     string sql = @"
    //     INSERT INTO Staff (StaffId, FullName, Birthday, Gender)
    //     VALUES (@StaffId, @FullName, @Birthday, @Gender);
    // ";
    //     var result = await connection.ExecuteAsync(sql, staff);
    //
    //     return result;
    //     }
    // }

    public int AddAsync(Staff staff)
    {
        throw new NotImplementedException();
    }
    
    
    public async Task DeleteAsync(string staffId)
    {
        using var connection = CreateConnection();
        string sql = @"
        Delete From Staff where StaffId = @StaffId;""
    ";

        await connection.ExecuteAsync(sql, staffId);
    }


    public async Task UpdateAsync(Staff staff)
    {
        using var connection = CreateConnection();

        string sql = @"
        UPDATE Staff
        SET 
            FullName = @FullName,
            Birthday = @Birthday,
            Gender = @Gender
        WHERE StaffId = @StaffId;
    ";

        await connection.ExecuteAsync(sql, staff);
    }

    public Task<Staff?> GetByIdAsync(string staffId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Staff>> SearchAsync(string? staffId, int? gender, DateTime? fromDate, DateTime? toDate)
    {
        throw new NotImplementedException();
    }
}