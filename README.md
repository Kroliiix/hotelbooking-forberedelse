# MiniHotel

Et lille fullstack hotelbookingsystem, bygget som læringsprojekt til Hovedforløb 2 (H2).

Projektet udvikles på både **Windows** og **macOS** og er sat op, så man kan lave `git push` på den ene computer og `git pull` på den anden uden manuelle kodeændringer.

## Teknologier og versioner

| Del | Version / værktøj |
| --- | --- |
| .NET SDK | **10.0 (LTS)**, kræves via `global.json` |
| API | ASP.NET Core Web API (controllers) |
| Frontend | Blazor WebAssembly |
| Database | PostgreSQL 17 (kører i Docker) |
| ORM | Entity Framework Core (fra Fase 3) |
| Kommandolinje | `dotnet` CLI, `git`, `docker compose` |

Begge computere skal bruge .NET SDK 10.0. `global.json` kræver mindst `10.0.100` og tillader nyere 10.0-versioner. Hvis du har en anden hovedversion installeret, fejler `dotnet`-kommandoer med en tydelig besked.

## Projektstruktur

```
MiniHotel/
├── MiniHotel.sln
├── global.json              # Fastlåser .NET SDK-version
├── dotnet-tools.json        # Lokale .NET-værktøjer (dotnet-ef tilføjes i Fase 3)
├── docker-compose.yml       # Lokal PostgreSQL
├── .env.example             # Skabelon til lokale indstillinger
├── .gitignore / .gitattributes / .editorconfig
├── MiniHotel.API/           # ASP.NET Core Web API
├── MiniHotel.Client/        # Blazor WebAssembly
└── MiniHotel.Shared/        # DTO'er og kontrakter delt mellem API og Client
```

## 1. Programmer der skal installeres

Det samme på begge computere:

| Program | Windows | macOS |
| --- | --- | --- |
| **.NET SDK 10.0** | `winget install Microsoft.DotNet.SDK.10` | `brew install --cask dotnet-sdk` |
| **Git** | `winget install Git.Git` | `brew install git` |
| **Docker Desktop** | Download fra docker.com | Download fra docker.com (vælg Apple Silicon eller Intel) |
| **Editor** | Visual Studio Code (med C# Dev Kit), Rider eller Visual Studio | Visual Studio Code (med C# Dev Kit) eller Rider |

Hvis `winget` eller `brew` ikke virker, kan .NET SDK hentes direkte fra https://dotnet.microsoft.com/download/dotnet/10.0.

Kontrollér installationen (samme kommandoer på begge systemer):

```bash
dotnet --version     # skal starte med 10.0
git --version
docker --version
docker compose version
```

Brug **ikke** Visual Studio til Mac (den findes ikke længere). Brug VS Code eller Rider på MacBook'en.

## 2. Klon repository

```bash
git clone <URL-TIL-DIT-REPOSITORY> MiniHotel
cd MiniHotel
```

Erstat `<URL-TIL-DIT-REPOSITORY>` med adressen fra GitHub. Windows: kør kommandoerne i PowerShell eller Git Bash. macOS: kør dem i Terminal.

## 3. Første opsætning (én gang pr. computer)

**a) Lav din lokale `.env`-fil**

```bash
cp .env.example .env
```

(`cp` virker også i PowerShell.) Åbn `.env` og vælg en adgangskode til `POSTGRES_PASSWORD`. Filen er ignoreret af Git og bliver aldrig pushet.

**b) Stol på HTTPS-udviklingscertifikatet**

```bash
dotnet dev-certs https --trust
```

På macOS beder systemet om din adgangskode. På Windows vises en bekræftelsesdialog. Uden dette kan browseren vise certifikatadvarsler på `https://localhost`.

**c) User-secrets (fra Fase 3)**

