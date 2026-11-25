using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Opdracht3_wpfw.Data;
using Opdracht3_wpfw.Models;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Opdracht4_wpfw_tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public const string TestPassword = "Wachtwoord123!";

    // In-memory SQLite: elke factory heeft een eigen, volledig geïsoleerde database.
    // De verbinding moet open blijven, anders verdwijnt de database.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public CustomWebApplicationFactory()
    {
        _connection.Open();

        // Schema aanmaken (Identity-tabellen, Projects en BlogPosts)
        var options = new DbContextOptionsBuilder<AppDatabaseContext>()
            .UseSqlite(_connection)
            .Options;
        using var context = new AppDatabaseContext(options);
        context.Database.EnsureCreated();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // 1. De echte SQL Server-configuratie verwijderen
            services.RemoveAll<DbContextOptions<AppDatabaseContext>>();

            // 2. EF Core 9 registreert de optie-configuratie apart. Zoek die op naam,
            //    zodat dit ook op EF Core 8 werkt (daar bestaat het type niet).
            var configDescriptors = services
                .Where(d => d.ServiceType.IsGenericType
                         && d.ServiceType.GetGenericTypeDefinition().Name == "IDbContextOptionsConfiguration`1"
                         && d.ServiceType.GetGenericArguments()[0] == typeof(AppDatabaseContext))
                .ToList();
            foreach (var descriptor in configDescriptors)
                services.Remove(descriptor);

            // 3. Vervangen door SQLite in-memory. Identity, cookies en controllers blijven echt.
            services.AddDbContext<AppDatabaseContext>(o => o.UseSqlite(_connection));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        // Program.cs maakt de rollen niet aan in "Testing", dus dat doen we hier.
        using var scope = host.Services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Gast", "Editor", "Admin" })
        {
            if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
                roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        }
        return host;
    }

    public HttpClient CreateAnonymousClient() =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true   // nodig voor de Identity-cookie
        });

    /// Maakt een gebruiker met de gevraagde rol aan en logt in via de echte login-endpoint.
    public async Task<HttpClient> CreateClientForRoleAsync(string role)
    {
        var username = $"{role.ToLower()}_{Guid.NewGuid():N}";

        using (var scope = Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var create = await userManager.CreateAsync(new User { UserName = username }, TestPassword);
            Assert.True(create.Succeeded, "Testgebruiker kon niet worden aangemaakt");

            var user = await userManager.FindByNameAsync(username);
            await userManager.AddToRoleAsync(user!, role);
        }

        var client = CreateAnonymousClient();
        var login = await client.PostAsJsonAsync("api/Auth/login",
            new { Username = username, Password = TestPassword });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}