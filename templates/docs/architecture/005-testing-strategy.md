# Testing Strategy

## Definition

The testing strategy defines how __P__ validates behavior across
the application. The project distinguishes:

```text
Unit tests
Integration tests
```

* **Unit tests:** validate a single layer or unit of behavior in
  isolation (mocks with NSubstitute).
* **Integration tests:** validate the interaction between several layers using
  SQLite in-memory.

## Stack

* MSTest 4
* NSubstitute 5.3 (mocks)
* Microsoft.EntityFrameworkCore.Sqlite (integration tests)

## Layout

Tests live in `tests/__P__.Test/` and the layout mirrors the source code
without the `__P__.` prefix:

```text
src/__P__.Application/Features/CatalogItems/  ↔  tests/__P__.Test/Application/Features/CatalogItems/
src/__P__.Core/Entities/                 ↔  tests/__P__.Test/Core/Entities/
<!-- #if IDENTITY -->
src/__P__.Identity/Security/             ↔  tests/__P__.Test/Identity/Security/
<!-- #endif -->
```

## Integration infrastructure

`tests/__P__.Test/BaseTestHelpers.cs` exposes:

```csharp
<!-- #if MULTITENANT -->
__P__DbContext BuildDataBase(string nameDb, IUserService userService, ITenantIdProvider tenantIdProvider)
<!-- #else -->
__P__DbContext BuildDataBase(string nameDb, IUserService userService)
<!-- #endif -->
```

Use a unique `nameDb` per test (e.g. `Guid.CreateVersion7().ToString()`)
for total isolation. Two calls with the **same** `nameDb` share one SQLite
in-memory database (useful to check what another context sees).

`tests/__P__.Test/Persistence/TestDbContext.cs` derives from `__P__DbContext`
and adds test-only entities, so the base behavior (auditing, tenant rules)
can be tested before the project has real entities.

## Persistence Testing

Persistence behavior is tested independently of the Domain/Application
unit tests, using SQLite in-memory.

### Rules

* Do not rely on SQLite behavior when validating
  __DB_NAME__-specific behavior.
* When __DB_NAME__-specific behavior is relevant, use a real or disposable
  __DB_NAME__ test database.
* The testing strategy must not weaken production behavior
  so that InMemory tests pass.

## Tests as specifications

Tests verify behavior, not implementation details.

Prefer:

```text
CatalogItem_cannot_be_created_without_name
Duplicate_sku_is_rejected
```

Avoid tests that only verify that a repository method was called,
unless the interaction is part of the application contract.

Tests must not be weakened so that the implementation passes.

## Validation

A feature is complete only when all validation succeeds:

```text
dotnet build
dotnet test tests/__P__.Test/__P__.Test.csproj
```

Architecture tests (if they exist) must also pass.
