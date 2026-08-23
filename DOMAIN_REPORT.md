# Domain Layer Report

**Project:** `Domain/BrilliantSystem.Domain.csproj` (net8.0, nullable enabled, `Microsoft.Extensions.Identity.Stores` 8.0.11)
**Scope analyzed:** every `.cs` file under `Domain/` (Common, Entities, Enums, Interfaces), cross-checked against Application/Infrastructure for domain events/services.

---

## 1. Overview

This domain models a **steel / sheet-metal manufacturing & trading business** (the "Sheet" terminology, brands, spare parts vs. final products, warranty/payment terms on offers). It covers six functional areas:

1. **Inventory & procurement** — Products, Brands, Suppliers, Purchase Orders, incoming Add Orders (arrivals), Release Orders (outgoing), Warehouses, and per-product/per-warehouse stock.
2. **Manufacturing** — Manufacturing Orders and Bills of Materials (BOMs) that decompose a final product into component products.
3. **Quoting (Sheet Offers)** — Multi-area, multi-line customer offers with VAT and pricing; linked to engineers/managers and later converted to Release Orders.
4. **HR** — Employees, Departments, Hiring Doc Types/Docs, Leave Records, and computed leave entitlements.
5. **Identity & auth** — `ApplicationUser` (Identity), Refresh Tokens (rotation), FCM device tokens.
6. **Notifications** — In-app notifications, per-user channel subscriptions, and channel-type enums.

**Important framing note:** despite the "Clean Architecture" solution layout, the domain project is **EF-first / anemic**, not DDD. There are **no explicit aggregate roots**, **no value objects**, **no domain events**, and **no domain services**. Entities are plain POCOs with auto-properties; the only business logic lives in a handful of computed members on `Employee`, `RefreshToken`, `SheetOfferAreaItem`, and `ApplicationUser`.

---

## 2. Aggregates & Entities

All entities (except where noted) derive from `BaseEntity` (`Guid Id`, `DateTime CreatedAt`, `DateTime? UpdatedAt`).

