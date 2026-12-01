using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Opdracht3_wpfw.Models;
using Opdracht3_wpfw.Policy;
using System.Net;
using System.Net.Http.Json;

namespace Opdracht4_wpfw_tests;

public class AuthTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory = new();
    public void Dispose() => _factory.Dispose();

    private record MeResult(string Username, string[] Roles);

    [Fact]
    public async Task Register_ValidUser_ReturnsOk_StoresHashedPassword_AndAssignsGastRole()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();
        var request = new { Username = "nieuwe_gebruiker", Password = CustomWebApplicationFactory.TestPassword };

        // Act
        var response = await client.PostAsJsonAsync("api/Auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Gebruiker aangemaakt", await response.Content.ReadAsStringAsync());

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var user = await userManager.FindByNameAsync("nieuwe_gebruiker");
        Assert.NotNull(user);
        Assert.NotEqual(request.Password, user!.PasswordHash);                       // wachtwoord is gehasht
        Assert.Equal(new[] { Roles.Gast }, await userManager.GetRolesAsync(user));   // nooit Editor/Admin
    }

    [Fact]
    public async Task Register_DuplicateUsername_ReturnsBadRequest()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();
        var request = new { Username = "dubbel", Password = CustomWebApplicationFactory.TestPassword };
        await client.PostAsJsonAsync("api/Auth/register", request);

        // Act
        var response = await client.PostAsJsonAsync("api/Auth/register", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("DuplicateUserName", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Register_WeakPassword_ReturnsBadRequest_AndUserIsNotCreated()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.PostAsJsonAsync("api/Auth/register",
            new { Username = "zwak", Password = "abc" });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Password", await response.Content.ReadAsStringAsync());

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        Assert.Null(await userManager.FindByNameAsync("zwak"));
    }

    [Fact]
    public async Task Register_MissingPassword_ReturnsBadRequest()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.PostAsJsonAsync("api/Auth/register", new { Username = "geenwachtwoord" });

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOk_AndSetsCookie()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();
        var credentials = new { Username = "inlogger", Password = CustomWebApplicationFactory.TestPassword };
        await client.PostAsJsonAsync("api/Auth/register", credentials);

        // Act
        var response = await client.PostAsJsonAsync("api/Auth/login", credentials);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Ingelogd", await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.TryGetValues("Set-Cookie", out var cookies));
        Assert.NotEmpty(cookies!);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();
        await client.PostAsJsonAsync("api/Auth/register",
            new { Username = "fout", Password = CustomWebApplicationFactory.TestPassword });

        // Act
        var response = await client.PostAsJsonAsync("api/Auth/login",
            new { Username = "fout", Password = "Verkeerd123!" });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Ongeldige gebruikersnaam of wachtwoord", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Login_UnknownUser_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.PostAsJsonAsync("api/Auth/login",
            new { Username = "bestaatniet", Password = CustomWebApplicationFactory.TestPassword });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithoutLogin_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.GetAsync("api/Auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_AfterRegisterAndLogin_ReturnsUsernameAndGastRole()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();
        var credentials = new { Username = "ikzelf", Password = CustomWebApplicationFactory.TestPassword };
        await client.PostAsJsonAsync("api/Auth/register", credentials);
        await client.PostAsJsonAsync("api/Auth/login", credentials);

        // Act
        var response = await client.GetAsync("api/Auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var me = await response.Content.ReadFromJsonAsync<MeResult>();
        Assert.Equal("ikzelf", me!.Username);
        Assert.Equal(new[] { Roles.Gast }, me.Roles);
    }

    [Fact]
    public async Task Logout_AfterLogin_MeIsNoLongerAccessible()
    {
        // Arrange
        var client = await _factory.CreateClientForRoleAsync(Roles.Gast);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("api/Auth/me")).StatusCode);

        // Act
        var logout = await client.PostAsync("api/Auth/logout", null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("api/Auth/me")).StatusCode);
    }
}