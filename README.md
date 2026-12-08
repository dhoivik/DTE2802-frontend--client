# Bruktbørsen – nettside

Porteføljeoppgave del 2 i DTE-2802. En Blazor Web App (.NET 10) som er nettsiden til Bruktbørsen, en markedsplass for brukte ting. All data hentes fra API-et gruppa laget i del 1.

Dokumentasjonen ligger i [`docs/dokumentasjon.md`](docs/dokumentasjon.md).

## Innhold

| Mappe | Innhold |
|---|---|
| `api/` | API-et fra del 1, med to små tillegg (se [`api/README.md`](api/README.md)) |
| `client/Bruktborsen.Web` | Serverprosjektet: statiske og server-interaktive sider, innlogging og videresending til API-et |
| `client/Bruktborsen.Web.Client` | WebAssembly-prosjektet: sider som kjører i nettleseren, DTO-er og API-tjenester |
| `docs/` | Dokumentasjon og skjermbilder |

## Slik kjører du løsningen

Du trenger [.NET 10 SDK](https://dotnet.microsoft.com/download). API-et må startes før nettsiden.

**1. Start API-et** (i ett terminalvindu):

```bash
cd api/Bruktborsen.Api
dotnet run
```

API-et kjører på `http://localhost:5242`. Databasen (`bruktborsen.db`, SQLite) opprettes og fylles med testdata ved første oppstart. Slett fila for å nullstille dataene.

**2. Start nettsiden** (i et annet terminalvindu):

```bash
cd client/Bruktborsen.Web
dotnet run --launch-profile http
```

Åpne `http://localhost:5100`. Med `--launch-profile https` kjører den på `https://localhost:7100`.

| Hva | Adresse |
|---|---|
| Nettsiden | `http://localhost:5100` (eller `https://localhost:7100`) |
| API-et | `http://localhost:5242` |
| API-dokumentasjon (Scalar) | `http://localhost:5242/scalar` |

Adressen til API-et står i `client/Bruktborsen.Web/appsettings.json` under `Api:BaseUrl`.

## Testbrukere

Alle har passordet `Passord1!`.

| E-post | Rolle |
|---|---|
| `admin@brukt.no` | Admin |
| `ola@brukt.no` | Bruker |
| `kari@brukt.no` | Bruker |
| `per@brukt.no` | Bruker |

Du kan også registrere en ny bruker på nettsiden.

## Tester

```bash
dotnet test api/Bruktborsen.Tests
```

## Verdt å vite

- Innloggingen ligger i minnet på Blazor-serveren. Starter du nettsiden på nytt, må du logge inn igjen.
- Nettleseren snakker aldri direkte med API-et. Alle kall går via Blazor-serveren.
