using System.Data;
using System.Data.SqlClient;
using CrimeControl.Models;
using CrimeControl.UiModels;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public class GangMemberRepository : Repository<GangMember>
{
//IdGang, IdCriminal, DateEnter, PersonTitle, DateExit
    public GangMemberRepository(IConfiguration configuration) : base(configuration)
    {
    }


    public async Task<IEnumerable<PersonGangMember>> GetOfGang(int gangId)
    {
        const string query = @"SELECT CONCAT(PC.FirstName, ' ', PC.LastName) AS FullName, GangMembers.* FROM dbo.GangMembers JOIN dbo.PersonCriminal PC on PC.IdCriminal = GangMembers.IdCriminal WHERE IdGang = @IdGang ORDER BY PC.IdCriminal";
        await using var connection = await OpenConnection();
        return await connection.QueryAsync<PersonGangMember>(query, new { IdGang = gangId });
    }

    public async Task Delete(int criminalId, int gangId)
    {
        const string query = "DELETE FROM dbo.GangMembers WHERE IdCriminal = @IdCriminal AND IdGang = @IdGang";

        await using var connection = await OpenConnection();
        await connection.ExecuteAsync(query, new { IdCriminal = criminalId, IdGang = gangId });
    }

    public override async Task<IEnumerable<GangMember>> GetAll()
    {
        const string query = "SELECT * FROM dbo.GangMembers ORDER BY IdGang, IdCriminal";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<GangMember>(query);
    }

    public override async Task<int> Add(GangMember model)
    {
        const string query =
            "INSERT INTO dbo.GangMembers(IdGang, IdCriminal, DateEnter, PersonTitle, DateExit) OUTPUT INSERTED.IdGang VALUES(@IdGang, @IdCriminal, @DateEnter, @PersonTitle, @DateExit)";

        await using var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.IdGang = id;
        return id;
    }

    public override async Task<int> Update(GangMember model)
    {
        const string query =
            "UPDATE dbo.GangMembers SET DateEnter = @DateEnter, PersonTitle = @PersonTitle, DateExit = @DateExit WHERE IdGang = @IdGang AND IdCriminal = @IdCriminal";

        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }
    
    public async Task<IEnumerable<GangMember>> GetAllOfPerson(int personId)
    {
        const string query = "SELECT * FROM dbo.GangMembers WHERE IdCriminal = @IdCriminal ORDER BY IdGang, IdCriminal";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<GangMember>(query, new { IdCriminal = personId });
    }
}