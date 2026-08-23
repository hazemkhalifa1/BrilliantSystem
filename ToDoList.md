بالضبط. بما إنك لسه هتعمل **Configurations لكل الـ Entities**، يبقى ما نضيعش وقت في موضوع الـ `OnDelete` دلوقتي؛ نخليه جزء من مرحلة الـ EF Configuration.

وبما إنك قلت إنك **مشتت شوية**، أنا مش هديك مجرد قائمة Entities. هديك **خطة تنفيذ تمشي عليها من أول المشروع لحد ما يبقى عندك Backend منظم**، وكل مرحلة ليها `DONE` واضح.

اعتمدت على الـ `PROJECT_STATUS.md` اللي عندك: الـ Identity والـ Notifications موجودين بالفعل في DB، بينما الـ Business Entities محتاجة Migration، وفيه شوية Build/Model issues قبلها. 

# 🗺️ Brilliant System — Development To-Do List

## 🔴 PHASE 0 — Project Cleanup

**الهدف:** أخلي المشروع يـ Build بنجاح قبل ما ألمس الـ Features.

### Build

* [x] Fix `CreateBrandCommandValidator.cs`

  * إزالة `)` الزيادة.
* [x] Fix `BOMListItem`

  * تحديد هل هتستخدم `[Owned]` ولا `OwnsMany`.
  * بما إن عندك `OwnsMany` في Configuration، غالبًا إزالة `[Owned]` أبسط.
* [x] Run `dotnet build`
* [x] الـ Solution يبقى **0 Errors**

### Entity Model Cleanup

* [x] مراجعة `EmployeeHiringDoc`

  * تحديد `HiringDocId` vs `RequiredDocId`.
* [ ] مراجعة كل FK types.
* [ ] مراجعة PKs.
* [ ] مراجعة Navigation Properties.
* [ ] مراجعة Owned Entities.
* [ ] مراجعة العلاقات اللي فيها نفس Entity مرتين.

**Definition of Done:**

```text
[ ] Build = Green
[ ] No unintended Shadow FKs
[ ] Every Entity has valid PK
[ ] Every FK points to correct PK
```

---

# 🟠 PHASE 1 — Entity Configurations

دي أهم مرحلة ليك دلوقتي.

اعمل Configuration لكل Entity بدل ما تعتمد على conventions.

## Base Configuration

* [ ] Create common `BaseEntityConfiguration<T>`
* [ ] Configure:

  * `Id`
  * `CreatedAt`
  * `UpdatedAt`

## Identity

راجع الموجود فقط:

* [x] ApplicationUser
* [x] IdentityRole
* [x] UserRole
* [x] UserClaim
* [x] UserLogin
* [x] UserToken
* [x] RoleClaim

---

# 🟢 PHASE 2 — Product Domain

ابدأ بأبسط Domain.

### Brand

* [ ] `BrandConfiguration`
* [ ] PK
* [ ] Name
* [ ] MaxLength
* [ ] Required
* [ ] Unique decision
* [ ] Relationship → Product

### Product

* [ ] `ProductConfiguration`
* [ ] PK
* [ ] Name
* [ ] ExternalCode
* [ ] InternalCode
* [ ] Price
* [ ] ProductType
* [ ] BrandId
* [ ] Relationship → Brand
* [ ] Indexes
* [ ] DeleteBehavior

### Domain Check

* [ ] Build
* [ ] EF model check
* [ ] Migration check

---

# 🔵 PHASE 3 — Warehouse / Inventory

### Warehouse

* [ ] `WarehouseConfiguration`
* [ ] Name
* [ ] Location

### ProductWarehouse

* [ ] `ProductWarehouseConfiguration`
* [ ] ProductId
* [ ] WarehouseId
* [ ] Stock
* [ ] Product relationship
* [ ] Warehouse relationship
* [ ] Index / unique decision

### Transaction

* [ ] `TransactionConfiguration`
* [ ] ProductId
* [ ] WarehouseId
* [ ] CustomerId
* [ ] Quantity
* [ ] TransactionType
* [ ] DateOfTransaction
* [ ] Relationships
* [ ] DeleteBehavior
* [ ] Indexes

### Domain Check

* [ ] Build
* [ ] EF model validation
* [ ] Migration review

---

# 🟣 PHASE 4 — Customer

### Customer

* [ ] `CustomerConfiguration`
* [ ] Name
* [ ] Email
* [ ] PhoneNumber
* [ ] Address
* [ ] Indexes / uniqueness decisions

