using System.Data;
using System.Data.SqlClient;
using CrimeControl.Models;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public class JudgmentRepository : Repository<Judgment>
{
    //IdJudgment, IdPersonCriminal, SentencedTo, IdCrime
    public JudgmentRepository(IConfiguration configuration) : base(configuration)
    {
    }


    public override async Task<IEnumerable<Judgment>> GetAll()
    {
        const string query = "SELECT * FROM dbo.Judgments;";
        await using var connection = await OpenConnection();
        return await connection.QueryAsync<Judgment>(query);
    }

    public override async Task<int> Add(Judgment model)
    {
        const string query =
            "INSERT INTO dbo.Judgments(IdPersonCriminal, SentencedTo, IdCrime) OUTPUT INSERTED.IdJudgment VALUES(@IdPersonCriminal, @SentencedTo, @IdCrime);";
        await using var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.IdJudgment = id;
        return id;
    }

    public override async Task<int> Update(Judgment model)
    {
        const string query =
            "UPDATE dbo.Judgments SET SentencedTo = @SentencedTo WHERE IdJudgment = @IdJudgment;";
        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }
    
    public async Task Delete(int id)
    {
        const string query =
            "DELETE FROM dbo.Judgments WHERE IdJudgment = @IdJudgment;";
        await using var connection = await OpenConnection();
        await connection.ExecuteAsync(query, new { IdJudgment = id });
    }
    
    public async Task<IEnumerable<Judgment>> FindByPerson(int idPersonCriminal)
    {
        const string query = "SELECT * FROM dbo.Judgments WHERE IdPersonCriminal = @IdPersonCriminal;";
        await using var connection = await OpenConnection();
        return await connection.QueryAsync<Judgment>(query, new { IdPersonCriminal = idPersonCriminal });
    }
}