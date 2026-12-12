# Architecture

## Stack

- .NET 10, ASP.NET Core Web API (controllers), C# (nullable enabled)
- EF Core 10 on __DB_NAME__ (`__P__DbContext`<!-- #if IDENTITY -->, `__P__IdentityDb`<!-- #endif -->)
- CQRS with the in-house `MediatorSimple` (not MediatR) + FluentValidation + Scrutor
<!-- #if IDENTITY -->
- ASP.NET Identity (`AddIdentityCore`) + JWT bearer + dynamic permissions
<!-- #endif -->
- Swagger (Swashbuckle) in Development; health checks at `/health`
- Tests: MSTest 4 + NSubstitute + SQLite in-memory; architecture tests by reflection

## Layers

See [`architecture/001-clean-architecture.md`](architecture/001-clean-architecture.md).

| Project | References | Registers (DI) |
|---|---|---|
| `__P__.Core` | — | — |
| `__P__.Application` | Core | `AddApplicationServices()`: `IMediator`, every handler, every validator |
| `__P__.Persistence` | Application | `AddPersistenceServices(conn)`: `__P__DbContext`, `IRepository<>`, `IUnitOfWork` |
<!-- #if IDENTITY -->
| `__P__.Identity` | Application | `AddIdentityServices(conn)`: `__P__IdentityDb`, Identity, `IUserService`<!-- #if MULTITENANT -->, `ITenantIdProvider`<!-- #endif -->, `IIdentityService`, permissions |
<!-- #endif -->
| `__P__.Infrastructure` | — | (empty) |
| `__P__.API` | Application, Persistence<!-- #if IDENTITY -->, Identity<!-- #endif --> | `Program.cs` composes everything |

## Request pipeline

```text
HTTP → ExceptionHandlerMiddleware<!-- #if IDENTITY --> → Authentication (JWT) → Authorization ([CanDo] / fallback: authenticated)<!-- #endif -->
     → Controller → IMediator.Send(command|query)
     → MediatorSimple: validator (if any) → handler
     → repositories / IUnitOfWork (Application contracts) → __P__DbContext
```

## Persistence

- `__P__DbContext.SaveChanges*` stamps `AuditEntity` (`CreatedBy/CreatedDate`,
  `UpdatedBy/UpdatedDate`) using `IUserService.GetUserId()`.
- Entity configuration: one `IEntityTypeConfiguration<T>` per entity in
  `Persistence/Configurations/` (applied with `ApplyConfigurationsFromAssembly`).
- Connection strings: `ConnectionStrings:__P__DB`<!-- #if IDENTITY --> and `ConnectionStrings:__P__IdentityDB`<!-- #endif --> (user-secrets).
<!-- #if MULTITENANT -->

## Multi-tenancy

- Tenant = `tenant_id` claim of the JWT, read by `TenantIdProvider` (`ITenantIdProvider`).
- `ITenantEntity` rows: `TenantId` is set on insert from the current tenant
  (insert without tenant → `TenantException`) and never modified afterwards.
- Global query filter `x => x.TenantId == context.CurrentTenantId` on every
  `ITenantEntity` root type. It fails closed and must never be replaced by
  `_ => true` (the EF model is cached per process).
- `ICommonEntity` marks entities shared by every tenant.
- Onboarding placeholder: registering a user creates a new tenant for them.
  Define the real model (invitations, several tenants per user) in a spec.
<!-- #endif -->
<!-- #if IDENTITY -->

## Authentication and permissions

- `POST /account/register` and `POST /account/login` return `{ token, expiresAt }`.
- JWT settings: `Jwt:Key` (≥ 32 bytes, user-secrets), `Jwt:Issuer`,
  `Jwt:Audience`, `Jwt:ExpireMinutes`.
- Every endpoint requires an authenticated user unless marked `[AllowAnonymous]`.
- `[CanDo(Permissions.X)]` → policy `CanDo:X` (built by `HasPermissionPolicyProvider`)
  → `HasPermissionHandler` checks the `UserPermission` table<!-- #if MULTITENANT --> for the token's tenant<!-- #endif -->. Fails closed.
- 401/403 are written as problem+json by `ApiAuthResponses`.
<!-- #endif -->

## Errors

`ExceptionHandlerMiddleware` maps: `NotFoundException` → 404,
`AppValidationException` → 400 (ValidationProblemDetails),
`BusinessRuleException` → 400<!-- #if IDENTITY -->, `AuthenticationException` → 401<!-- #endif -->,
`NotImplementedException` → 501, anything else → 500 (logged, no details returned).
