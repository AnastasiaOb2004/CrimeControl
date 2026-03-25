using System.Data;
using System.Data.SqlClient;
using CrimeControl.Models;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace CrimeControl.Repository;

public class PersonCriminalRepository : Repository<PersonCriminal> {
    private static PersonCriminalRepository? _instance;
    private static readonly object _lock = new();
    private static IConfiguration? _configuration;

    private PersonCriminalRepository(IConfiguration configuration) : base(configuration) {
    }

    public static void Initialize(IConfiguration configuration) {
        if (_instance == null) {
            lock (_lock) {
                if (_instance == null) {
                    _configuration = configuration;
                    _instance = new PersonCriminalRepository(configuration);
                }
            }
        }
    }

    public static PersonCriminalRepository Instance {
        get {
            if (_instance == null)
                throw new InvalidOperationException("Repository not initialized. Call Initialize() first.");

            return _instance;
        }
    }

    public async Task<PersonCriminal?> Get(int id) {
        const string query = "SELECT * FROM dbo.PersonCriminal WHERE IdCriminal = @IdCriminal";

        await using var connection = await OpenConnection();
        return await connection.QueryFirstOrDefaultAsync<PersonCriminal>(query, new { IdCriminal = id });
    }

    public override async Task<IEnumerable<PersonCriminal>> GetAll() {
        const string query = "SELECT * FROM dbo.PersonCriminal ORDER BY IdCriminal";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<PersonCriminal>(query);
    }

    public override async Task<int> Add(PersonCriminal model) {
        const string query =
            "INSERT INTO dbo.PersonCriminal(FirstName, LastName, NickName, Height, HairColor, EyeColor, SpecialInfo, Citizenship, BirthDate, BirthPlace, LastLocation, Languages, CriminalProfession, IsDead, IsArchive, Wanted, PhotoUrl) OUTPUT INSERTED.IdCriminal " +
            "VALUES(@FirstName, @LastName, @NickName, @Height, @HairColor, @EyeColor, @SpecialInfo, @Citizenship, @BirthDate, @BirthPlace, @LastLocation, @Languages, @CriminalProfession, @IsDead, @IsArchive ,@Wanted, @PhotoUrl)";

        await using var connection = await OpenConnection();
        var id = await connection.QuerySingleAsync<int>(query, model);
        model.IdCriminal = id;
        return id;
    }

    public override async Task<int> Update(PersonCriminal model) {
        const string query =
            "UPDATE dbo.PersonCriminal SET FirstName = @FirstName, LastName = @LastName, NickName = @NickName, Height = @Height, HairColor = @HairColor, EyeColor = @EyeColor, SpecialInfo = @SpecialInfo, Citizenship = @Citizenship, BirthDate = @BirthDate, BirthPlace = @BirthPlace, LastLocation = @LastLocation, Languages = @Languages, CriminalProfession = @CriminalProfession, IsDead = @IsDead, IsArchive = @IsArchive, Wanted = @Wanted, PhotoUrl = @PhotoUrl WHERE IdCriminal = @IdCriminal";

        await using var connection = await OpenConnection();
        return await connection.ExecuteAsync(query, model);
    }

    public async Task Delete(int id) {
        const string query = "DELETE FROM dbo.PersonCriminal WHERE IdCriminal = @IdCriminal";

        await using var connection = await OpenConnection();
        await connection.ExecuteAsync(query, new { IdCriminal = id });
    }

    public record SearchParam<T>(bool Enabled, T Value);

    public async Task<IEnumerable<PersonCriminal>> Search(
        SearchParam<string> name,
        SearchParam<string> lname,
        SearchParam<bool> crimeParticipant,
        SearchParam<bool> wanted,
        SearchParam<string> birthPlace,
        SearchParam<DateTime> birthDate) {
        const string query =
            @"SELECT * FROM dbo.PersonCriminal WHERE 
              (FirstName LIKE @FirstName OR @FirstNameEnabled = 0) AND 
              (LastName LIKE @LastName OR @LastNameEnabled = 0) AND 
              (BirthPlace LIKE @BirthPlace OR @BirthPlaceEnabled = 0) AND 
              (((IdCriminal IN (SELECT IdPersonCriminal FROM dbo.CriminalCaseParticipants)) AND @IsCrimeParticipant = 1)
              OR ((IdCriminal NOT IN (SELECT IdPersonCriminal FROM dbo.CriminalCaseParticipants)) AND @IsCrimeParticipant = 0)
              OR @IsCrimeParticipantEnabled = 0) AND 
              (Wanted = @Wanted OR @IdWantedEnabled = 0) AND
              (BirthDate = Cast(@BirthDate as Date) OR @BirthDateEnabled = 0)";

        await using var connection = await OpenConnection();
        return await connection.QueryAsync<PersonCriminal>(query, new {
            FirstName = $"%{name.Value}%",
            FirstNameEnabled = name.Enabled ? 1 : 0,
            LastName = $"%{lname.Value}%",
            LastNameEnabled = lname.Enabled ? 1 : 0,
            IsCrimeParticipant = crimeParticipant.Value,
            IsCrimeParticipantEnabled = crimeParticipant.Enabled ? 1 : 0,
            Wanted = wanted.Value,
            IdWantedEnabled = wanted.Enabled ? 1 : 0,
            BirthPlace = $"%{birthPlace.Value}%",
            BirthPlaceEnabled = birthPlace.Enabled ? 1 : 0,
            BirthDate = birthDate.Value,
            BirthDateEnabled = birthDate.Enabled ? 1 : 0
        });
    }
}