| Entity | File | Aggregate Root? | Key Properties | Business Rules / Domain Logic |
|---|---|---|---|---|
| `BaseEntity` | `Entities/BaseEntity.cs` | (abstract) | `Id` (Guid, client-assigned), `CreatedAt` (UTC), `UpdatedAt?` (UTC) | None — audit timestamps populated by DbContext on save (per doc comment). |
| `ApplicationUser` | `Entities/ApplicationUser.cs` | Candidate (identity) | `FirstName`, `LastName`, `FullName` (computed), `CreatedAt`, + Identity members; nav: `RefreshTokens`, `Notifications`, `NotificationSubscriptions`, `DeviceTokens` | `FullName => $"{FirstName} {LastName}".Trim()`. Inherits `IdentityUser<Guid>` — **does not** inherit `BaseEntity` (defines its own `CreatedAt`, no `UpdatedAt`). |
| `AddOrder` | `Entities/AddOrder.cs` | Candidate (inbound goods arrival) | `ArrivedDate` (DateOnly), `WarehouseId`, nav `Warehouse`, `OrderItems` | None |
| `PurchaseOrder` | `Entities/PurchaseOrder.cs` | Candidate | `Amount`, `ArrivedDate`, `SupplierId`, nav `Supplier`, `OrderItems` | None |
| `ReleaseOrder` | `Entities/ReleaseOrder.cs` | Candidate (outbound dispatch) | `ReleaseDate`, `SheetOfferId`, `CustomerId`, nav `OrderItems`, `SheetOffer`, `Customer` | None |
| `OrderItem` | `Entities/OrderItem.cs` | No (line item) | `Quantity`, `ProductId`, `WarehouseId`, `PurchaseOrderId`, `AddOrderId`, `ReleaseOrderId`; navs `PurchaseOrder`, `AddOrder`, `ReleaseOrder`, `Product`, `Warehouse` | **All three parent FKs (`PurchaseOrderId`, `AddOrderId`, `ReleaseOrderId`) are non-nullable**, so every line must reference all three order types — see Observations. |
| `Product` | `Entities/Product.cs` | Candidate | `Name`, `ExternalCode`, `InternalCode`, `Price`, `ProductType`, `BrandId`; nav `Brand`, `ProductWarehouses`, `Transactions` | None |
| `Brand` | `Entities/Brand.cs` | No | `Name`; nav `Products` | None |
| `Warehouse` | `Entities/Warehouse.cs` | No | `Name`, `Location`; nav `ProductWarehouses`, `Transactions` | None |
| `ProductWarehouse` | `Entities/ProductWarehouse.cs` | No (join) | `ProductId`, `WarehouseId`, `Stock`; navs `Product`, `Warehouse` | Stock held per (product, warehouse) pair. |
| `Supplier` | `Entities/Supplier.cs` | No | `Name`, `Email`, `PhoneNumber`, `Amount`; nav `PurchaseOrders` | `Amount` duplicates `PurchaseOrder.Amount` — see Observations. |
| `Customer` | `Entities/Customer.cs` | Candidate | `Name`, `Email`, `PhoneNumber`, `Address`; nav `Transactions`, `SheetOffers` | None |
| `BOMList` | `Entities/BOMList.cs` | Candidate (manufacturing) | `Name`, `FinalProductId`, `ManufacturingOrderId`; navs `ManufacturingOrder`, `FinalProduct`, `BOMListItems` | None |
| `BOMListItem` | `Entities/BOMListItem.cs` | No — **not** a `BaseEntity` | `BOMListId`, `ComponentProductId`, `Quantity`; navs `BOMList`, `ComponentProduct` | No `Id` — composite key (BOM + component product). |
| `ManufacturingOrder` | `Entities/ManufacturingOrder.cs` | No | `Quantity`, `BOMListId`; nav `BOMList` | None — note **circular 1-1** with `BOMList` (both sides hold the FK). |
| `SheetOffer` | `Entities/SheetOffer.cs` | **Strong candidate (quote aggregate)** | `Entity` (string), `Date`, `AttentionTo`, `Code`, `TotalPriceExVAT`, `VAT14`, `TotalPriceIncVAT`, `Warranty`, `Payments`, `InstallationDate`, `SupplyDate`, `OfferValidity`, `Note`, `TechEngineerId`, `GeneralManagerId`, `CustomerId`; navs `TechEngineer`, `GeneralManager` (both `Employee`), `Customer`, `SheetOfferAreas` | None (totals are plain fields, not invariants). |
| `SheetOfferArea` | `Entities/SheetOfferArea.cs` | No — **not** a `BaseEntity` | `AreaName`, `Supply`, `WithIsolationsAndInstallations`, `SheetOfferId`; navs `SheetOffer`, `SheetOfferAreaItems` | No `Id`. |
| `SheetOfferAreaItem` | `Entities/SheetOfferAreaItem.cs` | No — **not** a `BaseEntity` | `Quantity`, `Price`, `Units` (string), `ProductId`; navs `Product`, `SheetOfferArea` | `TotalPrice => Price * Quantity` (computed). No `Id`. |
| `Transaction` | `Entities/Transaction.cs` | No (stock movement) | `ProductId`, `WarehouseId`, `CustomerId`, `DateOfTransaction` (DateOnly), `Quantity`, `TransactionType` (In/Out) | None |
| `Employee` | `Entities/Employee.cs` | Candidate (HR aggregate) | `Name`, `GraduationUniversity`, `TitleSpec`, `Level`, `Age`, `IsDisability`, `YearsOfExperience`, `HiringDate`, `ContractType`, `SocialInsurance`, `MedicalGovInsurance`, `Status`, `AnnualBalance`, `DueBalance`, `Salary`, `Imprest`, `HiringDocTypeId`, `DepartmentId`, `ApplicationUserId?`; navs `ApplicationUser`, `HiringDocType`, `Department`, `EmployeeHiringDocs`, `LeaveRecords` | `GetServiceMonths()` (years/months since `HiringDate`), `GetServiceYears()` (`months/12m`), `GetAnnualLeaveEntitlement()` — disability→45; age≥50 or service≥120mo→30; <6mo→0; 6–12mo→prorated `months*15/12`; else 21. Uses `DateTime.Now` (local, not injectable). |
| `LeaveRecord` | `Entities/LeaveRecord.cs` | No | `LeaveDate` (DateOnly), `Reason`, `Days`, `Notes`, `EmployeeId`; nav `Employee` | None |
| `EmployeeHiringDoc` | `Entities/EmployeeHiringDoc.cs` | No (join) | `EmployeeId`, `HiringDocId`, `FilePath`, `UploadDate?`; navs `Employee`, `HiringDoc` | None |
| `HiringDoc` | `Entities/HiringDoc.cs` | No | `Name`, `HiringDocTypeId`; navs `HiringDocType`, `EmployeeHiringDoc` | None |
| `HiringDocType` | `Entities/HiringDocType.cs` | No | `Name`; navs `HiringDocs`, `Employees` | None |
| `Notification` | `Entities/Notification.cs` | No | `Title`, `Message`, `IsRead`, `UserId?`; nav `User` | `UserId` nullable so a notification may be system-wide. |
| `NotificationSubscription` | `Entities/NotificationSubscription.cs` | No | `UserId`, `IsEmailEnabled` (default true), `IsPushEnabled` (default true); nav `User` | In-app channel intentionally not modeled — always on. |
| `RefreshToken` | `Entities/RefreshToken.cs` | No | `UserId`, `Token`, `ExpiresAtUtc`, `CreatedByIp`, `RevokedAtUtc?`, `RevokedByIp?`, `ReplacedByToken?`; nav `User` | `IsExpired`, `IsRevoked`, `IsActive` (= not expired and not revoked). Rotation/revocation tracked. |
| `UserDeviceToken` | `Entities/UserDeviceToken.cs` | No | `UserId`, `Token` (FCM), `DeviceName?`; nav `User` | One token per device; multiple per user. |

