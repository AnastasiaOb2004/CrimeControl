using CrimeControl.Models;
using CrimeControl.UiModels;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public class CriminalCaseParticipantRepository : Repository<CriminalCaseParticipant>
{
    //IdPersonCriminal, IdCrime, Status
    public CriminalCaseParticipantRepository(IConfiguration configuration) : base(configuration)
    {
    }


    public async Task<List<CriminalCaseParticipant>> FindByPerson(int idPersonCriminal)
    {
        const string query = "SELECT * FROM dbo.CriminalCaseParticipants WHERE IdPersonCriminal = @IdPersonCriminal";

        await using var connection = await OpenConnection();
        var criminalCaseParticipants =
            await connection.QueryAsync<CriminalCaseParticipant>(query,
                new { IdPersonCriminal = idPersonCriminal });
        return criminalCaseParticipants.ToList();
    }


    public override async Task<IEnumerable<CriminalCaseParticipant>> GetAll()
    {
        const string query = "SELECT * FROM dbo.CriminalCaseParticipants;";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<CriminalCaseParticipant>(query);
    }


    public override async Task<int> Add(CriminalCaseParticipant model)
    {
        const string query =
            "INSERT INTO dbo.CriminalCaseParticipants(IdPersonCriminal, IdCrime, Status) OUTPUT INSERTED.IdCrime VALUES(@IdPersonCriminal, @IdCrime, @Status);";
        await using var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.IdCrime = id;
        return id;
    }

    public override async Task<int> Update(CriminalCaseParticipant model)
    {
        const string query =
            "UPDATE dbo.CriminalCaseParticipants SET Status = @Status WHERE IdPersonCriminal = @IdPersonCriminal AND IdCrime = @IdCrime;";
        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }

    public async Task Delete(int idPersonCriminal, int idCrime)
    {
        const string query =
            "DELETE FROM dbo.CriminalCaseParticipants WHERE IdPersonCriminal = @IdPersonCriminal AND IdCrime = @IdCrime;";
        await using var connection = await OpenConnection();
        await connection.ExecuteAsync(query, new { IdPersonCriminal = idPersonCriminal, IdCrime = idCrime });
    }

    public async Task<IEnumerable<CriminalCaseParticipant>> GetCriminalCaseParticipants(int idCrime)
    {
        const string query = "SELECT * FROM dbo.CriminalCaseParticipants WHERE IdCrime = @IdCrime;";
        await using var connection = await OpenConnection();
        return await connection.QueryAsync<CriminalCaseParticipant>(query, new { IdCrime = idCrime });
    }


    public async Task<IEnumerable<PersonCriminalCaseParticipant>> GetPersonCriminalCaseParticipants(int idCrime)
    {
        //Fullname generate, StatusName generate via switch
        const string query = @"
        SELECT 
            CCP.IdPersonCriminal,
            CCP.IdCrime,
            CCP.Status,
            J.SentencedTo AS SentencedTo,
            CONCAT(PC.FirstName, ' ', PC.LastName) AS Fullname,
            CASE 
                WHEN CCP.Status = 0 THEN 'Accused'
                WHEN CCP.Status = 1 THEN 'Witness'
                ELSE 'Unknown'
            END AS StatusName
        FROM dbo.CriminalCaseParticipants CCP
        JOIN dbo.PersonCriminal PC ON CCP.IdPersonCriminal = PC.IdCriminal
        LEFT JOIN dbo.Judgments J on PC.IdCriminal = J.IdPersonCriminal
        WHERE CCP.IdCrime = @IdCrime;";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<PersonCriminalCaseParticipant>(query, new { IdCrime = idCrime });
    }
}