# Opdracht 5: React gekoppeld aan de ASP.NET Core API

Een portfolio-applicatie met projecten en blogposts. De React-frontend (Vite) haalt alle gegevens op uit de eigen ASP.NET Core Web API, die ze opslaat in SQL Server. Aanmelden gebeurt met ASP.NET Core Identity (cookie).

- .NET versie: 10
- API-stijl: controllers
- Frontend: React + Vite (JavaScript), React Router, Tailwind CSS v4

## Inhoud

1. [Mappenstructuur](#mappenstructuur)
2. [Vereisten](#vereisten)
3. [SQL Server configureren](#sql-server-configureren)
4. [Database aanmaken (migraties)](#database-aanmaken-migraties)
5. [De API starten](#de-api-starten)
6. [De React-app starten](#de-react-app-starten)
7. [Hoe de lokale koppeling werkt](#hoe-de-lokale-koppeling-werkt)
8. [Rollen en testaccounts](#rollen-en-testaccounts)
9. [Tests en build](#tests-en-build)
10. [Cookie- en CSRF-aandachtspunten voor deployment](#cookie--en-csrf-aandachtspunten-voor-deployment)
11. [Veelvoorkomende problemen](#veelvoorkomende-problemen)

## Mappenstructuur

```
.net_code/
  Opdracht3_wpfw/          ASP.NET Core Web API (controllers, services, EF Core, Identity)
  Opdracht4_wpfw_tests/    xUnit-tests voor de API
frontend/                  React-app (Vite)
  src/api/                 API-aanroepen (client.js, auth.js, projects.js, blogPosts.js)
  src/auth/                AuthContext (ingelogde gebruiker en rol)
  src/components/          herbruikbare componenten (formulieren, kaarten)
  src/pages/               pagina's (lijsten, details, inloggen, registreren)
docs/                      schema's (draw.io) en screenshots
```

## Vereisten

- .NET 10 SDK
- Node.js (LTS) en npm
- SQL Server of LocalDB
- `dotnet-ef` voor migraties vanaf de commandline: `dotnet tool install --global dotnet-ef`

## SQL Server configureren

Open `.net_code/Opdracht3_wpfw/appsettings.json` en pas de connectionstring `DefaultConnection` aan.

**LocalDB:**

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=opdracht3_wpfw;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Gebruik je een andere SQL Server, pas dan `Server=` aan. Zet nooit een wachtwoord in een bestand dat je commit.

## Database aanmaken (migraties)

Voer uit in de projectmap van de API (waar de `.csproj` staat):

```bash
dotnet ef database update
```

In de Package Manager Console van Visual Studio kan dat ook met `Update-Database`.

Dit maakt de database `opdracht3_wpfw` met de tabellen voor projecten, blogposts en Identity (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, ...). De drie rollen `Gast`, `Editor` en `Admin` worden bij het opstarten van de API automatisch aangemaakt (zie `Program.cs`).

## De API starten

```bash
cd .net_code/Opdracht3_wpfw
dotnet run --launch-profile https
```

De API luistert dan op:

- `https://localhost:7282` (Swagger: `https://localhost:7282/swagger`)
- `http://localhost:5036`

> **Gebruik `--launch-profile https`.** Een gewone `dotnet run` start het eerste profiel uit `launchSettings.json`, en dat is `http` (alleen poort 5036). De Vite-proxy verwijst naar `https://localhost:7282`. Zonder `--launch-profile https` luistert daar niets, en geven alle API-aanroepen vanuit React een proxyfout of `ERR_CONNECTION_REFUSED`.

Eenmalig, als de browser het ontwikkelcertificaat niet vertrouwt:

```bash
dotnet dev-certs https --trust
```

## De React-app starten

```bash
cd frontend
npm install
npm run dev
```

De app draait op `http://localhost:5321` (vaste poort, `strictPort: true`). Start de API eerst, anders krijgt React geen gegevens.

## Hoe de lokale koppeling werkt

React roept de API nooit rechtstreeks aan op poort 7282. Alle aanroepen gaan naar hetzelfde adres als de pagina zelf, met het pad `/api/...`. De Vite-proxy (`frontend/vite.config.js`) stuurt dat door:

```js
server: {
  port: 5321,
  strictPort: true,
  proxy: {
    "/api": {
      target: "https://localhost:7282",
      changeOrigin: true,
      secure: false, // ontwikkelcertificaat
    },
  },
}
```

```
Browser (localhost:5321)  --/api/...-->  Vite-proxy  --->  API (https://localhost:7282)  --->  SQL Server
```

Voordelen:

- De browser praat alleen met `localhost:5321`, dus het is **same-origin**. Er is geen CORS nodig en de Identity-cookie wordt gewoon meegestuurd.
- Alle `fetch`-aanroepen staan in `src/api/client.js` (`credentials: "include"`). Pagina's roepen alleen functies uit `src/api/` aan.
- Er staan geen wachtwoorden of sleutels in de frontend en er wordt niets in `localStorage` bewaard. De ingelogde gebruiker komt na een paginaverversing uit `GET /api/Auth/me`.

### Overzicht van de API-routes

| Methode | Route | Wie mag het |
|---|---|---|
| GET | `/api/Project/GetAll`, `/api/Project/Get/{id}` | iedereen |
| POST / PUT / DELETE | `/api/Project/Add`, `Update/{id}`, `Delete/{id}` | Editor of Admin |
| GET | `/api/BlogPost/GetAll`, `/api/BlogPost/Get/{id}` | iedereen |
| POST / PUT / DELETE | `/api/BlogPost/Add`, `Update/{id}`, `Delete/{id}` | Editor of Admin |
| POST | `/api/Auth/register`, `/api/Auth/login` | iedereen |
| GET | `/api/Auth/me` | ingelogd |
| POST | `/api/Auth/logout` | ingelogd |
| PUT | `/api/Users/{username}/edit-role` | Admin |

Zonder login geeft een beveiligde route **401**. Met een ingelogde Gast geeft die **403**. In React zijn de formulier- en verwijderknoppen alleen zichtbaar voor Editor en Admin, maar de echte controle gebeurt in de API.

## Rollen en testaccounts

Er zijn drie rollen: `Gast`, `Editor`, `Admin`.

1. **Gast:** registreer een account via de pagina *Registreren* (of `POST /api/Auth/register`). Nieuwe gebruikers krijgen automatisch de rol Gast.
2. **Editor of Admin:** de rol wordt handmatig toegekend. Registreer eerst het account en voer dan dit script uit op de database `opdracht3_wpfw`:

```sql
INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT u.Id, r.Id
FROM AspNetUsers u, AspNetRoles r
WHERE u.UserName = 'Admin' AND r.Name = 'Admin';
```

Vervang `'Admin'` (gebruikersnaam) en `'Admin'` (rolnaam) door `'Editor'` voor een editor. Een bestaande Admin kan ook rollen wijzigen via `PUT /api/Users/{username}/edit-role` (Swagger).

3. **Na een rolwijziging moet de gebruiker opnieuw inloggen.** De rol zit in de cookie en wordt pas bij een nieuwe login vernieuwd.

Testaccounts voor de screenshots: [gebruikersnaam Gast], [gebruikersnaam Editor], [gebruikersnaam Admin]. De wachtwoorden staan bewust niet in de repository.

## Tests en build

### Backendtests

```bash
dotnet test
```

De HTTP-tests gebruiken `WebApplicationFactory` met een SQLite in-memory database. Ze raken de echte SQL Server dus niet aan.

Resultaat:

```
[plak hier de uitvoer van dotnet test, bijvoorbeeld "Passed! - Failed: 0, Passed: 63, Skipped: 0, Total: 63"]
```
### Frontend-build

```bash
cd frontend
npm run build
```

Resultaat:

```
> frontend@0.0.0 build
> vite build

vite v8.4.1 building client environment for production...
✓ 38 modules transformed.
computing gzip size...
dist/index.html                   0.45 kB │ gzip:  0.29 kB
dist/assets/index-CxD5g2G-.css   19.41 kB │ gzip:  4.44 kB
dist/assets/index-CJPUJ1j7.js   277.71 kB │ gzip: 86.20 kB

✓ built in 427ms
```

## Cookie- en CSRF-aandachtspunten voor deployment

Lokaal is alles same-origin dankzij de proxy. In productie moet dat bewust worden geregeld.

- **Cookie-instellingen.** De Identity-cookie `.AspNetCore.Identity.Application` is `HttpOnly` (JavaScript kan hem niet lezen, dus ook niet stelen via XSS), `Secure` (alleen over HTTPS) en `SameSite=Lax`. In productie is HTTPS verplicht, anders wordt een `Secure`-cookie niet verstuurd.
- **Eén site of twee sites.** Staan frontend en API op dezelfde site (bijvoorbeeld via een reverse proxy die `/api` doorstuurt, zoals de Vite-proxy lokaal), dan werkt `SameSite=Lax` en is CORS niet nodig. Staan ze op verschillende sites, dan moet de cookie `SameSite=None; Secure` worden, en moet de API CORS toestaan met een **vaste herkomst** (geen `*`) en `AllowCredentials()`. Op de frontend blijft `credentials: "include"` nodig.
- **CSRF.** Omdat de browser de cookie automatisch meestuurt, kan een andere site de gebruiker proberen een schrijfactie te laten uitvoeren. Maatregelen: `SameSite` (Lax blokkeert cross-site POST/PUT/DELETE met cookie), JSON als `Content-Type` (een gewoon HTML-formulier kan dat niet versturen) en eventueel anti-forgery-tokens van ASP.NET Core. [Beschrijf hier wat jij hebt gedaan of bewust niet hebt gedaan.]
- **Geen geheimen in de frontend.** De frontend bewaart geen tokens of wachtwoorden in `localStorage` of `sessionStorage`. De sessie bestaat alleen als HttpOnly-cookie.
- **Rolcontrole in de API.** Het verbergen van knoppen in React is alleen UI. De API controleert zelf met `[Authorize(Policy = AppPolicies.CanWrite)]` (Editor of Admin).
- **Verloop.** Een verlopen cookie geeft 401. React toont dan een duidelijke melding en de gebruiker moet opnieuw inloggen.
- **Connectionstring en configuratie.** In productie komen connectionstrings uit omgevingsvariabelen of een secret store, niet uit `appsettings.json` in de repository.

## Veelvoorkomende problemen

| Melding | Oorzaak en oplossing |
|---|---|
| `ERR_CONNECTION_REFUSED` of proxyfout bij `/api/...` | API draait niet, of is gestart met `dotnet run` zonder `--launch-profile https`. Start met `dotnet run --launch-profile https`. |
| Poort 5321 is bezet | `strictPort: true` start Vite niet op een andere poort. Sluit het andere proces. |
| `Invalid object name 'Projects'` | De migraties zijn nog niet toegepast op deze database. Voer `dotnet ef database update` uit. |
| `dotnet ef` gebruikt de verkeerde database | `dotnet ef` pakt standaard de Production-instellingen. Zet in PowerShell `$env:ASPNETCORE_ENVIRONMENT="Development"` of gebruik `--connection`. |
| 403 terwijl ik Editor of Admin ben | De rol is pas na opnieuw inloggen actief. |
| Certificaatwaarschuwing in de browser | `dotnet dev-certs https --trust`. |