**Aggregate roots:** none are explicitly marked. No `IAggregateRoot` marker, no `private` setters, no consistency invariants enforced on the entity (e.g. `OrderItem` quantity is not validated, `SheetOffer` totals are not derived/validated). The report treats "Candidate" rows above as *plausible* aggregate boundaries based on ownership only.

---

## 3. Value Objects

**None exist.** There are no `record`/`class` types in the domain used as value objects (no money, no address, no date-range, no quantity-with-unit types). Notable candidates that are *not* modeled as value objects:

| Name | Encapsulates |
|---|---|
| *(missing)* Money | `Price`, `Amount`, `Salary`, `TotalPriceExVAT`, `VAT14`, `TotalPriceIncVAT` are all bare `decimal` on several entities — no currency/rounding rules. |
| *(missing)* Quantity | `Quantity` is bare `decimal`; `SheetOfferAreaItem.Units` is a free `string`. |
| *(missing)* Contact info | `Email` / `PhoneNumber` / `Address` are plain strings on `Customer`/`Supplier`. |

---

## 4. Domain Events

**None exist.** There is no `IDomainEvent`, no `MediatR.INotification` in the Domain project, and no event-raising logic on any entity. Cross-layer note: MediatR is used in the Application layer, but only for commands/queries/validation. A comment in `Application/Interfaces/Notifications/INotificationService.cs` states this explicitly:

> "MediatR events are NOT used for notifications — services only."

Notification delivery is orchestrated by an application-level `INotificationService` with channel strategies (`InAppChannel`, `EmailChannel`, `PushChannel` in Infrastructure) — this is the Strategy pattern, not domain events.

