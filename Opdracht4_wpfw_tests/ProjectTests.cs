using Opdracht3_wpfw.Policy;
using System.Net;
using System.Net.Http.Json;

namespace Opdracht4_wpfw_tests;

public class ProjectTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory = new();
    public void Dispose() => _factory.Dispose();

    private static readonly DateTime TestDate = new(2024, 3, 10);

    private record ProjectResult(
        int Id, string Title, string Description,
        string Category, string GitHubUrl, DateTime Date);

    // Body voor POST (CreateProjectRequest)
    private static object CreateBody(
        string title = "Project", string description = "Omschrijving",
        string category = "Web", string gitHubUrl = "https://github.com/test/repo") =>
        new { Title = title, Description = description, Category = category, GitHubUrl = gitHubUrl, Date = TestDate };

    // Body voor PUT (UpdateProjectRequest bevat ook een Id)
    private static object UpdateBody(
        int id, string title = "Project", string description = "Omschrijving",
        string category = "Web", string gitHubUrl = "https://github.com/test/repo") =>
        new { Id = id, Title = title, Description = description, Category = category, GitHubUrl = gitHubUrl, Date = TestDate };

    private static async Task<ProjectResult> CreateProjectAsync(
        HttpClient editor, string title = "Project", string description = "Omschrijving")
    {
        var response = await editor.PostAsJsonAsync("api/Project/Add", CreateBody(title, description));
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Aanmaken mislukt: {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<ProjectResult>())!;
    }

    // ---------- 1. GET GetAll ----------

    [Fact]
    public async Task GetAll_AsGast_ReturnsAllExistingProjects()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        await CreateProjectAsync(editor, "Alpha", "A");
        await CreateProjectAsync(editor, "Beta", "B");
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.GetAsync("api/Project/GetAll");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var projects = await response.Content.ReadFromJsonAsync<List<ProjectResult>>();
        Assert.Equal(2, projects!.Count);
        Assert.Contains(projects, p => p.Title == "Alpha" && p.Description == "A");
        Assert.Contains(projects, p => p.Title == "Beta" && p.Description == "B");
    }

    [Fact]
    public async Task GetAll_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.GetAsync("api/Project/GetAll");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- 2. GET Get/{id} ----------

    [Fact]
    public async Task Get_ExistingId_ReturnsThatProject()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreateProjectAsync(editor, "Zoekmij", "Details");
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.GetAsync($"api/Project/Get/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var project = await response.Content.ReadFromJsonAsync<ProjectResult>();
        Assert.Equal(created.Id, project!.Id);
        Assert.Equal("Zoekmij", project.Title);
        Assert.Equal("Details", project.Description);
        Assert.Equal("Web", project.Category);
        Assert.Equal("https://github.com/test/repo", project.GitHubUrl);
        Assert.Equal(TestDate, project.Date);
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNotFound()
    {
        // Arrange
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.GetAsync("api/Project/Get/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("niet gevonden", await response.Content.ReadAsStringAsync());
    }

    // ---------- 3. POST Add ----------

    [Theory]
    [InlineData(Roles.Editor)]
    [InlineData(Roles.Admin)]
    public async Task Add_AsEditorOrAdmin_ReturnsCreated_AndProjectIsStored(string role)
    {
        // Arrange
        var client = await _factory.CreateClientForRoleAsync(role);

        // Act
        var response = await client.PostAsJsonAsync("api/Project/Add",
            CreateBody("Nieuw", "Nieuwe omschrijving", "Mobiel", "https://github.com/test/nieuw"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var created = await response.Content.ReadFromJsonAsync<ProjectResult>();
        Assert.True(created!.Id > 0);
        Assert.Equal("Nieuw", created.Title);
        Assert.Equal("Nieuwe omschrijving", created.Description);
        Assert.Equal("Mobiel", created.Category);
        Assert.Equal("https://github.com/test/nieuw", created.GitHubUrl);

        // effect: het project is daadwerkelijk opvraagbaar
        var fetched = await client.GetFromJsonAsync<ProjectResult>($"api/Project/Get/{created.Id}");
        Assert.Equal("Nieuw", fetched!.Title);
        Assert.Equal("Mobiel", fetched.Category);
        Assert.Equal(TestDate, fetched.Date);
    }

    [Fact]
    public async Task Add_AsGast_ReturnsForbidden_AndNothingIsStored()
    {
        // Arrange
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.PostAsJsonAsync("api/Project/Add", CreateBody("Mag niet"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var all = await gast.GetFromJsonAsync<List<ProjectResult>>("api/Project/GetAll");
        Assert.Empty(all!);
    }

    [Fact]
    public async Task Add_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.PostAsJsonAsync("api/Project/Add", CreateBody("x"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Add_EmptyFields_ReturnsBadRequest_AndNothingIsStored()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);

        // Act
        var response = await editor.PostAsJsonAsync("api/Project/Add", CreateBody("", "", "", ""));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Title", body);
        Assert.Contains("Description", body);
        var all = await editor.GetFromJsonAsync<List<ProjectResult>>("api/Project/GetAll");
        Assert.Empty(all!);
    }

    [Fact]
    public async Task Add_TitleLongerThan200Characters_ReturnsBadRequest()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);

        // Act
        var response = await editor.PostAsJsonAsync("api/Project/Add", CreateBody(new string('a', 201)));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Title", await response.Content.ReadAsStringAsync());
    }

    // ---------- 4. PUT Update/{id} ----------

    [Theory]
    [InlineData(Roles.Editor)]
    [InlineData(Roles.Admin)]
    public async Task Update_AsEditorOrAdmin_ReturnsNoContent_AndDataIsChanged(string role)
    {
        // Arrange
        var client = await _factory.CreateClientForRoleAsync(role);
        var created = await CreateProjectAsync(client, "Oud", "Oude omschrijving");

        // Act
        var response = await client.PutAsJsonAsync($"api/Project/Update/{created.Id}",
            UpdateBody(created.Id, "Nieuw", "Nieuwe omschrijving", "Desktop", "https://github.com/test/gewijzigd"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var fetched = await client.GetFromJsonAsync<ProjectResult>($"api/Project/Get/{created.Id}");
        Assert.Equal("Nieuw", fetched!.Title);
        Assert.Equal("Nieuwe omschrijving", fetched.Description);
        Assert.Equal("Desktop", fetched.Category);
        Assert.Equal("https://github.com/test/gewijzigd", fetched.GitHubUrl);
    }

    [Fact]
    public async Task Update_AsGast_ReturnsForbidden_AndDataIsUnchanged()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreateProjectAsync(editor, "Origineel", "Blijft");
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.PutAsJsonAsync($"api/Project/Update/{created.Id}",
            UpdateBody(created.Id, "Gehackt", "Gehackt"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var fetched = await editor.GetFromJsonAsync<ProjectResult>($"api/Project/Get/{created.Id}");
        Assert.Equal("Origineel", fetched!.Title);
        Assert.Equal("Blijft", fetched.Description);
    }

    [Fact]
    public async Task Update_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.PutAsJsonAsync("api/Project/Update/1", UpdateBody(1, "x", "y"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);

        // Act
        var response = await editor.PutAsJsonAsync("api/Project/Update/99999", UpdateBody(99999, "x", "y"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("niet gevonden", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Update_InvalidInput_ReturnsBadRequest_AndDataIsUnchanged()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreateProjectAsync(editor, "Origineel", "Omschrijving");

        // Act
        var response = await editor.PutAsJsonAsync($"api/Project/Update/{created.Id}",
            UpdateBody(created.Id, "", "", "", ""));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var fetched = await editor.GetFromJsonAsync<ProjectResult>($"api/Project/Get/{created.Id}");
        Assert.Equal("Origineel", fetched!.Title);
        Assert.Equal("Omschrijving", fetched.Description);
    }

    // ---------- 5. DELETE Delete/{id} ----------

    [Theory]
    [InlineData(Roles.Editor)]
    [InlineData(Roles.Admin)]
    public async Task Delete_AsEditorOrAdmin_ReturnsNoContent_AndProjectIsRemoved(string role)
    {
        // Arrange
        var client = await _factory.CreateClientForRoleAsync(role);
        var created = await CreateProjectAsync(client);

        // Act
        var response = await client.DeleteAsync($"api/Project/Delete/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/Project/Get/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_AsGast_ReturnsForbidden_AndProjectStillExists()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreateProjectAsync(editor);
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.DeleteAsync($"api/Project/Delete/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await editor.GetAsync($"api/Project/Get/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.DeleteAsync("api/Project/Delete/1");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);

        // Act
        var response = await editor.DeleteAsync("api/Project/Delete/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}