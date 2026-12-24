using Maza.Application.Auth;
using Maza.Domain.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;
using Xunit;

namespace Maza.Tests;

// Spins up real Postgres+PostGIS and Redis containers and runs the app's own EF Core
// migrations + DataSeeder against them, so tests exercise the same code path as production
// rather than an in-memory provider that would silently skip PostGIS-specific behavior.
public class MazaApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgis/postgis:16-3.4")
        .WithDatabase("maza")
        .WithUsername("maza")
        .WithPassword("maza")
        .Build();

    private readonly RedisContainer _redis = new RedisBuilder()
        .WithImage("redis:7-alpine")
        .Build();

    public string PostgresConnectionString => _postgres.GetConnectionString();
    public string RedisConnectionString => _redis.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await _redis.StartAsync();
    }

    public new async Task DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await _redis.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        // UseSetting, not ConfigureAppConfiguration: with minimal hosting, Program.cs reads the
        // connection strings while the services are being registered (AddInfrastructure), and
        // values added through ConfigureAppConfiguration only arrive later, at builder.Build().
        // Settings passed here are visible from the very start, so the app talks to the test
        // containers instead of the localhost:5433 database from appsettings.json.
        builder.UseSetting("ConnectionStrings:Default", _postgres.GetConnectionString());
        builder.UseSetting("ConnectionStrings:Redis", _redis.GetConnectionString());
    }

    public string IssueAccessToken(Guid userId, params string[] roles)
    {
        using var scope = Services.CreateScope();
        var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();
        var user = new User { Id = userId, Locale = "ru" };
        return tokenService.CreateAccessToken(user, roles).Token;
    }

    public HttpClient CreateAuthenticatedClient(Guid userId, params string[] roles)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", IssueAccessToken(userId, roles));
        return client;
    }

    public IServiceScope CreateDbScope() => Services.CreateScope();
}