Databaseforbindelsen gemmes i user-secrets og ligger derfor kun på den enkelte computer. Når vi når Fase 3, skal kommandoen køres på **begge** computere (med dit eget password fra `.env`):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=minihotel;Username=minihotel;Password=DIT_PASSWORD" --project MiniHotel.API
```

## 4. Start PostgreSQL

Docker Desktop skal køre først.

```bash
docker compose up -d        # start databasen i baggrunden
docker compose ps           # tjek status (skal vise "healthy")
docker compose logs postgres
docker compose down         # stop databasen (data bevares)
docker compose down -v      # stop og SLET alle data (nulstil databasen)
```

## 5. Gendan NuGet-pakker og værktøjer

```bash
dotnet restore
dotnet tool restore
```

`dotnet build` og `dotnet run` kører `dotnet restore` automatisk, så kommandoen er mest nyttig til at tjekke, at alt kan hentes.

## 6. EF Core migrations (fra Fase 3)

Migrations ligger i `MiniHotel.API/Migrations/` og **committes til Git**. De beskriver databasens opbygning, så den kan genskabes ens på begge computere.

```bash
dotnet tool restore
dotnet ef database update --project MiniHotel.API
```

Ny migration efter en modelændring (kun på den computer, hvor du ændrer modellen; commit og push derefter):

```bash
dotnet ef migrations add NavnPaaMigration --project MiniHotel.API
```

Vigtigt: Git overfører **koden og migrations, ikke selve databasens indhold**. Seed-data i koden følger med; data, du selv har oprettet, gør ikke.

## 7. Start API og Blazor

Brug to terminaler fra mappen med `MiniHotel.sln`.

**Terminal 1: API**

```bash
dotnet run --project MiniHotel.API --launch-profile https
```

| Adresse | Formål |
| --- | --- |
| https://localhost:7100/api/health | Tjek at API'et svarer |
| https://localhost:7100/openapi/v1.json | OpenAPI-beskrivelse (kun i Development) |

Swagger UI tilføjes i Fase 2.

**Terminal 2: Blazor-klient**

```bash
dotnet run --project MiniHotel.Client --launch-profile https
```

Åbn https://localhost:7200 i browseren.

Portene er fastlagt i `Properties/launchSettings.json` og er ens på begge computere.

## 8. Byg og test

```bash
dotnet build            # bygger hele solution
dotnet test             # ingen testprojekter endnu; kommer senere
```

## 9. Arbejdsgang mellem Windows og MacBook

**Når du er færdig på den ene computer:**

```bash
git status
git add .
git commit -m "Beskrivelse af ændringen"
git push
```

**Når du starter på den anden computer:**

```bash
git pull
dotnet restore
docker compose up -d
dotnet ef database update --project MiniHotel.API    # fra Fase 3
```

## 10. Trin der kræver særskilt opsætning pr. computer

Disse ting følger ikke med i Git og skal gøres manuelt på hver computer:

1. Installere .NET SDK 10, Git og Docker Desktop.
2. Oprette `.env` ud fra `.env.example`.
3. Køre `dotnet dev-certs https --trust`.
4. Sætte user-secrets (connection string, senere også JWT-nøgle og email-indstillinger).
5. Starte Docker Desktop, inden `docker compose up -d`.
6. Selve databasens data (kun schema og seed-data genskabes via migrations).

## 11. Fejlfinding

| Problem | Løsning |
| --- | --- |
| `A compatible .NET SDK was not found` | Installér .NET SDK 10.0 (se `global.json`). |
| Certifikatadvarsel i browseren | Kør `dotnet dev-certs https --trust` og genstart browseren. |
| `POSTGRES_PASSWORD` mangler | Kopiér `.env.example` til `.env` og udfyld passwordet. |
| `Cannot connect to the Docker daemon` | Start Docker Desktop og vent til den er klar. |
| Port 5432, 7100 eller 7200 er optaget | Luk programmet der bruger porten, eller ret `POSTGRES_PORT` i `.env`. |
| Git viser mange ændrede filer efter pull | Linjeskift. `.gitattributes` tvinger LF; kør `git add --renormalize .` hvis det opstår. |
