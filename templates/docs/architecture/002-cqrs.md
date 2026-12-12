# CQRS

## Definition

CQRS (Command Query Responsibility Segregation) separates, in the application
layer, operations that modify state from those that only read it.

* **Commands:** operations that modify the application state.
* **Queries / Requests:** operations that only read state.

Commands and Queries must be separated.

## Implementation in __P__

__P__ implements CQRS through a custom mediator (`MediatorSimple`), NOT
MediatR. The use cases live in `src/__P__.Application/Features/`:

```text
Features/{Module}/
  Commands/{UseCase}/ → CreateX, UpdateX, DeleteX
  Queries/{UseCase}/  → GetListX, GetXDetails
```

Each Command or Query has its dedicated handler:

```text
CreateCatalogItemCommand
CreateCatalogItemCommandHandler
```

Handlers implement `IRequestHandler<TRequest, TResponse>` and are
auto-registered via Scrutor. The API invokes them through `IMediator.Send(...)`.

## Rules

* Commands must not be used as queries.
* Queries must not modify state.
* Each use case must have a focused responsibility.
* Prefer explicit use cases over generic handlers or services.
* Do not introduce a generic CQRS framework (e.g. MediatR). Use
  `MediatorSimple`.
* Handlers belong to `__P__.Application`.
* Handlers may depend on:
  * `__P__.Core`
  * Application abstractions (`Contracts/`)
* Handlers MUST NOT directly depend on:
  * Infrastructure implementations
  * Entity Framework Core
  * SQL Server / PostgreSQL
  * `__P__.API`
  * ASP.NET Core

## Naming convention

* Folders: `Features/{Module}/Commands/{UseCase}/` and
  `Features/{Module}/Queries/{UseCase}/`.
* Request types end in `Command` or `Query`; handlers end in `Handler`;
  FluentValidation validators end in `Validator` and live next to the
  request (they run automatically inside `MediatorSimple`).
