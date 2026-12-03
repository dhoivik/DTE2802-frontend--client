# Bruktbørsen API

REST-API for en markedsplass for brukte ting. Brukere kan legge ut annonser, gi og akseptere bud og lagre favoritter. Analysemodulen bruker historiske salg til å foreslå pris, avdekke avvikende priser og vise statistikk per kategori.

Laget med ASP.NET Core Web API (.NET 10), EF Core med SQLite og ASP.NET Core Identity.

## Kom i gang

**Krav:** .NET 10 SDK

1. Gå til API-prosjektet:
   ```bash
   cd Bruktborsen.Api
   ```
2. Start API-et:
   ```bash
   dotnet run
   ```
   Databasen (`bruktborsen.db`) opprettes, migreres og fylles med testdata automatisk ved første oppstart.
3. Åpne dokumentasjonen i nettleseren: http://localhost:5242/scalar

**Logg inn:** Kall `POST /api/auth/login` med e-post og passord fra tabellen under. Bruk `accessToken` fra svaret som `Authorization: Bearer <token>`.

**Kjør testene** (fra rotmappen):
```bash
dotnet test
```

**Nullstill databasen:** Slett `bruktborsen.db` og start API-et på nytt.

**Blazor-klienten:** Legg inn klientens adresse under `Cors:AllowedOrigins` i `appsettings.json`.

## Testbrukere

| E-post          | Passord     | Rolle |
|-----------------|-------------|-------|
| admin@brukt.no  | Passord1! | Admin |
| ola@brukt.no    | Passord1! | User  |
| kari@brukt.no   | Passord1! | User  |
| per@brukt.no    | Passord1! | User  |

Databasen migreres og seedes automatisk ved oppstart.

## Tillegg i del 2

API-et følger spesifikasjonen fra del 1. I del 2 er det lagt til to endepunkter. Ingen eksisterende ruter eller svar er endret.

| Metode | Rute | Tilgang | Beskrivelse |
|--------|------|---------|-------------|
| PUT | `/api/auth/me` | Innlogget | Setter navnet på innlogget bruker. Body: `{ "fullName": "..." }` (påkrevd, maks 100 tegn). Svar: samme som `GET /api/auth/me`. |
| GET | `/api/offers/received` | Innlogget | Alle bud på annonsene til innlogget bruker, nyeste først. Svar: `OfferDto[]`. |

**Hvorfor:**
- `register` kommer fra `MapIdentityApi` og tar bare e-post og passord, så nye brukere fikk tomt navn. Klienten kaller `PUT /api/auth/me` rett etter registrering.
- En selger måtte tidligere hente budene med ett kall per annonse. `GET /api/offers/received` gir dem samlet.