### Customer Relationships

* [ ] Customer → Transaction
* [ ] Customer → SheetOffer

---

# 🟡 PHASE 5 — Sheet Offer

دي من أهم أجزاء المشروع عندك.

### SheetOffer

* [ ] `SheetOfferConfiguration`
* [ ] CustomerId
* [ ] TechEngineerId
* [ ] GeneralManagerId
* [ ] Code
* [ ] Entity
* [ ] Prices
* [ ] VAT
* [ ] Warranty
* [ ] Payments
* [ ] Dates
* [ ] Relationships
* [ ] `OnDelete` behavior
* [ ] Indexes

### SheetOfferArea

* [ ] `SheetOfferAreaConfiguration`
* [ ] PK
* [ ] SheetOfferId
* [ ] AreaName
* [ ] Supply
* [ ] WithIsolationsAndInstallations
* [ ] Relationship
* [ ] DeleteBehavior

### SheetOfferAreaItem

* [ ] `SheetOfferAreaItemConfiguration`
* [ ] PK
* [ ] SheetOfferAreaId
* [ ] Quantity
* [ ] Price
* [ ] Units
* [ ] Computed `TotalPrice`
* [ ] Relationship

### Important Decision

* [ ] Decide whether `SheetOfferAreaItem` should reference `Product`

لأن الـ current model لا يحتوي Product FK هناك. التقرير نفسه يعتبر ده قرارًا مطلوبًا. 

---

# 🟤 PHASE 6 — HR Domain

## Department

* [ ] `DepartmentConfiguration`

## Employee

* [ ] `EmployeeConfiguration`
* [ ] DepartmentId
* [ ] HiringDocTypeId
* [ ] Personal information
* [ ] Employment information
* [ ] Relationships

## HiringDocType

* [ ] Configuration
* [ ] Relationship → Employee
* [ ] Relationship → HiringDoc

## HiringDoc

* [ ] Configuration
* [ ] HiringDocTypeId
* [ ] Relationship

## EmployeeHiringDoc

* [ ] Configuration
* [ ] EmployeeId
* [ ] HiringDocId
* [ ] Resolve `RequiredDocId`
* [ ] Composite/unique index decision

## LeaveRecord

* [ ] Configuration
* [ ] EmployeeId
* [ ] Leave fields
* [ ] Index

---

# 🔴 PHASE 7 — BOM

### BOMList

* [ ] `BOMListConfiguration`
* [ ] FinalProductId
* [ ] Product relationship
* [ ] OwnsMany configuration

### BOMListItem

* [ ] Verify Owned configuration
* [ ] Composite PK
* [ ] ComponentProductId
* [ ] Quantity / properties
* [ ] DeleteBehavior

### Final Check

* [ ] Build
* [ ] EF Model
* [ ] Migration

---

# ⚫ PHASE 8 — Database Migration

**ممنوع تعمل Migration قبل ما تخلص الـ Configurations الأساسية.**

بعد ما الـ Entity Model كله يبقى جاهز:

* [ ] `dotnet build`
* [ ] Verify EF Model
* [ ] Create migration

```bash
dotnet ef migrations add AddBusinessEntities --project Infrastructure
```

* [ ] Open generated migration
* [ ] Review every table
* [ ] Review every FK
* [ ] Review indexes
* [ ] Review delete behaviors
* [ ] Review column types
* [ ] Apply migration
* [ ] Verify DB

التقرير الحالي يقول إن الـ Business Entities لسه محتاجة migration، بينما Identity/Notifications موجودين بالفعل. 

---

# 🌐 PHASE 9 — Application Layer

**هنا بقى تبدأ تعمل Features.**

وأنا أنصحك ما تعملش كل الـ Services مرة واحدة.

امشِ Domain by Domain.

## Brand

* [ ] CreateBrand
* [ ] UpdateBrand
* [ ] DeleteBrand
* [ ] GetBrand
* [ ] GetBrands
* [ ] Validation

## Product

* [ ] CreateProduct
* [ ] UpdateProduct
* [ ] DeleteProduct
* [ ] GetProduct
* [ ] GetProducts
* [ ] Filtering
* [ ] Pagination

## Warehouse

* [ ] CRUD

## Inventory

* [ ] Add Stock
* [ ] Remove Stock
* [ ] Transfer Stock
* [ ] Get Stock
* [ ] Transaction History

---

# 👥 PHASE 10 — Customer & Offers Features

### Customer

