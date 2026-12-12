# Spec 001 — Catalog items (EXAMPLE)

> **Example spec** created by the scaffold to show the format and to try the
> flow (`/tdd-flow:run 001`). Replace it with your first real feature or
> delete it.

## Feature name

Catalog items (`src/__P__.Application/Features/CatalogItems/`).

## Goal

Let users create catalog items and list them page by page, exercising every
layer once: entity → configuration → repository → command/query → endpoint.

## Business rules

- `Name` is required, trimmed, max 200 characters. (`BusinessRuleException`)
- `Sku` is required, trimmed, upper-cased, max 50 characters. (`BusinessRuleException`)
- `Price` cannot be negative. (`BusinessRuleException`)
- `Sku` is unique<!-- #if MULTITENANT --> inside a tenant<!-- #endif -->: creating a second item with the same
  `Sku` is rejected. (`BusinessRuleException`)
- `Id` is a `Guid.CreateVersion7()`.

## Current state

- Fresh scaffold: no entities, no migrations, no features.
- Base available: `AuditEntity`<!-- #if MULTITENANT -->, `ITenantEntity`<!-- #endif -->, `IRepository<T>`, `IUnitOfWork`,
  `MediatorSimple` + validators, `PaginationFilter` / `PagedResult<T>`,
  `QueryableExtensions.Paginate`.

## Commands / Queries / API

| Feature | Handler | Route |
|---|---|---|
| `CreateCatalogItemCommand(Name, Sku, Price)` → `Guid` | `CreateCatalogItemCommandHandler` | `POST /catalog-items` → 201 + id |
| `GetListCatalogItemsQuery(Page, PageSize)` → `PagedResult<CatalogItemOut>` | `GetListCatalogItemsQueryHandler` | `GET /catalog-items?page=&pageSize=` + `total-records` header |

## Acceptance criteria

- `CatalogItem_cannot_be_created_without_name`: empty/whitespace `Name` throws `BusinessRuleException`.
- `CatalogItem_cannot_be_created_without_sku`: empty/whitespace `Sku` throws `BusinessRuleException`.
- `CatalogItem_cannot_have_negative_price`: `Price < 0` throws `BusinessRuleException`.
- `CatalogItem_sku_is_normalized`: `" ab-1 "` is stored as `"AB-1"`.
- `CreateCatalogItem_persists_the_item`: the handler saves the item through
  the repository + unit of work and returns its id.
- `CreateCatalogItem_rejects_duplicate_sku`: a second item with the same `Sku`
  throws `BusinessRuleException` and nothing is saved.
- `GetListCatalogItems_returns_requested_page_ordered_by_name`: with 3 items and
  `PageSize = 2`, page 1 has the first 2 by `Name`, page 2 the last one;
  `TotalCount = 3`.
<!-- #if MULTITENANT -->
- `GetListCatalogItems_returns_only_current_tenant_items`: items of another
  tenant are not listed.
<!-- #endif -->

## Constraints

- `CatalogItem` lives in `src/__P__.Core/Entities/`, derives from `AuditEntity`<!-- #if MULTITENANT --> and implements `ITenantEntity`<!-- #endif -->;
  it validates its own rules (no EF attributes).
- EF mapping in `src/__P__.Persistence/Configurations/CatalogItemConfig.cs`
  (unique index on `Sku`<!-- #if MULTITENANT --> + `TenantId`<!-- #endif -->), `DbSet<CatalogItem>` in `__P__DbContext`.
- `IRepositoryCatalogItem : IRepository<CatalogItem>` (Application) with
  `SkuExists(string sku)` and `GetPage(PaginationFilter)`; implemented in Persistence and
  registered in `RegisterPersistenceServices`.
- Controller `CatalogItemsController` only maps DTOs ↔ command/query via `IMediator`.
- Add the `InitialMigration` for `__P__DbContext` after the tests are green.

## Expected behavior

- `POST /catalog-items {"name":"Coffee","sku":"cf-01","price":3.5}` → `201` with the new id.
- `POST /catalog-items {"name":"","sku":"x","price":1}` → `400` problem+json.
- `GET /catalog-items?page=1&pageSize=20` → `200` list + `total-records` header.

## Out of scope

- Update / delete items, categories, stock, images.
<!-- #if IDENTITY -->
- Permissions for catalog endpoints (they only require an authenticated user).
<!-- #endif -->
