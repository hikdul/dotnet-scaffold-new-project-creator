# tdd-flow project config — __P__

Read by the tdd-flow mediator and its subagents (plugin: claude-tdd-flow).
Change a model by editing one line in `models:`.

```yaml
rules-file: AGENTS.md
specs-dir: docs/specifications
runs-dir: docs/agent-runs

src-paths: [src]
test-paths: [tests]

commands:
  build: "dotnet build"
  test: "dotnet test tests/__P__.Test/__P__.Test.csproj"
  test-filtered: "dotnet test tests/__P__.Test/__P__.Test.csproj --filter \"FullyQualifiedName~{filter}\""
  architecture: "dotnet test tests/__P__.Architecture.Tests/__P__.Architecture.Tests.csproj"
  tests-hash: "git ls-files -z -co --exclude-standard -- tests | sort -z | xargs -0 sha256sum | sha256sum"

stub-convention: "throw new NotImplementedException();"

models:                          # opus | sonnet | haiku | inherit
  test-author: opus
  test-runner: haiku
  implementer: sonnet
  implementer-escalation: opus   # attempts 2 and 3
max-green-attempts: 3            # first try + 2 retries
```

## Project notes for the agents
- Build gate is 0 errors; analyzer warnings are not a gate.
- AGENTS.md §4–§6 are mandatory reading: custom `MediatorSimple` (never MediatR),
  handlers end in `Handler`, validators in `Validator`.
<!-- #if MULTITENANT -->
- Tenant query filter in `__P__DbContext` fails closed: never weaken it.
<!-- #endif -->
<!-- #if IDENTITY -->
- Two DbContexts: `__P__DbContext` (Persistence) and `__P__IdentityDb` (Identity).
<!-- #endif -->
- Tests: MSTest 4 + NSubstitute; integration tests use
  `BaseTestHelpers.BuildDataBase(Guid.CreateVersion7().ToString(), ...)`.
  Test folders mirror `src/` minus the `__P__.` prefix.
- Stubs go in the correct layer (`__P__.Core` entities/rules,
  `__P__.Application/Features/<Module>/Commands|Queries`, contracts in
  `__P__.Application/Contracts`, implementations in `__P__.Persistence`).
- New entities need an `IEntityTypeConfiguration<T>` in
  `src/__P__.Persistence/Configurations/` and a `DbSet<T>` in `__P__DbContext`.
