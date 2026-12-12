# Repository and Unit of Work

## Repository Pattern

### Definition

The Repository pattern abstracts persistence access behind
repositories.

In __P__ the abstractions are defined in `__P__.Application`:

```text
src/__P__.Application/Contracts/Repositories/
```

and the implementations in `__P__.Persistence`:

```text
src/__P__.Persistence/Repositories/
```

### Current convention in __P__

__P__ combines a generic repository with entity-specific
repositories:

```text
IRepository<T>            → GetById, GetAll, Add, Update, Delete, GetTotalAmountOfRecords
IRepository{Entity}       → e.g. IRepositoryCatalogItem : IRepository<CatalogItem>
```

The specific interfaces extend/use `IRepository<T>` when the use case
requires it and add concrete methods of the aggregate.

> Note: the "do not use generic `IRepository<T>`" pattern from some Clean
> Architecture ADRs does NOT apply here: `IRepository<T>` is the current
> convention used throughout the project. Do not remove it as an isolated change.

### Rules

* Repositories must not contain domain business rules.
* `__P__.Application` defines the abstraction; `__P__.Persistence` implements.
* Do not add speculative abstractions without a concrete requirement.

## Unit of Work

### Definition

The Unit of Work pattern coordinates persistence changes that belong to the
same application operation.

In __P__:

```text
src/__P__.Application/Contracts/Persistence/IUnitOfWork.cs   → abstraction
src/__P__.Persistence/UnitsOfWork/UnitOfWorkEFCore.cs        → implementation
```

`UnitOfWorkEFCore` wraps `__P__DbContext.SaveChangesAsync()`.

### Rules

* The Unit of Work coordinates operations of a single application operation.
* The Unit of Work must not contain business rules.
* `__P__.Application` must not directly depend on `__P__DbContext`.
* The implementation may use `__P__DbContext`.

## Preferred relationship

```text
Application
    │
    ├── IRepository<T>, IRepository<Entity>
    │
    └── IUnitOfWork
             ▲
             │
Persistence
    │
    ├── Repository<T>, concrete repositories
    │
    ├── UnitOfWorkEFCore
    │
    └── __P__DbContext
```
