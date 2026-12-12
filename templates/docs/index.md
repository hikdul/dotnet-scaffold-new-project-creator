# __P__ — Documentation index

Created on __DATE__ with the dotnet-scaffold (Appo architecture).

## Status

Fresh scaffold: the base infrastructure exists, **no domain features yet**.

| Area | State |
|---|---|
| Layers + references | ✅ `Core`, `Application`, `Persistence`, `Infrastructure` (empty)<!-- #if IDENTITY -->, `Identity`<!-- #endif -->, `API` |
| Mediator + validation | ✅ `MediatorSimple` + FluentValidation |
| Persistence | ✅ `__P__DbContext` (__DB_NAME__), `Repository<T>`, `UnitOfWorkEFCore`, auditing |
<!-- #if MULTITENANT -->
| Multi-tenancy | ✅ `ITenantEntity`, tenant stamping, fail-closed query filter |
<!-- #endif -->
<!-- #if IDENTITY -->
| Identity | ✅ `__P__IdentityDb`, register/login (JWT), `[CanDo(Permissions.X)]` |
<!-- #endif -->
| Error handling | ✅ `ExceptionHandlerMiddleware` (problem+json) |
| Tests | ✅ base tests + architecture tests |
| Migrations | ⏳ none yet (create after the first entity) |
| Features | ⏳ see `docs/specifications/` |

## Map

| Document | Content |
|---|---|
| [`../AGENTS.md`](../AGENTS.md) | rules for agents (single source of truth) |
| [`architecture.md`](architecture.md) | stack, layers, patterns, DI<!-- #if IDENTITY -->, auth<!-- #endif --> |
| [`architecture/`](architecture/) | 001 Clean Architecture · 002 CQRS · 003 Repository/UoW · 004 Controllers · 005 Testing |
| [`features_map.md`](features_map.md) | commands/queries ↔ handlers ↔ routes |
| [`tests_map.md`](tests_map.md) | test layout and helpers |
| [`known_issues.md`](known_issues.md) | open issues and TODOs |
| [`dev_commands.md`](dev_commands.md) | development commands |
| [`specifications/`](specifications/) | feature specs (`000-template.md`, `001-example-catalog-item.md`) |
| [`workflows/tdp-feature-workflow.md`](workflows/tdp-feature-workflow.md) | TDP workflow |
| [`agents/`](agents/) | agent roles (reference for the tdd-flow agents) |
| `agent-runs/` | tdd-flow run state and reports (one folder per spec) |
