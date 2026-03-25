using CrimeControl.Models;
using CrimeControl.UiModels;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public sealed class CrimeRepository : Repository<Crime>
{
    public CrimeRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public override async Task<IEnumerable<Crime>> GetAll()
    {
        const string query = "SELECT * FROM dbo.Crimes ORDER BY IdCrime";
        await using var connection = await OpenConnection();
        return await connection.QueryAsync<Crime>(query);
    }

    public override async Task<int> Add(Crime model)
    {
        const string query =
            "INSERT INTO dbo.Crimes(CrimeTitle, CrimeDate, CrimeDescription) OUTPUT INSERTED.IdCrime VALUES(@CrimeTitle, @CrimeDate, @CrimeDescription)";
        var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.IdCrime = id;
        return id;
    }

    public override async Task<int> Update(Crime model)
    {
        const string query =
            "UPDATE dbo.Crimes SET CrimeTitle = @CrimeTitle, CrimeDate = @CrimeDate, CrimeDescription = @CrimeDescription WHERE IdCrime = @IdCrime";
        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }

    public async Task Delete(int id)
    {
        const string query = "DELETE FROM dbo.Crimes WHERE IdCrime = @IdCrime";
        await using var connection = await OpenConnection();
        await connection.ExecuteAsync(query, new { IdCrime = id });
    }

    public async Task<IEnumerable<OpenStatusedCrime>> GetOpenStatusedCrimes()
    {
        const string query = @"SELECT c.IdCrime, c.CrimeTitle, c.CrimeDate, c.CrimeDescription,
CASE WHEN cc.IdCrime IS NULL THEN 0 ELSE 1 END AS HasCriminalCase
FROM dbo.Crimes c
LEFT JOIN dbo.CriminalCases cc ON c.IdCrime = cc.IdCrime
ORDER BY c.IdCrime";
        await using var connection = await OpenConnection();
        return await connection.QueryAsync<OpenStatusedCrime>(query);
    }
}