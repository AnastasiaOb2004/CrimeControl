using System.Data.SqlClient;
using CrimeControl.Models;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public abstract class Repository<T> where T : DbModel
{
    private readonly IConfiguration _configuration;

    protected Repository(IConfiguration configuration) => _configuration = configuration;

    private string ConnectionString =>
        _configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException();

    protected async Task<SqlConnection> OpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    public abstract Task<IEnumerable<T>> GetAll();
    public abstract Task<int> Add(T model);
    public abstract Task<int> Update(T model);
}