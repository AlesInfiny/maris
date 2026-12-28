using Maris.Data.Testing.Xunit;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

[assembly: AssemblyFixture(typeof(Dressca.Web.Admin.IntegrationTest.DatabaseFixture))]

namespace Dressca.Web.Admin.IntegrationTest;

public class DatabaseFixture
{
    public DatabaseFixture()
    {
        var env = Environment.GetEnvironmentVariable("TEST_ENVIRONMENT") ?? Environments.Development;
        var settingsFileName = $"appsettings.{env}.json";

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(settingsFileName, optional: false)
            .Build();

        var connectionString = config.GetConnectionString("DresscaDbContext")
            ?? throw new InvalidOperationException($"{settingsFileName} に接続文字列 'DresscaDbContext' が設定されていません。");

        ExecuteSqlSettings.AddDefaultDatabase(() => new SqlConnection(connectionString));
    }
}
