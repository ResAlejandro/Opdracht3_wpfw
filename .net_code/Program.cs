using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Opdracht3_wpfw.Data;
using Opdracht3_wpfw.Models;
using Opdracht3_wpfw.Policy;
using Opdracht3_wpfw.Services;



var builder = WebApplication.CreateBuilder(args);


// in de testomgeving draait alles over http en zonder HTTPS.
// Daar staan Secure-cookies en CSRF-controle uit, anders zouden de tests falen.
var isTesting = builder.Environment.IsEnvironment("Testing");

// Secure = de cookie wordt alleen over HTTPS verstuurd (in tests: zoals het verzoek)
var securePolicy = isTesting ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;

//  CSRF-controle staat standaard aan. Alleen in Testing of via de schakelaar
// Security:ValidateAntiforgery = false (bijv. lokaal voor Swagger) gaat hij uit.
var validateCsrf = !isTesting && builder.Configuration.GetValue("Security:ValidateAntiforgery", true);


builder.Services.AddControllers(options =>
{
    // Dit filter eist bij elke POST, PUT en DELETE een geldig CSRF-token in de header.
    // GET-verzoeken worden niet gecontroleerd.
    if (validateCsrf)
        options.Filters.Add<CsrfValidationFilter>();
});


builder.Services.AddSwaggerGen();


// Stelt in hoe het CSRF-token werkt. React stuurt het mee in de header X-CSRF-TOKEN,
// en de bijbehorende antiforgery-cookie is HttpOnly, SameSite=Lax en Secure.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = securePolicy;
});


builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogPostService, BlogPostService>();


builder.Services.AddDbContext<AppDatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddIdentity<User, IdentityRole>()
    .AddEntityFrameworkStores<AppDatabaseContext>();


// Krijg nu een 401/403 error inplaats van een not found
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    // Lax = de browser stuurt de cookie niet mee bij POST/PUT/DELETE vanaf een andere site
    options.Cookie.SameSite = SameSiteMode.Lax;
    // de Identity-cookie wordt alleen over HTTPS verstuurd
    options.Cookie.SecurePolicy = securePolicy;
    options.Events.OnRedirectToLogin = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});


// policies registreren (CanRead, CanWrite, ManageUsers)
builder.Services.AddAppAuthorization();


var app = builder.Build();
// database migreren als de app start (optioneel)
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDatabaseContext>().Database.Migrate();
}


// rollen aanmaken als ze nog niet bestaan (zonder Testing-check)
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in Roles.All)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProductsManagement API V1");
    });

    // Alleen lokaal doorsturen naar https. In de container luistert de API alleen op http (8080)
    // en doet de Azure-ingress de HTTPS-afhandeling al.
    app.UseHttpsRedirection();
}


app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();


app.Run();


public partial class Program { }