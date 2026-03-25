using CrimeControl.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic.Logging;
using CrimeControl.Repository;

namespace CrimeControl;

internal static class Program
{
    private const string DefaultConfigurationFile = "appsettings.json";
    private static IConfiguration? _configuration;
    public static IConfiguration Configuration => _configuration ?? throw new InvalidOperationException();

    [STAThread]
    private static void Main()
    {
        var builder = new ConfigurationBuilder()
            .AddJsonFile(DefaultConfigurationFile, optional: true, reloadOnChange: true);
        _configuration = builder.Build();
        PersonCriminalRepository.Initialize(Configuration);
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}