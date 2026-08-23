# Current Project Status

> Verified: 2026-08-16 against current source code **and** a live EF Core model dump
> (Domain + Infrastructure sources copied to a scratch project; no project files were modified).
> The solution `BrilliantSystem.slnx` still does not compile due to 2 pre-existing build errors
> (see section 4). Everything below reflects what is actually in the code and the EF model today.

---

## 1. Completed (working / persisted in DB)

- **Identity** — all 7 tables persisted via migration `20260809090321_InitialCreate`:
  `Users`, `Roles`, `UserRoles`, `UserClaims`, `UserLogins`, `RoleClaims`, `UserTokens`.
- **Auth / notifications** persisted:
  - `RefreshTokens` (unique index on `Token`) — migration `InitialCreate`.
  - `Notifications` (index `UserId,IsRead`) — migration `20260809111911_AddNotificationEntities`.
  - `NotificationSubscriptions` (unique `UserId` → 1:1 with user) — same migration.
  - `UserDeviceTokens` (unique index on `Token`) — same migration.
- **DbContext wiring**: `ApplyConfigurationsFromAssembly`, 8 `IEntityTypeConfiguration` classes,
  automatic `CreatedAt/UpdatedAt` audit via `SaveChangesAsync`, Identity tables renamed.
- **EF model is now internally consistent** — all PKs and FKs are `Guid`:
  - `Department` now inherits `BaseEntity` (was `int Id`).
  - `SheetOfferArea` now inherits `BaseEntity` (was keyless).
  - `SheetOffer` FKs (`TechEngineerId`, `GeneralManagerId`, `CustomerId`) are now `Guid`.
  - `EmployeeHiringDoc` FKs (`EmployeeId`) now `Guid`.
  The model builds cleanly (verified by model dump).

## 2. Needs Fix (entity exists, action required)

| # | Item | File / location | Fix |
|---|------|-----------------|-----|
| 1 | Domain project cannot compile `[Owned]` | `Domain/BrilliantSystem.Domain.csproj`, `Domain/Entities/BOMListItem.cs` | Add `Microsoft.EntityFrameworkCore.Abstractions` 8.0.11 to Domain **or** delete the `[Owned]` attribute (`BOMListConfigration` already calls `OwnsMany`) |
| 2 | Stray `);)` breaks compilation | `Application/Features/Brands/Commands/CreateBrand/CreateBrandCommandValidator.cs:16` | Remove the extra `)` |
| 3 | No migration for the 17 business tables | `Infrastructure/Persistence/Migrations` | Generate `AddBusinessEntities` migration after build is green |
| 4 | `EmployeeHiringDoc` has a redundant column | `Domain/Entities/EmployeeHiringDoc.cs` | `RequiredDocId` is **not** the FK; EF created shadow FK `HiringDocId → HiringDoc`. Decide: add `public Guid HiringDocId` and drop `RequiredDocId`, or make `RequiredDocId` the real FK |
| 5 | `SheetOffer` → `Employee` double Cascade | `Domain/Entities/SheetOffer.cs` | Two FKs to `Employee` both `Cascade` → likely "multiple cascade paths" error from SQL Server; set one/both to `Restrict` (only in code if/when a migration is generated) |
| 6 | Business entities have no API/services yet | `Application/` | Data layer + endpoints not built (out of DB scope, listed for planning) |

## 3. Not Implemented / Unmapped (not in EF Core model at all)

These 6 classes have **no DbSet, no configuration, no migration** — EF Core ignores them entirely:

- `Supplier`
- `PurchaseOrder` — **missing `SupplierId`** (broken `Supplier.PurchaseOrders` navigation)
- `ReleaseOrder` — has `SheetOfferId` → points at mapped `SheetOffer`
- `AddOrder`
- `OrderItem` — points at mapped `Product`/`Warehouse`
- `ManufacturingOrder` — has `BOMListId` → points at mapped `BOMList`

## 4. Critical EF Core Issues

1. **Solution does not build** (blocks all EF tooling, migrations, tests):
   - `CS0234/CS0246` in `BOMListItem.cs` — `[Owned]` needs the `Microsoft.EntityFrameworkCore` namespace, but Domain references only `Microsoft.Extensions.Identity.Stores`.
   - `CS1513` in `CreateBrandCommandValidator.cs:16` — stray `)`.
2. **`EmployeeHiringDoc.HiringDocId` is a shadow FK** while `RequiredDocId` is a plain column — confusing duplication, will surface as two columns in the DB table.
3. **Multiple cascade path risk** on `SheetOffer` (two Cascade FKs to `Employee`).
4. **`[Owned]` in Domain is redundant** given `BOMListConfigration.OwnsMany` — either add the package or drop the attribute.

