# Tests map

`tests/__P__.Test` mirrors `src/` without the `__P__.` prefix.

| Test class | Covers |
|---|---|
| `Application/Utilities/Mediator/MediatorSimpleTest` | dispatch, missing handler, exception propagation |
| `Application/Utilities/Mediator/ValidationPipelineTest` | validators run before handlers |
| `API/Middlewares/ExceptionHandlerMiddlewareTest` | exception → HTTP status / problem+json |
| `Persistence/AuditStampTest` | audit fields on insert/update |
<!-- #if MULTITENANT -->
| `Persistence/MultiTenancy/TenantWriteStampTest` | tenant stamping on insert, no tenant change on update |
| `Persistence/MultiTenancy/TenantReadIsolationTest` | query filter isolation, fail closed |
<!-- #endif -->
<!-- #if IDENTITY -->
| `Identity/Security/HasPermissionHandlerTest` | `[CanDo]` authorization fails closed |
| `Identity/Security/HasPermissionPolicyProviderTest` | `CanDo:` policies |
<!-- #endif -->
| `__P__.Architecture.Tests/LayerDependencyTests` | layer dependency rules |

## Helpers and gotchas

- `BaseTestHelpers.BuildDataBase(nameDb, ...)` → `__P__DbContext` over SQLite
  in-memory. Unique `nameDb` per test; same `nameDb` = same database.
- `BaseTestHelpers.Options<TContext>(nameDb)` → options for a derived context.
- `Persistence/TestDbContext` adds test-only entities (`TestAuditedEntity`<!-- #if MULTITENANT -->, `TestTenantEntity`<!-- #endif -->).
- Tests run in parallel at method level (`MSTestSettings.cs`): never share state between tests.