---

## 5. Repository Interfaces

The Domain layer defines **one generic repository** and the **Unit of Work**. There are **no per-entity (aggregate-specific) repository interfaces** — a `grep` for `IRepository` across the whole solution returns zero matches outside `IGenericRepository`.

| Interface | File | Manages | Key Methods |
|---|---|---|---|
| `IGenericRepository<TEntity>` | `Domain/Interfaces/IGenericRepository.cs` | Any `TEntity : BaseEntity` | `GetByIdAsync(Guid, ct)`; `GetAllAsync(ct)` (AsNoTracking); `GetAsync(predicate, ct)` (AsNoTracking); `SingleOrDefaultAsync(predicate, ct)`; `ExistsAsync(predicate, ct)`; `Query(predicate?)` → **tracked** `IQueryable` for composition; `AddAsync(entity, ct)`; `Update(entity)`; `Delete(entity)` |
| `IUnitOfWork` | `Domain/Interfaces/IUnitOfWork.cs` | Coordinates all repositories | `CompleteAsync(ct)` → atomic save; `Repository<TEntity>()` → cached per-UoW repository; implements `IAsyncDisposable` |

Notes:
- No interface declares includes/projections or paging — callers must use `Query(...)` and compose LINQ.
- Mixing **tracked** (`Query`) and **untracked** (`Get*`) surfaces is a documented, deliberate design, but callers must remember which surface they used before calling `CompleteAsync`.
- `BOMListItem`, `SheetOfferArea`, `SheetOfferAreaItem` do not derive from `BaseEntity`, so they cannot be used with `IGenericRepository<TEntity>` (generic constraint `where TEntity : BaseEntity`). They would need separate handling (e.g. DbSet-level access).

---

## 6. Domain Services

**None exist in the Domain layer.** No `Domain/Services` folder; no classes in `Domain/` besides entities/enums/constants/interfaces.

Domain-adjacent services live in other layers (explicitly *not* domain services):
- `Application/Services/NotificationService.cs` + `Application/Interfaces/Notifications/INotificationService.cs` — orchestrates notification channels; strategy pattern.
- `Infrastructure/Services/JwtTokenService.cs`, `EmailService.cs`, `FirebaseService.cs` — infrastructure concerns.

Any business rules that would normally live in domain services (e.g. "place an order adjusts stock", "complete a release order decrements `ProductWarehouse.Stock`", "apply leave decrements `Employee.AnnualBalance`") are **not present** — the domain currently has no such enforcement anywhere.

---

## 7. Entity Relationship Map

```
                               ┌──────────────────────────────┐
                               │      ApplicationUser         │  (IdentityUser<Guid>)
                               └──────────────┬───────────────┘
                 ┌────────────────┬───────────┴───────────────┬────────────────┐
                 │ 1..*           │ 1..*                      │ 1..*           │ 1..* (0..1)
                 ▼                ▼                           ▼                ▼
        ┌─────────────────┐ ┌──────────────┐ ┌──────────────────────┐ ┌────────────────┐
        │  RefreshToken   │ │ Notification │ │ NotificationSubs.   │ │ UserDeviceToken│
        └─────────────────┘ └──────────────┘ └──────────────────────┘ └────────────────┘
                                    0..1 ──► (UserId nullable = system-wide)

   HR:
   Department 1 ──* Employee * ──* LeaveRecord
   HiringDocType 1 ──* HiringDoc 1 ──* EmployeeHiringDoc * ──1 Employee
   HiringDocType 1 ──* Employee (Employee.HiringDocTypeId)
   ApplicationUser 1 ──0..1 Employee (Employee.ApplicationUserId, nullable)

   Catalog & Inventory:
   Brand 1 ──* Product 1 ──* ProductWarehouse * ──1 Warehouse
   Product 1 ──* Transaction * ──1 Warehouse
   Customer 1 ──* Transaction * ──1 Product
   Warehouse 1 ──* Transaction

   Procurement / Ordering:
   Supplier 1 ──* PurchaseOrder 1 ──* OrderItem
   Warehouse 1 ──* AddOrder    1 ──* OrderItem
   Customer 1 ──* ReleaseOrder 1 ──* OrderItem
   SheetOffer 1 ──* ReleaseOrder

   * OrderItem references PurchaseOrder AND AddOrder AND ReleaseOrder
     simultaneously (all FKs non-nullable) ── shared/ambiguous parentage.

   Manufacturing:
   ManufacturingOrder 1 ──── 1 BOMList        (circular: both hold FK)
                             1 ──* BOMListItem * ──1 Product (ComponentProduct)
                             1 ──1 Product (FinalProduct)

   Quoting (SheetOffer aggregate):
   Customer 1 ──* SheetOffer ──* SheetOfferArea ──* SheetOfferAreaItem * ──1 Product
   Employee 1 ──* SheetOffer  (TechEngineerId)
   Employee 1 ──* SheetOffer  (GeneralManagerId)     (two FKs to Employee)
```

