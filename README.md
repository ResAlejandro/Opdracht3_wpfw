# Opdracht3_wpfw

.NET versie = 10

Api stijl = controller

## SQL Server configureren

Open `appsettings.json` en pas de connectionstring `DefaultConnection` aan:

   **LocalDB:**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=opdracht3_wpfw;Trusted_Connection=True;TrustServerCertificate=True"
   }   
   ```

   ## Database aanmaken

Voer in de projectmap (waar de `.csproj` staat) uit:

```
    Update-Database
```

## Applicatie starten

```bash
dotnet run
```
