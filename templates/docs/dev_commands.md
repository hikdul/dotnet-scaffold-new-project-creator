# Development commands

Run from the repository root.

```bash
dotnet tool restore                      # local tools: dotnet-ef, csharpier
dotnet build
dotnet test tests/__P__.Test/__P__.Test.csproj
dotnet test tests/__P__.Test/__P__.Test.csproj --filter "FullyQualifiedName~<Name>"
dotnet test tests/__P__.Architecture.Tests/__P__.Architecture.Tests.csproj
dotnet run --project src/__P__.API/__P__.API.csproj --launch-profile https
dotnet csharpier format .
```

## Secrets

```bash
dotnet user-secrets list --project src/__P__.API
dotnet user-secrets set "ConnectionStrings:__P__DB" "<connection string>" --project src/__P__.API
<!-- #if IDENTITY -->
dotnet user-secrets set "ConnectionStrings:__P__IdentityDB" "<connection string>" --project src/__P__.API
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)" --project src/__P__.API
<!-- #endif -->
```

## EF Core migrations

```bash
# main DB
dotnet tool run dotnet-ef migrations add <Name>Migration --project src/__P__.Persistence --startup-project src/__P__.API --context __P__DbContext
dotnet tool run dotnet-ef database update --project src/__P__.Persistence --startup-project src/__P__.API --context __P__DbContext
<!-- #if IDENTITY -->

# identity DB
dotnet tool run dotnet-ef migrations add <Name>Migration --project src/__P__.Identity --startup-project src/__P__.API --context __P__IdentityDb
dotnet tool run dotnet-ef database update --project src/__P__.Identity --startup-project src/__P__.API --context __P__IdentityDb
<!-- #endif -->
```

## Local database (Docker)

```bash
<!-- #if SQLSERVER -->
docker run -d --name __p__-sql -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD='<StrongPassword1!>' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
<!-- #endif -->
<!-- #if POSTGRES -->
docker run -d --name __p__-pg -e POSTGRES_PASSWORD='<password>' -p 5432:5432 postgres:17
<!-- #endif -->
```