Mermaid equivalent:

```mermaid
erDiagram
    ApplicationUser ||--o{ RefreshToken : owns
    ApplicationUser ||--o{ Notification : receives
    ApplicationUser ||--o{ NotificationSubscription : configures
    ApplicationUser ||--o{ UserDeviceToken : registers
    ApplicationUser ||--o| Employee : is

    Department ||--o{ Employee : has
    HiringDocType ||--o{ HiringDoc : types
    HiringDocType ||--o{ Employee : uses
    HiringDoc ||--o{ EmployeeHiringDoc : in
    Employee ||--o{ EmployeeHiringDoc : files
    Employee ||--o{ LeaveRecord : takes

    Brand ||--o{ Product : brands
    Product ||--o{ ProductWarehouse : stocked_as
    Warehouse ||--o{ ProductWarehouse : holds
    Product ||--o{ Transaction : moves
    Warehouse ||--o{ Transaction : records
    Customer ||--o{ Transaction : transacts

    Supplier ||--o{ PurchaseOrder : supplies
    PurchaseOrder ||--o{ OrderItem : contains
    Warehouse ||--o{ AddOrder : receives
    AddOrder ||--o{ OrderItem : contains
    Customer ||--o{ ReleaseOrder : ships_to
    SheetOffer ||--o{ ReleaseOrder : derives
    ReleaseOrder ||--o{ OrderItem : contains
    OrderItem }o--|| Product : line
    OrderItem }o--|| Warehouse : from
    OrderItem }o--|| PurchaseOrder : also_links
    OrderItem }o--|| AddOrder : also_links
    OrderItem }o--|| ReleaseOrder : also_links

    ManufacturingOrder ||--|| BOMList : uses
    BOMList ||--o{ BOMListItem : has
    BOMListItem }o--|| Product : component
    Product ||--o{ BOMList : final_product_of

    Customer ||--o{ SheetOffer : quoted
    SheetOffer ||--o{ SheetOfferArea : sections
    SheetOfferArea ||--o{ SheetOfferAreaItem : lines
    SheetOfferAreaItem }o--|| Product : sells
    Employee ||--o{ SheetOffer : tech_engineer
    Employee ||--o{ SheetOffer : general_manager
```

---

## 8. Observations & Notes

**Architecture / DDD posture**
1. **Not DDD.** This is an EF-Core-first CRUD model: entities are anemic POCOs, all navigation properties have public setters, there are no aggregate roots, no value objects, no domain events, and no domain services. The "Clean Architecture" structure exists at the project/solution level, but the domain layer carries no business rules beyond 4 computed members.
2. **No aggregate boundaries are declared.** The `SheetOffer → SheetOfferArea → SheetOfferAreaItem` tree and `Employee → LeaveRecords/EmployeeHiringDocs` are the most obvious aggregate candidates, but nothing enforces loading/saving them as a unit, and `OrderItem` breaks the "one aggregate, one owner" rule (below).

