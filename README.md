# dotnet-scaffold

Creates a new .NET 10 backend with the Appo architecture (Clean Architecture +
CQRS with `MediatorSimple`, repositories + UnitOfWork, auditing, exception
middleware, Swagger, MSTest + architecture tests), the AGENTS.md/CLAUDE.md
rules, the tdd-flow config and docs with an example spec.

```bash
./new-project.sh -n Billing                                  # SQL Server, base
./new-project.sh -n Clinic --postgres                        # PostgreSQL
./new-project.sh -n Shop --identity                          # + Identity/JWT/[CanDo] permissions
./new-project.sh -n Saas --postgres --multitenant            # + tenant filter (implies --identity)
./new-project.sh -h                                          # all options
```

Default output: `/home/hikdul/Workspace/<Name>`. At the end the script asks
whether to delete this folder.

## Layout

- `new-project.sh` — CLI, pinned package versions (top of file), steps.
- `lib/render.sh` — template renderer.
- `templates/` — the files of the new project:
  - `__P__` = project name, `__p__` = lower-case name, `__EF_VERSION__` etc. = pinned versions.
  - Path segment suffix `@identity`, `@multitenant`, `@postgres`, `@sqlserver`
    (or `@noidentity`, ...) → copied only when that flag is on (off).
  - Line blocks: `// #if IDENTITY` … `// #else` … `// #endif`
    (also `# #if X`, `<!-- #if X -->`; `#if !X` negates).
  - Inline (single line): `text<!-- #if X -->only with X<!-- #endif -->`.

## Requirements

.NET SDK 10 + **ASP.NET Core 10 runtime** (Arch: `sudo pacman -S aspnet-runtime-10.0`),
git, network access to NuGet. `claude` CLI optional (tdd-flow plugin install).
