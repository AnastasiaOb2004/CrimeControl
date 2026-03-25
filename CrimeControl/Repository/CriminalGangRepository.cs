using System.Data;
using System.Data.SqlClient;
using CrimeControl.Models;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public class CriminalGangRepository : Repository<CriminalGang>
{
//IdGang. NameGang, Territory

    public CriminalGangRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<CriminalGang?> Get(int id)
    {
        const string query = "SELECT * FROM dbo.CriminalGang WHERE IdGang = @IdGang";

        await using var connection = await OpenConnection();
        var criminalGang = await connection.QueryFirstOrDefaultAsync<CriminalGang>(query, new { IdGang = id });
        return criminalGang;
    }

    public override async Task<IEnumerable<CriminalGang>> GetAll()
    {
        const string query = "SELECT * FROM dbo.CriminalGang ORDER BY IdGang";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<CriminalGang>(query);
    }

    public override async Task<int> Add(CriminalGang model)
    {
        const string query =
            "INSERT INTO dbo.CriminalGang(NameGang, Territory) OUTPUT INSERTED.IdGang VALUES(@NameGang, @Territory);";

        await using var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.IdGang = id;
        return id;
    }

    public override async Task<int> Update(CriminalGang model)
    {
        const string query =
            "UPDATE dbo.CriminalGang SET NameGang = @NameGang, Territory = @Territory WHERE IdGang = @IdGang";

        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }

    public async Task Delete(int id)
    {
        const string query = "DELETE FROM dbo.CriminalGang WHERE IdGang = @IdGang";

        await using var connection = await OpenConnection();
        await connection.ExecuteAsync(query, new { IdGang = id });
    }
}