**Data-model inconsistencies (likely bugs / worth flagging)**
3. **`OrderItem` has three non-nullable parent FKs** (`PurchaseOrderId`, `AddOrderId`, `ReleaseOrderId`). A line item created for a purchase order *must* also supply an AddOrder and ReleaseOrder GUID or EF/DB will fail. This looks like it should be one nullable FK + a discriminator (or separate item types). Same applies to `BOMList` having both `FinalProductId` and `ManufacturingOrderId` non-nullable.
4. **Circular 1-1 between `BOMList` and `ManufacturingOrder`** — both entities hold the other's FK (`BOMList.ManufacturingOrderId`, `ManufacturingOrder.BOMListId`). EF Core needs explicit `OnModelCreating` configuration to wire this, and insert order matters.
5. **Three entities don't derive from `BaseEntity`** (`BOMListItem`, `SheetOfferArea`, `SheetOfferAreaItem`) while every other table does. Result: no `Id`, no `CreatedAt`/`UpdatedAt`, no `IGenericRepository<T>` support for them, and (unless mapped with composite/alternate keys) EF Core requires explicit key config. Inconsistent with the rest of the schema.
6. **Navigation properties initialized to `new T()`** (e.g. `AddOrder.Warehouse = new Warehouse()`, `BOMList.ManufacturingOrder = new ManufacturingOrder()`) — a classic EF pitfall: if any consumer leaves the collection dirty or the context sees the defaults, EF may try to persist phantom rows or overwrite nullability. `Product.Brand` and `ProductWarehouse` use `null!` instead — mixed conventions within the same file.
7. **`Supplier.Amount` duplicates `PurchaseOrder.Amount`** — redundant denormalization with no rule keeping them in sync.
8. **`ApplicationUser` does not inherit `BaseEntity`** (it defines its own `CreatedAt` only). Everything else has `CreatedAt` + `UpdatedAt`. Audit consistency is therefore uneven.

**Domain logic quality**
9. **Leave entitlement logic is hard-coded in `Employee`** (`GetAnnualLeaveEntitlement`), uses `DateTime.Now` (local time, non-injectable, non-deterministic in tests) and mixes disability/age/service rules with no source comment about which law/policy it encodes. `GetServiceMonths()` has a partial-month adjustment that is easy to misread.
10. **No invariants enforced:** nothing prevents negative `OrderItem.Quantity`, `PurchaseOrder.Amount` ≠ sum of lines, `ReleaseOrder` without `SheetOffer`, or `LeaveRecord.Days` exceeding `Employee.AnnualBalance`. `SheetOffer` totals are stored fields rather than computed/validated against area-item totals.

**Naming / style**
11. `SheetOffer.Entity` is a misleading property name (appears to mean the customer/organization name, colliding with the DDD term "Entity").
12. `LeaveReason` uses single-letter codes (`A`, `C`, `S`, …) with `[Display]` names — compact for storage but cryptic without the display layer.
13. `IGenericRepository` mixes **untracked** `Get*` helpers with a **tracked** `Query()` — convenient but easy to misuse; a caller mutating results from `GetAsync` will silently not persist changes.

**Missing by absence (documented, not guessed)**
14. There are **no value objects** and **no domain events** in the codebase at all — the report tables for sections 3 and 4 are intentionally empty.
15. The only domain-layer "interfaces" are the generic repository and Unit of Work. There is no `IBrandRepository`, `IProductRepository`, etc. All data access goes through `IGenericRepository<TEntity>`.
16. Cross-reference material exists outside the code (`BRILLIANT SYSTEM - ENTITIES.txt`, `ERD.drawio`, `PROJECT_STATUS.md`) but was not required to produce this report; the .txt/ERD may describe the intended aggregate model if the current code is ambiguous.
