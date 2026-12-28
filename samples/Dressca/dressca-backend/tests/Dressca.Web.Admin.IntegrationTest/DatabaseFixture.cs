using Maris.Data.Testing.Xunit;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

[assembly: AssemblyFixture(typeof(Dressca.Web.Admin.IntegrationTest.DatabaseFixture))]

namespace Dressca.Web.Admin.IntegrationTest;

public class DatabaseFixture
{
    public DatabaseFixture()
    {
        // テスト対象のアプリケーションと同じ接続先に SQL を実行するため、
        // IntegrationTestWebApplicationFactory で構成した DbContext のオプションから接続文字列を取得する。
        using var factory = new IntegrationTestWebApplicationFactory<Program>();
        using var scope = factory.Services.CreateScope();
        var options = scope.ServiceProvider.GetRequiredService<DbContextOptions>();
        var connectionString = RelationalOptionsExtension.Extract(options).ConnectionString
            ?? throw new InvalidOperationException("DresscaDbContext の接続文字列が取得できません。");

        ExecuteSqlSettings.AddDefaultDatabase(() => new SqlConnection(connectionString));
    }
}
