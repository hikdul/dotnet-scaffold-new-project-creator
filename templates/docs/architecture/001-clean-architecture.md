# Clean Architecture

## Definition

Clean Architecture separates software into layers with strict, unidirectional
dependency rules. Each layer contains a specific category of
responsibility. Dependencies point inward (toward the business
core) and never outward.

The goal is to keep business rules independent of frameworks,
databases, HTTP and external services, so they can be tested and
evolve without touching infrastructure.

## __P__ layers

__P__ implements Clean Architecture with concrete projects:

```text
src/__P__.API                → API / Delivery
      ↓
src/__P__.Application        → Use cases (CQRS + MediatorSimple)
      ↓
src/__P__.Core               → Domain (entities, value objects, business rules)

src/__P__.Persistence        → Infrastructure: EF Core, __DB_NAME__, repos, UoW
<!-- #if IDENTITY -->
src/__P__.Identity           → Infrastructure: ASP.NET Identity, JWT, permissions
<!-- #endif -->
      ↓
src/__P__.Application
      ↓
src/__P__.Core
```

### __P__.Core (Domain)

Contains the business rules and the domain concepts:

* Entities (`Entities/`)
* Value objects (`ValueObjects/`)
* Domain rules (entity methods)
* Business exceptions (`Exceptions/`)
* Shared base types (`Common/`: `AuditEntity`, ...)

`__P__.Core` MUST NOT depend on:

* `__P__.Application`
* `__P__.Persistence`
* `__P__.Identity`
* `__P__.API`
* ASP.NET Core
* Entity Framework Core
* HTTP
* external services

The domain code must remain framework independent.

### __P__.Application

Contains the use cases:

* Commands and Queries (`Features/{Module}/Commands|Queries`)
* Handlers (`IRequestHandler<TRequest, TResponse>`)
* Input/output DTOs of each use case
* Contracts / interfaces required by the use cases (`Contracts/`)
* Custom mediator (`Utilities/Mediator/`)

`__P__.Application` may depend on:

* `__P__.Core`

`__P__.Application` MUST NOT depend on:

* `__P__.Persistence`
* `__P__.Identity`
* `__P__.API`
* Entity Framework Core

`__P__.Application` defines the abstractions required by the use cases.

### __P__.Persistence<!-- #if IDENTITY --> + __P__.Identity<!-- #endif --> (Infrastructure)

Contain the implementation details:

* Entity Framework Core (`__P__DbContext`, `__P__IdentityDb`)
* The relational provider chosen at scaffold time (SQL Server or PostgreSQL)
* Repository implementations (`Repositories/`)
* Unit of work (`UnitsOfWork/`)
<!-- #if IDENTITY -->
* ASP.NET Identity, JWT and dynamic permissions (`Identity/Security/`)
<!-- #endif -->

May depend on:

* `__P__.Application`
* `__P__.Core`

They implement the abstractions defined in `__P__.Application`.
They must not contain business rules that belong to `__P__.Core`.

> Note: `src/__P__.Infrastructure` exists in the solution but is empty.
> All real infrastructure today lives in `__P__.Persistence`<!-- #if IDENTITY --> and `__P__.Identity`<!-- #endif -->.

### __P__.API

Contains:

* HTTP endpoints (`Controllers/`)
* Request/response models (`DTOs/`)
* Dependency composition (DI)
<!-- #if IDENTITY -->
* Authentication configuration (JWT)
<!-- #endif -->
* HTTP middlewares

`__P__.API` may depend on:

* `__P__.Application`
* `__P__.Persistence`
<!-- #if IDENTITY -->
* `__P__.Identity`
<!-- #endif -->

`__P__.API` MUST NOT contain business rules.

## Dependency rules

Forbidden dependencies:

```text
Core → Application
Core → Persistence
Core → Identity
Core → API

Application → Persistence
Application → Identity
Application → API

Core → ASP.NET Core
Core → Entity Framework Core
Core → SQL Server / PostgreSQL
```

Architecture tests must detect violations of these rules.

Never bypass an architecture test by weakening or removing it.
