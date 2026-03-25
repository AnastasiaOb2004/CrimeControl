using CrimeControl.Models;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public class AppUserRepository : Repository<AppUser>
{
    public AppUserRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public override async Task<IEnumerable<AppUser>> GetAll()
    {
        const string query = "SELECT AppUserId, Login, Password, IsAdmin FROM dbo.AppUsers";
        await using var connection = await OpenConnection();
        return await connection.QueryAsync<AppUser>(query);
    }

    public override async Task<int> Add(AppUser model)
    {
        const string query =
            "INSERT INTO dbo.AppUsers (Login, Password, IsAdmin) OUTPUT INSERTED.AppUserId VALUES(@Login, @Password, @IsAdmin);";
        await using var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.AppUserId = id;
        return id;
    }

    public override async Task<int> Update(AppUser model)
    {
        const string query =
            "UPDATE dbo.AppUsers SET Login = @Login, Password = @Password, IsAdmin = @IsAdmin WHERE AppUserId = @AppUserId";
        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }

    public async Task<int> Delete(int id)
    {
        const string query = "DELETE FROM dbo.AppUsers WHERE AppUserId = @AppUserId";
        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, new { AppUserId = id });
    }

    public async Task<AppUser?> FindByCredentials(string login, string password)
    {
        const string query =
            "SELECT AppUserId, Login, Password, IsAdmin FROM dbo.AppUsers WHERE Login = @Login AND Password = @Password";

        await using var connection = await OpenConnection();
        var user = await connection.QueryFirstOrDefaultAsync<AppUser>(query,
            new { Login = login, Password = password });
        return user;
    }
}