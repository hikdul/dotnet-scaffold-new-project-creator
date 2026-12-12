# API Controllers

## Definition

Controllers are the HTTP entry points of the application. __P__ uses
ASP.NET Core Controllers. Do not use Minimal APIs for the application
endpoints unless a future spec explicitly requires it.

Controllers live in:

```text
src/__P__.API/Controllers/
```

## Responsibilities

Controllers are responsible for:

* Handling HTTP request/response
* Model binding
* HTTP-specific validation
* Mapping HTTP requests to `__P__.Application` commands/queries
* Mapping application results to HTTP responses

## Prohibitions

Controllers MUST NOT:

* Contain business rules
* Access repositories directly
* Access `__P__DbContext` / `__P__IdentityDb`
* Access Entity Framework Core directly
* Implement use cases

## Preferred flow

```text
HTTP Request
    ↓
Controller
    ↓
Command / Query (IMediator.Send)
    ↓
Handler (__P__.Application)
    ↓
__P__.Core / Repository abstraction
    ↓
__P__.Persistence (EF Core)
```

## DTOs

The API contracts must not expose domain entities directly.

Requests and responses use dedicated DTOs (`src/__P__.API/DTOs/`). For
example:

```text
CatalogItem/CreateCatalogItemRequest.cs
CatalogItem/CatalogItemResponse.cs
```

## Dependency Injection

Controllers receive `IMediator` (or handlers) through dependency
injection. They must not construct infrastructure objects manually.

## Dynamic permissions

Only when the project was created with `--identity`: endpoints may declare
`[CanDo(Permissions.X)]`, an authorization attribute that resolves dynamic
permissions per user (and per tenant with `--multitenant`). See
`docs/architecture.md`.
