# __P__

.NET 10 C# backend — Clean Architecture + CQRS (`MediatorSimple`), EF Core on
__DB_NAME__<!-- #if IDENTITY -->, ASP.NET Identity + JWT with dynamic permissions<!-- #endif --><!-- #if MULTITENANT -->, multi-tenant<!-- #endif -->.

Agents (and humans) start with [`AGENTS.md`](AGENTS.md); docs in [`docs/`](docs/index.md).

## Requirements

- .NET SDK 10 (pinned in `global.json`) and the ASP.NET Core 10 runtime
- __DB_NAME__ for running the API (tests use SQLite in-memory)
- `dotnet tool restore` (local `dotnet-ef` + `csharpier`)

## Configure (user-secrets, never appsettings)

```bash
<!-- #if SQLSERVER -->
dotnet user-secrets set "ConnectionStrings:__P__DB" "Server=localhost;Database=__P__;User Id=sa;Password=<password>;TrustServerCertificate=True" --project src/__P__.API
<!-- #endif -->
<!-- #if POSTGRES -->
dotnet user-secrets set "ConnectionStrings:__P__DB" "Host=localhost;Port=5432;Database=__p__;Username=postgres;Password=<password>" --project src/__P__.API
<!-- #endif -->
<!-- #if IDENTITY -->
<!-- #if SQLSERVER -->
dotnet user-secrets set "ConnectionStrings:__P__IdentityDB" "Server=localhost;Database=__P__Identity;User Id=sa;Password=<password>;TrustServerCertificate=True" --project src/__P__.API
<!-- #endif -->
<!-- #if POSTGRES -->
dotnet user-secrets set "ConnectionStrings:__P__IdentityDB" "Host=localhost;Port=5432;Database=__p___identity;Username=postgres;Password=<password>" --project src/__P__.API
<!-- #endif -->
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project src/__P__.API
<!-- #endif -->
```

## Run

```bash
dotnet build
dotnet test tests/__P__.Test/__P__.Test.csproj
dotnet test tests/__P__.Architecture.Tests/__P__.Architecture.Tests.csproj
dotnet run --project src/__P__.API/__P__.API.csproj --launch-profile https
# Swagger (Development): https://localhost:7100/swagger   Health: /health
```

## Develop a feature (tdd-flow)

```text
/tdd-flow:new-spec <what you want>    → docs/specifications/NNN-*.md
/tdd-flow:run NNN                     → tests (RED) → implementation (GREEN) → validation
close                                 → after your review
```

`docs/specifications/001-example-catalog-item.md` is an example spec to try
the flow (or delete it).

## Branches

GitFlow: `feature/*` → `develop`, `release/*` / `hotfix/*` → `main`
(enforced by `.github/workflows/gitflow-guard.yml`).