* [ ] CRUD
* [ ] Search
* [ ] Pagination

### SheetOffer

* [ ] Create Offer
* [ ] Update Offer
* [ ] Get Offer
* [ ] List Offers
* [ ] Delete / Cancel
* [ ] Offer Status

### Offer Areas

* [ ] Add Area
* [ ] Update Area
* [ ] Remove Area

### Offer Items

* [ ] Add Item
* [ ] Update Item
* [ ] Remove Item
* [ ] Calculate totals

---

# 👨‍💼 PHASE 11 — HR Features

* [ ] Department CRUD
* [ ] Employee CRUD
* [ ] HiringDocType CRUD
* [ ] HiringDoc CRUD
* [ ] Employee documents
* [ ] Leave management
* [ ] Annual leave calculation
* [ ] Leave balance
* [ ] Employee profile

---

# 🏭 PHASE 12 — BOM / Manufacturing

* [ ] BOM CRUD
* [ ] Add components
* [ ] Remove components
* [ ] BOM calculation
* [ ] Manufacturing Order
* [ ] Manufacturing flow

---

# 📦 PHASE 13 — Purchasing / Orders

الحاجات دي **لسه Unmapped** حاليًا:

* [ ] Supplier
* [ ] PurchaseOrder
* [ ] AddOrder
* [ ] ReleaseOrder
* [ ] OrderItem
* [ ] ManufacturingOrder

التقرير يؤكد إن الـ 6 حاليًا خارج EF Model. 

قبل ما تبدأ:

* [ ] Decide scope
* [ ] Fix `PurchaseOrder.SupplierId`
* [ ] Add DbSets
* [ ] Add Configurations
* [ ] Add relationships
* [ ] Migration

---

# 🔐 PHASE 14 — Authentication & Authorization

الـ Identity DB عندك موجود بالفعل، فهنا تركّز على الـ Application behavior:

* [ ] Register
* [ ] Login
* [ ] Refresh Token
* [ ] Logout
* [ ] Roles
* [ ] Permissions / Claims
* [ ] Authorization Policies
* [ ] User management
* [ ] Device tokens
* [ ] Notifications

---

# 🧪 PHASE 15 — Testing

لكل Domain:

```text
[ ] Happy Path
[ ] Validation
[ ] Not Found
[ ] Unauthorized
[ ] Forbidden
[ ] Duplicate
[ ] Invalid FK
[ ] Delete behavior
[ ] Pagination
```

---

# 📚 PHASE 16 — Documentation

* [ ] Swagger
* [ ] ERD update
* [ ] API documentation
* [ ] Business rules documentation
* [ ] README
* [ ] Deployment documentation

---

# 🚀 PHASE 17 — Deployment

* [ ] Production DB
* [ ] Connection String
* [ ] Environment Variables
* [ ] JWT configuration
* [ ] CORS
* [ ] Logging
* [ ] Error handling
* [ ] Migration strategy
* [ ] Deploy API
* [ ] Test production

---

# 🎯 ترتيب الشغل الفعلي

لو عايزني أختصرلك **كل الكلام فوق في Roadmap واحدة تمشي عليها بدون تفكير**:

```text
1. Fix Build
       ↓
2. Finalize Entity Model
       ↓
3. Create ALL EF Configurations
       ↓
4. Validate EF Model
       ↓
5. Create Business Migration
       ↓
6. Update Database
       ↓
7. Brand
       ↓
8. Product
       ↓
9. Warehouse
       ↓
10. Inventory / Transactions
       ↓
11. Customer
       ↓
12. SheetOffer
       ↓
13. HR
       ↓
14. BOM
       ↓
15. Purchasing / Orders
       ↓
16. Authentication / Authorization
       ↓
17. Testing
       ↓
18. Documentation
       ↓
19. Deployment
```

## ⭐ أهم حاجة تعملها دلوقتي

**ما تبدأش Features دلوقتي.**

أنت حاليًا في:

> **Entity / Database Modeling Phase**

فهدفك القريب جدًا هو:

```text
[ ] Build Green
[ ] Entity Model Final
[ ] Configurations Done
[ ] EF Model Valid
[ ] Migration Created
[ ] Database Updated
```

**لما الستة دول يبقوا `[x]`، ساعتها نعتبر Database/Entity Phase خلصت وننقل رسميًا لـ Application/Features.**

وده هيمنعك من التشتت؛ كل ما تخلص Phase **ما ترجعش لها** إلا لو ظهر Bug أو Requirement جديد.