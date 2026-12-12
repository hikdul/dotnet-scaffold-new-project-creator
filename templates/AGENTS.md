# AGENTS.md

.NET 10 C# backend. Layered Clean Architecture + CQRS solution in
`__P__.sln` (database: __DB_NAME__). For a folder overview see `docs/index.md`.

This file is the **single source of truth** for how agents work on this
repository: the project-specific traps below plus the agent contract (TDD/TDP,
Clean Code, Clean Architecture, validation, scope control) further down.

---

## 1. Structure

```text
src/                         → production layers
  __P__.API                  → HTTP, controllers, DTOs, middlewares, composition root
  __P__.Application          → use cases (CQRS + MediatorSimple), contracts
  __P__.Core                 → domain: entities, value objects, business rules
  __P__.Persistence          → EF Core, __DB_NAME__, repositories, UnitOfWork
<!-- #if IDENTITY -->
  __P__.Identity             → ASP.NET Identity, JWT, dynamic permissions
<!-- #endif -->
  __P__.Infrastructure       → empty project (no logic yet)
tests/
  __P__.Test                 → MSTest + NSubstitute + SQLite in-memory
  __P__.Architecture.Tests   → dependency rules between layers
docs/                        → architecture, features, specs, agents, TDP workflow
```

## 2. Commands

Run from repo root.

```bash
dotnet build                                                    # gate: 0 errors
dotnet run --project src/__P__.API/__P__.API.csproj --launch-profile https

dotnet test tests/__P__.Test/__P__.Test.csproj
dotnet test tests/__P__.Test/__P__.Test.csproj --filter "FullyQualifiedName~<TestMethodOrClass>"
dotnet test tests/__P__.Architecture.Tests/__P__.Architecture.Tests.csproj

dotnet tool restore                                             # dotnet-ef + csharpier (local tools)
dotnet csharpier format .                                       # optional formatting

# EF migrations — main DB (__P__DbContext)
dotnet tool run dotnet-ef migrations add <Name>Migration --project src/__P__.Persistence --startup-project src/__P__.API --context __P__DbContext
dotnet tool run dotnet-ef database update --project src/__P__.Persistence --startup-project src/__P__.API --context __P__DbContext
<!-- #if IDENTITY -->

# EF migrations — Identity DB (__P__IdentityDb)
dotnet tool run dotnet-ef migrations add <Name>Migration --project src/__P__.Identity --startup-project src/__P__.API --context __P__IdentityDb
dotnet tool run dotnet-ef database update --project src/__P__.Identity --startup-project src/__P__.API --context __P__IdentityDb
<!-- #endif -->
```