## 5. Recommended Implementation Order (dependency order)

1. Fix `CreateBrandCommandValidator.cs:16` (remove `)`).
2. Fix Domain: add `Microsoft.EntityFrameworkCore.Abstractions` 8.0.11 **or** drop `[Owned]` from `BOMListItem`.
3. `dotnet build "Brilliant System\BrilliantSystem.slnx"` — must be green.
4. Resolve `EmployeeHiringDoc` FK design + `SheetOffer` cascade policy (before generating migration).
5. Generate migration for the 17 business tables: `dotnet ef migrations add AddBusinessEntities --project Infrastructure`.
6. Review generated migration SQL (column types, indexes, delete behaviors).
7. Map the purchasing/order domain: add `SupplierId` to `PurchaseOrder`, add `DbSet`s + configurations for the 6 entities, generate a second migration.
8. Build the Application layer (services/validators/endpoints) on top of the now-consistent model.

## 6. Entity Checklist

Legend: `[x]` persisted in DB · `[ ]` class only, migration pending · `[u]` unmapped (not in EF model).

```
[x] Users                     [x] RefreshTokens              [ ] Brand
[x] Roles                     [x] Notifications              [ ] Product
[x] UserRoles                 [x] NotificationSubscriptions  [ ] Warehouse
[x] UserClaims                [x] UserDeviceTokens           [ ] ProductWarehouses
[x] UserLogins                                                 [ ] Transaction
[x] RoleClaims                                                  [ ] Customer
[x] UserTokens
                                                             [ ] SheetOffer
                                                             [ ] SheetOfferArea
                                                             [ ] SheetOfferAreaItem
                                                             [ ] Department
                                                             [ ] Employee
                                                             [ ] HiringDocType
                                                             [ ] HiringDoc
                                                             [ ] EmployeeHiringDoc  (FK fix needed)
                                                             [ ] LeaveRecord
                                                             [ ] BOMList
                                                             [ ] BOMListItem (owned)
[u] ManufacturingOrder
[u] Supplier
[u] PurchaseOrder            (missing SupplierId)
[u] ReleaseOrder
[u] AddOrder
[u] OrderItem
```

## 7. ERD Files Generated

- **`ERD.drawio`** — editable diagrams.net file (open with https://app.diagrams.net), 7 pages:
  1. **Full System ERD** — every mapped table + all relationships + unmapped group.
  2. **Identity & Notifications** — Users/Roles/claims/logins/tokens + 4 notification tables.
  3. **Products & Inventory** — Brand → Product, Warehouse ↔ ProductWarehouses, Transaction.
  4. **Customers & Sheet Offers** — Customer → SheetOffer → Area → AreaItem, with `TechEngineer`/`GeneralManager` relationship labels.
  5. **Employees / HR** — Department, HiringDocType, HiringDoc, EmployeeHiringDoc, LeaveRecord.
  6. **BOM / Manufacturing** — `FinalProduct`/`ComponentProduct` relationship labels, owned `BOMListItem`.
  7. **Purchasing / Orders (UNMAPPED)** — intended relationships drawn dashed red; broken `Supplier→PurchaseOrder` edge flagged.
- Styling/legend on every page: **green = DONE** (in DB), **orange = NEEDS FIX** (mapped, needs migration/fix), **gray = UNMAPPED** (not in EF Core model). Headers carry `[DONE] / [NEEDS FIX] / [UNMAPPED]`.
- Table boxes show `PK`/`FK`/`UQ`/`IDX` markers, nullability `(n)`, and column types. Edges carry cardinality (`1-N`, `1-1`, `N-N`) + relationship labels.

## Unknown / Decisions Needed

1. **`EmployeeHiringDoc.RequiredDocId`** — intended to be the FK to `HiringDoc`, or a separate "required-document id" concept? (Determines which column becomes the FK.)
2. **`SheetOffer` cascades** — is `Cascade` to `Employee` acceptable, or should the two employee FKs be `Restrict`?
3. **`SheetOfferAreaItem`** — should it reference `Product`? Currently it has no product link (only `Units`/`Quantity`/`Price`).
4. **Purchasing/orders scope** — to be mapped now (needs `PurchaseOrder.SupplierId` added + DbSets) or deferred to a later phase?
5. **Unique constraints** — `Product.InternalCode`/`ExternalCode`, `SheetOffer.Code`, `Brand.Name` are not unique in the model; confirm if they should be.
6. **When to generate the business migration** — the model is ready now; confirm you want me to create `AddBusinessEntities` once the build blockers are fixed.
