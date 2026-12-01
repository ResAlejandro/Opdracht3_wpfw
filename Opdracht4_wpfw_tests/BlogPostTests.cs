using Opdracht3_wpfw.Policy;
using System.Net;
using System.Net.Http.Json;

namespace Opdracht4_wpfw_tests;

public class BlogPostTests : IDisposable
{
    private readonly CustomWebApplicationFactory _factory = new();
    public void Dispose() => _factory.Dispose();

    private static readonly DateTime TestDate = new(2024, 1, 15);

    private record BlogPostResult(int Id, string Title, string Text, DateTime PublicationDate);

    private static object NewBody(string title = "Titel", string text = "Inhoud") =>
        new { Title = title, Text = text, PublicationDate = TestDate };

    private static async Task<BlogPostResult> CreatePostAsync(HttpClient editor, string title = "Titel", string text = "Inhoud")
    {
        var response = await editor.PostAsJsonAsync("api/BlogPost/Add", NewBody(title, text));
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Aanmaken mislukt: {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<BlogPostResult>())!;
    }

    // ---------- 1. GET GetAll ----------

    [Fact]
    public async Task GetAll_AsGast_ReturnsAllExistingPosts()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        await CreatePostAsync(editor, "Eerste", "A");
        await CreatePostAsync(editor, "Tweede", "B");
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.GetAsync("api/BlogPost/GetAll");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var posts = await response.Content.ReadFromJsonAsync<List<BlogPostResult>>();
        Assert.Equal(2, posts!.Count);
        Assert.Contains(posts, p => p.Title == "Eerste" && p.Text == "A");
        Assert.Contains(posts, p => p.Title == "Tweede" && p.Text == "B");
    }

    [Fact]
    public async Task GetAll_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.GetAsync("api/BlogPost/GetAll");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- 2. GET Get/{id} ----------

    [Fact]
    public async Task Get_ExistingId_ReturnsThatPost()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreatePostAsync(editor, "Mijn titel", "Mijn inhoud");
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.GetAsync($"api/BlogPost/Get/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var post = await response.Content.ReadFromJsonAsync<BlogPostResult>();
        Assert.Equal(created.Id, post!.Id);
        Assert.Equal("Mijn titel", post.Title);
        Assert.Equal("Mijn inhoud", post.Text);
        Assert.Equal(TestDate, post.PublicationDate);
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNotFound()
    {
        // Arrange
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.GetAsync("api/BlogPost/Get/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("niet gevonden", await response.Content.ReadAsStringAsync());
    }

    // ---------- 3. POST Add ----------

    [Theory]
    [InlineData(Roles.Editor)]
    [InlineData(Roles.Admin)]
    public async Task Add_AsEditorOrAdmin_ReturnsCreated_AndPostIsStored(string role)
    {
        // Arrange
        var client = await _factory.CreateClientForRoleAsync(role);

        // Act
        var response = await client.PostAsJsonAsync("api/BlogPost/Add", NewBody("Nieuw", "Nieuwe inhoud"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var created = await response.Content.ReadFromJsonAsync<BlogPostResult>();
        Assert.True(created!.Id > 0);
        Assert.Equal("Nieuw", created.Title);
        Assert.Equal("Nieuwe inhoud", created.Text);

        // effect: het item is daadwerkelijk opvraagbaar
        var fetched = await client.GetFromJsonAsync<BlogPostResult>($"api/BlogPost/Get/{created.Id}");
        Assert.Equal("Nieuw", fetched!.Title);
        Assert.Equal("Nieuwe inhoud", fetched.Text);
        Assert.Equal(TestDate, fetched.PublicationDate);
    }

    [Fact]
    public async Task Add_AsGast_ReturnsForbidden_AndNothingIsStored()
    {
        // Arrange
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.PostAsJsonAsync("api/BlogPost/Add", NewBody("Mag niet", "x"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var all = await gast.GetFromJsonAsync<List<BlogPostResult>>("api/BlogPost/GetAll");
        Assert.Empty(all!);
    }

    [Fact]
    public async Task Add_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.PostAsJsonAsync("api/BlogPost/Add", NewBody("x", "y"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Add_EmptyTitleAndText_ReturnsBadRequest_AndNothingIsStored()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);

        // Act
        var response = await editor.PostAsJsonAsync("api/BlogPost/Add", NewBody("", ""));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Title", body);
        Assert.Contains("Text", body);
        var all = await editor.GetFromJsonAsync<List<BlogPostResult>>("api/BlogPost/GetAll");
        Assert.Empty(all!);
    }

    [Fact]
    public async Task Add_TitleLongerThan200Characters_ReturnsBadRequest()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var tooLongTitle = new string('a', 201);

        // Act
        var response = await editor.PostAsJsonAsync("api/BlogPost/Add", NewBody(tooLongTitle, "Inhoud"));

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
        var created = await CreatePostAsync(client, "Oud", "Oude inhoud");

        // Act
        var response = await client.PutAsJsonAsync($"api/BlogPost/Update/{created.Id}",
            NewBody("Nieuw", "Nieuwe inhoud"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var fetched = await client.GetFromJsonAsync<BlogPostResult>($"api/BlogPost/Get/{created.Id}");
        Assert.Equal("Nieuw", fetched!.Title);
        Assert.Equal("Nieuwe inhoud", fetched.Text);
    }

    [Fact]
    public async Task Update_AsGast_ReturnsForbidden_AndDataIsUnchanged()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreatePostAsync(editor, "Origineel", "Blijft");
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.PutAsJsonAsync($"api/BlogPost/Update/{created.Id}",
            NewBody("Gehackt", "Gehackt"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var fetched = await editor.GetFromJsonAsync<BlogPostResult>($"api/BlogPost/Get/{created.Id}");
        Assert.Equal("Origineel", fetched!.Title);
        Assert.Equal("Blijft", fetched.Text);
    }

    [Fact]
    public async Task Update_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.PutAsJsonAsync("api/BlogPost/Update/1", NewBody("x", "y"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Update_UnknownId_ReturnsNotFound()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);

        // Act
        var response = await editor.PutAsJsonAsync("api/BlogPost/Update/99999", NewBody("x", "y"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("niet gevonden", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Update_InvalidInput_ReturnsBadRequest_AndDataIsUnchanged()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreatePostAsync(editor, "Origineel", "Inhoud");

        // Act
        var response = await editor.PutAsJsonAsync($"api/BlogPost/Update/{created.Id}", NewBody("", ""));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var fetched = await editor.GetFromJsonAsync<BlogPostResult>($"api/BlogPost/Get/{created.Id}");
        Assert.Equal("Origineel", fetched!.Title);
        Assert.Equal("Inhoud", fetched.Text);
    }

    // ---------- 5. DELETE Delete/{id} ----------

    [Theory]
    [InlineData(Roles.Editor)]
    [InlineData(Roles.Admin)]
    public async Task Delete_AsEditorOrAdmin_ReturnsNoContent_AndPostIsRemoved(string role)
    {
        // Arrange
        var client = await _factory.CreateClientForRoleAsync(role);
        var created = await CreatePostAsync(client);

        // Act
        var response = await client.DeleteAsync($"api/BlogPost/Delete/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/BlogPost/Get/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_AsGast_ReturnsForbidden_AndPostStillExists()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);
        var created = await CreatePostAsync(editor);
        var gast = await _factory.CreateClientForRoleAsync(Roles.Gast);

        // Act
        var response = await gast.DeleteAsync($"api/BlogPost/Delete/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await editor.GetAsync($"api/BlogPost/Get/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_Unauthenticated_ReturnsUnauthorized()
    {
        // Arrange
        var client = _factory.CreateAnonymousClient();

        // Act
        var response = await client.DeleteAsync("api/BlogPost/Delete/1");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_ReturnsNotFound()
    {
        // Arrange
        var editor = await _factory.CreateClientForRoleAsync(Roles.Editor);

        // Act
        var response = await editor.DeleteAsync("api/BlogPost/Delete/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}