- `dotnet-ef` and `csharpier` are **local** tools (`.config/dotnet-tools.json`).
- Migration names end with `Migration` for greppability.
- Secrets (connection strings<!-- #if IDENTITY -->, `Jwt:Key`<!-- #endif -->) live in user-secrets, never in
  `appsettings*.json`: `dotnet user-secrets set "ConnectionStrings:__P__DB" "<conn>" --project src/__P__.API`.

## 3. Documentation

Read `docs/index.md` and the curated docs under `docs/` before non-trivial
work. Status claims in docs can lag the code — verify with `dotnet build` /
`dotnet test` rather than trusting prose:

| File | Content |
|---|---|
| `docs/index.md` | overview and project status |
| `docs/architecture.md` | stack, layers, patterns, DI<!-- #if MULTITENANT -->, multi-tenancy<!-- #endif --><!-- #if IDENTITY -->, auth<!-- #endif --> |
| `docs/features_map.md` | each command/query/handler and its API route |
| `docs/tests_map.md` | test layout, `BaseTestHelpers`, gotchas |
| `docs/known_issues.md` | open bugs, incomplete features, TODOs |
| `docs/dev_commands.md` | development commands |
| `docs/architecture/001..005` | Clean Architecture, CQRS, repos/UoW, controllers, testing |
| `docs/specifications/` | feature specs (`000-template.md` + numbered specs) |
| `docs/workflows/tdp-feature-workflow.md` | feature development workflow |
| `docs/agents/` | agent roles in the TDP workflow |

---

## 4. Architecture traps (non-obvious, don't guess)

- **Custom mediator, NOT MediatR.** Uses in-house `MediatorSimple`; handlers
  implement `IRequestHandler<TRequest,TResponse>` (or `IRequestHandler<TRequest>`)
  and are auto-registered via Scrutor (they must be `public`). FluentValidation
  validators (`AbstractValidator<TRequest>`) are auto-registered and run inside
  `MediatorSimple` before the handler. Never add the MediatR package.
<!-- #if IDENTITY -->
- **Two DbContexts, two databases.** `__P__DbContext` (Persistence) and
  `__P__IdentityDb` (Identity: users + `UserPermission`). Migrations must
  target the right context — see commands above.
<!-- #endif -->
<!-- #if MULTITENANT -->
- **Multi-tenancy is active on reads AND writes.** `ITenantEntity` entities get
  `TenantId` assigned in `__P__DbContext.SaveChanges*` from
  `ITenantIdProvider.GetTenantId()` (the `tenant_id` JWT claim); inserting one
  without a tenant throws `TenantException`, and `TenantId` is never updated.
  The **global query filter** in `__P__DbContext` isolates reads by the same
  value and fails closed (no tenant → no rows). Do NOT return `_ => true` from
  the filter builder: the EF model is cached process-wide, so an empty-tenant
  filter would disable isolation for every context (regression covered by
  `TenantReadIsolationTest.Filter_survives_a_model_built_first_without_tenant`).
  Shared entities implement `ICommonEntity` (no filter) — make that choice
  explicit for every entity.
<!-- #endif -->
- **Auditing is automatic** in `SaveChanges*`: `AuditEntity` entities get
  `CreatedBy/CreatedDate/UpdatedBy/UpdatedDate` from `IUserService.GetUserId()`.
  Never set them by hand.
<!-- #if IDENTITY -->
- **Dynamic permissions, not roles.** `Permissions` enum (`__P__.Core.Security`)
  + `UserPermission` table + `[CanDo(Permissions.X)]` on endpoints, resolved by
  `HasPermissionPolicyProvider` + `HasPermissionHandler`. `HasPermissionHandler`
  fails closed. All endpoints require an authenticated user by default
  (global `AuthorizeFilter` + fallback policy); public endpoints need
  `[AllowAnonymous]`.
<!-- #else -->
- **No authentication yet.** The project was scaffolded without `--identity`:
  endpoints are public and `IUserService` (auditing) is `HttpUserService` in
  the API, which returns null for anonymous requests. Adding auth is a spec.
<!-- #endif -->
- **`__P__.Infrastructure` is an empty project** — logic does not live there
  yet. Real infrastructure lives in `__P__.Persistence`<!-- #if IDENTITY --> + `__P__.Identity`<!-- #endif -->.
- **Generic `IRepository<T>` is the convention.** Do not treat it as a
  smell; entity-specific repos extend it. `Repository<T>` + `IUnitOfWork` are
  registered in `RegisterPersistenceServices`; register new specific
  repositories there too.
- **Errors map to HTTP in one place:** `ExceptionHandlerMiddleware`
  (`NotFoundException` → 404, `AppValidationException` / `BusinessRuleException`
  → 400<!-- #if IDENTITY -->, `AuthenticationException` → 401<!-- #endif -->, `NotImplementedException` → 501,
  anything else → 500 without details). Controllers do not catch exceptions.

## 5. EF Core gotchas (silently break inserts/tests)

- Every new entity needs an `IEntityTypeConfiguration<T>` in
  `src/__P__.Persistence/Configurations/` (picked up by
  `ApplyConfigurationsFromAssembly`) and a `DbSet<T>` in `__P__DbContext`.
- Keep `Core` free of EF attributes: configure keys, lengths, value-object
  conversions (`OwnsOne`, `HasConversion`) in the configuration class.
- **EF model is cached process-wide** (per context type): anything that shapes
  the model (query filters, entity configuration) applies to every context in
  the process — the first context to build it wins.
- Tests run on SQLite; behavior specific to __DB_NAME__ (collations, JSON
  columns, sequences...) needs a real database test.

## 6. Tests

- MSTest 4 + NSubstitute, SQLite in-memory for integration tests.
- `tests/__P__.Test/BaseTestHelpers.cs` exposes
  `BuildDataBase(nameDb, userService<!-- #if MULTITENANT -->, tenantIdProvider<!-- #endif -->)` — call per-test with a unique
  `nameDb` (e.g. `Guid.CreateVersion7().ToString()`) for isolation. Contexts
  built with the same `nameDb` share the database.
- `tests/__P__.Test/Persistence/TestDbContext.cs` adds test-only entities to
  test base persistence behavior.
<!-- #if MULTITENANT -->
- Assert on `TenantId` using the same value the `ITenantIdProvider` mock
  returns — `SaveChanges` overwrites whatever you put on the entity.
<!-- #endif -->
- Test layout mirrors source minus the `__P__.` prefix
  (`src/__P__.Application/Features/CatalogItems/` ↔
  `tests/__P__.Test/Application/Features/CatalogItems/`).

## 7. Naming conventions

- Features: `src/__P__.Application/Features/{Module}/Commands/{UseCase}/` and
  `.../Queries/{UseCase}/`, with `{UseCase}Command` / `{UseCase}Query`,
  `{UseCase}CommandHandler` / `{UseCase}QueryHandler`, `{UseCase}CommandValidator`.
- Repositories: `IRepository{Entity}` (Application/Contracts/Repositories) ↔
  `{Entity}Repository` (Persistence/Repositories).
- DTOs (API): `{Name}Request` / `{Name}Response` under `DTOs/{Module}/`.
- Entity ids: `Guid` created with `Guid.CreateVersion7()`.

---

## 8. Core Development Principles

The following principles are mandatory:

1. Correctness over speed.
2. Simplicity over unnecessary abstraction.
3. Explicit behavior over implicit behavior.
4. Tests are executable specifications.
5. Production code must satisfy the tests.
6. Architectural rules must be automatically verifiable.
7. Do not implement functionality that is not required.
8. Do not modify unrelated code.
9. Do not weaken tests to make an implementation pass.
10. Do not declare success without executing validation.

## 9. Clean Architecture (layer mapping)

```text
__P__.API
  ↓
__P__.Application
  ↓
__P__.Core

__P__.Persistence<!-- #if IDENTITY --> + __P__.Identity<!-- #endif -->
  ↓
__P__.Application
  ↓
__P__.Core
```

Forbidden dependencies:

```text
Core → Application | Persistence | Identity | API
Application → Persistence | Identity | API
Core → ASP.NET Core | EF Core | database providers
Application → ASP.NET Core | EF Core | database providers
```

Architecture tests (`tests/__P__.Architecture.Tests`) must detect violations.
Never bypass an architecture test by weakening or removing it.

- `__P__.Core` (Domain) must stay framework independent: no EF Core, no
  ASP.NET Core, no persistence attributes.
- `__P__.Application` defines abstractions (`Contracts/`); the infrastructure
  projects (`__P__.Persistence`<!-- #if IDENTITY -->, `__P__.Identity`<!-- #endif -->) implement them. Handlers must not reference
  `__P__DbContext` or EF Core directly.
- Controllers map HTTP ↔ commands/queries via `IMediator`. They must not
  contain business rules or touch repositories/DbContext directly.

## 10. CQRS + Mediator

- Commands modify state; Queries only read.
- One handler per command/query under `Features/{Module}/Commands|Queries/{UseCase}`.
- Use `MediatorSimple` via `IMediator.Send(...)`. Never MediatR.
- Do not introduce generic CQRS abstractions.

## 11. Repositories and Unit of Work

- `IRepository<T>` (generic) + entity-specific interfaces live in
  `src/__P__.Application/Contracts/`; implementations in
  `src/__P__.Persistence/Repositories/`.
- `IUnitOfWork` / `UnitOfWorkEFCore` wraps `__P__DbContext.SaveChangesAsync()`.
- Repositories must not contain business rules.

## 12. Clean Code

Names must communicate intent. Prefer `CreateCatalogItem`, `UpdateCatalogItem`,
`GetListCatalogItems`. Avoid `DoIt`, `Process`, `Manager`, `Helper`, `Data`,
`Info` unless genuinely appropriate.

Functions: one clear responsibility, small, meaningful names, no hidden side
effects. Classes: focused responsibility, no god classes. Do not create
abstractions speculatively (`BaseService<T>`, `GenericManager<T>`, ...).

## 13. SOLID

Apply SOLID when it improves the design; do not introduce abstractions solely
to satisfy a principle. High-level application logic depends on abstractions
defined in `__P__.Application`, not on infrastructure implementations.

## 14. Test-Driven Development

Default cycle:

```text
RED → GREEN → REFACTOR
```

- **RED:** create a test describing required behavior; run it; it must fail
  because the behavior does not exist. An unrelated compile/infra failure is
  not a valid RED.
- **GREEN:** minimum production code to make the test pass. No speculative
  functionality.
- **REFACTOR:** improve implementation preserving behavior; tests stay green.

## 15. Test-Driven Prompting (TDP)

```text
Requirement → Test Specification → Tests → Implementation → Validation
```

- The specification (`docs/specifications/<NNN>-<feature>.md`) is the source
  of truth. Start from `docs/specifications/000-template.md`.
- Tests represent executable acceptance criteria.
- Implementation must satisfy tests and the requirement.
- Follow `docs/workflows/tdp-feature-workflow.md`.
- In Claude Code this workflow runs through the `tdd-flow` plugin
  (`/tdd-flow:new-spec`, `/tdd-flow:run <spec-id>`, then `close` after human
  review). Project config, including the model per agent, is in
  `.claude/tdd-flow.md`; run state goes to `docs/agent-runs/<spec-id>/`.

## 16. Tests Are Specifications

Tests verify behavior. Prefer:

```text
CatalogItem_cannot_be_created_without_name
```

Avoid `Repository_method_X_was_called` unless the interaction itself is part
of the required behavior.

## 17. Test Integrity

Tests must not be weakened to make production code pass. Never: remove an
assertion because it fails, make an assertion less strict, skip a failing
test, delete a test without a requirement change, or change expected behavior
merely to match the implementation.

If production code fails a valid test → fix production code.
If the requirement changed → update the requirement, then the affected tests,
then production code.

## 18. Validation

Never declare a feature complete based only on code inspection. At minimum:

```bash
dotnet build
dotnet test tests/__P__.Test/__P__.Test.csproj
dotnet test tests/__P__.Architecture.Tests/__P__.Architecture.Tests.csproj
```

A feature is complete only when validation succeeds.

## 19. Scope Control

Work on one feature at a time. Do not refactor unrelated code, rename
unrelated classes, modify unrelated tests, introduce unrelated dependencies,
or implement future requirements. If a discovered problem is outside the
current feature: document it (`docs/known_issues.md`), do not silently expand
scope, continue if possible.

## 20. Error Handling and Logging

Errors represent meaningful business/application conditions
(`BusinessRuleException`, `NotFoundException`, `AppValidationException`<!-- #if MULTITENANT -->, `TenantException`<!-- #endif --><!-- #if IDENTITY -->, `AuthenticationException`<!-- #endif -->). Do not use exceptions as normal control flow;
do not swallow exceptions. Log meaningful operational information only; never
log passwords, tokens, secrets or sensitive personal data.

## 21. Security

Never hardcode or commit passwords, API keys, DB credentials, tokens or
secrets. Validate external input at application boundaries.

## 22. Dependencies

Do not add a NuGet package unless it provides concrete value. Before adding:
determine whether the framework already provides the functionality; keep the
dependency limited to the appropriate layer. Keep package versions on the
.NET 10 line (`net10.0`).

## 23. Git Discipline

Changes must be focused. Do not rewrite Git history unless explicitly
requested. Do not commit generated artifacts (`bin/`, `obj/`, ...). Commit
messages describe the change:

```text
feat: add catalog items
test: add catalog item validation tests
fix: prevent duplicate sku
```

## 24. Agent Behavior

Before implementing: read the requirement, inspect the relevant code, identify
affected layers, identify existing tests, identify architectural constraints.
Do not immediately start writing code.

## 25. Completion Criteria

A feature is complete only when:

```text
Requirement satisfied
    AND Tests pass
    AND Build passes (0 errors)
    AND Architecture rules pass
    AND No unrelated changes were introduced
```

## 26. When Tests / Architecture Tests Fail

Read the failure, identify the failing behavior, fix the production code, run
again. Never modify tests merely to make them pass. Architecture violations
are blocking: do not remove/weaken rules, do not add exclusions, do not move
code to hide the violation. Fix the dependency direction.

## 27. Agent Output

When reporting work provide: what changed, what tests were added/modified,
what validation was executed, validation results, remaining issues. Never
claim a command passed if it was not actually executed.

---

## 28. Git workflow

GitFlow enforced by `.github/workflows/gitflow-guard.yml`. Allowed PR flows:
- `feature/*` → `develop`
- `release/*` → `main`
- `hotfix/*` → `main`
- `main` → `develop` (merge-back)

Any other base/head combination fails CI. Default branch for active work is
`develop`; `main` is release-only.

## 29. Before non-trivial work

Read `docs/index.md` and the curated docs under `docs/` — they hold detail
not duplicated here (but see §3: verify status claims against code/tests).
