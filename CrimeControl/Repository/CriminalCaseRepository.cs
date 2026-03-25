using System.Data;
using System.Data.SqlClient;
using CrimeControl.Models;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public class CriminalCaseRepository : Repository<CriminalCase>
{
    //IdCrime, DateStart, DateEnd, Status
    public CriminalCaseRepository(IConfiguration configuration) : base(configuration)
    {
    }


    public async Task<CriminalCase?> Get(int id)
    {
        const string query = "SELECT * FROM dbo.CriminalCases WHERE IdCrime = @IdCrime";

        await using var connection = await OpenConnection();
        var criminalCase = await connection.QueryFirstOrDefaultAsync<CriminalCase>(query, new { IdCrime = id });
        return criminalCase;
    }
    
    public override async Task<IEnumerable<CriminalCase>> GetAll()
    {
        const string query = "SELECT * FROM dbo.CriminalCases;";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<CriminalCase>(query);
    }


    public override async Task<int> Add(CriminalCase model)
    {
        const string query = "INSERT INTO dbo.CriminalCases(IdCrime, DateStart, DateEnd, Status) OUTPUT INSERTED.IdCrime VALUES(@IdCrime, @DateStart, @DateEnd, @Status);";
        await using var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.IdCrime = id;
        return id;
    }
    
    public override async Task<int> Update(CriminalCase model)
    {
        const string query = "UPDATE dbo.CriminalCases SET DateStart = @DateStart, DateEnd = @DateEnd, Status = @Status WHERE IdCrime = @IdCrime;";
        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }
    


}