# Brilliant System — Full Project Audit Report

التاريخ: 2026-08-20 — فحص شامل للطبقات الأربع (API / Application / Infrastructure / Domain)

---

## 0. الملخص (TL;DR)

| القسم | الحالة |
|---|---|
| API Auth | **مفيش أي Endpoint للـ Login/Register/Refresh** — كل الهاندلرز موجودين لكن مفيش Controller يفضحهم، وكل الكونترولرات محتاجة JWT. يعني **الـ API كله غير قابل للاستخدام على الحقيقة** |
| Accounts | الكينونتات موجودة + سد العملية شغال، لكن **مفيش Queries ولا Controller**، و `CreateAccount` command فيه bug بيعمل throw حتى بعد النجاح، و `UpdateAccount` بيعمل `NotImplementedException`، و `DeleteAccount` **فاضي (مش هاندلر أصلًا)** |
| الجيل الجديد للأكواد | `AccountService.CreateAccountAsync` بيحسب الكود بمعادلة `leafSeq + (10 * level)` **وهي غلط مع نظام ترقيم الشارت (الدمج)** |
| Database | جداول `JournalEntry`, `JournalEntryLine` **مش موجودة** رغم وجود الكينونتات والـ enums |
| Security | كلمة سر الـ admin بتتعمل reset على كل startup + CORS مفتوح كليًا + JWT secret placeholder |
| Build | ✅ يبني بدون أخطاء (7 warnings فقط، أغلبها nullable قديمة) |

---

## 1. 🔴 Critical — Auth غير قابل للوصول إطلاقًا

**الحقائق:**
- مفيش `AuthController` / `AccountController` في `API/Controllers` (18 كونترولر، مفيش منهم Auth).
- كل الـ feature جاهز في Application: `RegisterCommand`, `LoginQuery`, `RefreshTokenQuery`, `RevokeRefreshTokenCommand` (+ hهاندلرز + Validator).
- `BaseAPIController` فيه `[Authorize]` على مستوى الكلاس (`BaseAPIController.cs:8`) — يعني حتى لو ضفت AuthController لازم `[AllowAnonymous]` على login/register.
- مفيش أي `[AllowAnonymous]` في المشروع كله.

**النتيجة:** مستحيل تاخد Bearer token → كل endpoint في المشروع (الـ 18 كونترولر) غير قابل للوصول.

### Bugs في Auth نفسها:
1. **Lockout معطّل** — `IdentityServiceExtensions` بيظبط 5 محاولات/5 دقايق، لكن `LoginQueryHandler:31` بيستخدم `CheckPasswordAsync` و `SignInManager` مش مسجّل أصلًا → الحماية من brute force ميتة.
2. **`RegisterCommandHandler:53`** — ناتج `AddToRoleAsync(Roles.User)` **مش متجاهل** → لو فشل الـ role، اليوزر بيتعمل بلا دور وبياخد توكنز.
3. **`createdByIp` دايماً `null`** (من كل الـ handlers) → كل refresh token بيتبدأ بـ `"unknown"`، ولا في أي مقارنة IP عند التحديث.
4. **Refresh token reuse** — الكود عند `JwtTokenService.cs:73-78` فيه كومنت "flag the user for review" لكن **التنفيذ ناقص**: مجرد 401 بدون أي family revocation أو flagging.
5. **مفيش** Email confirmation / Forgot password / Reset password / Change password في أي مكان (فقط الـ seeder بيعمل reset).

---

## 2. 🔴 Accounts — Feature ناقص ومش شغال صح

### الموجود:
`Application/Features/Accounts/Commands/` فيه 3 أوامر فقط: `Create`, `Update`, `Delete`. **مفيش أي Queries** (لا GetAll ولا GetById ولا chart/هستري).

### Bugs مؤكدة (قريتها بنفسي):
1. **`CreateAccountCommandHandler.cs:27-33`** — `AccountService.CreateAccountAsync` بيرفّع `CompleteAsync` جواه، وبعدها الهاندلر بيرفّع `_unitOfWork.CompleteAsync()` تاني → الرجوع `0` → **بيعمل throw "Failed to create Account" حتى وهو نجح**. السطر 35-40 (الـ DTO) **مستحيل يتنفذ**.
2. **`UpdateAccountCommandHandler.cs:38`** — بعد نجاح التحديث **بيعمل `throw new NotImplementedException()`** → دايماً 500. كمان `Acc.Name = request.Name` بس، أي حاجة تانية immutable.
3. **`DeleteAccountCommandHandler.cs`** — **فاضي**: class internal بدون أي `IRequestHandler` → لو اتبعت لازم يعمل runtime error. **الـ delete غير موجود أصلاً.**
4. **`CreateAccountCommandValidator.cs`** — `AccountType.NotEmpty()` بيكره `AccountType.Assets` (قيمته 0) لأنه `Empty()` في FluentValidation → **ممنوع تعمل Assets account**! (و Assets هو النوع المستخدم لـ Bank/BankAccount/Customer).
5. كل الاستثناءات `new Exception(...)` → بيرجّع 500 بدل 400/404/409 (`UpdateAccountCommandHandler.cs:26`, `AccountService.cs:29/52/64`).
6. Typos: `PearntCode` بدل `ParentCode`, `Leval` بدل `Level`, `isleave` بدل `IsLeaf`, والكينونت `PearntAccountId`.

### Gaps:
- الـ DTO `AccountDto` فيه `Id/Code/Name/Children` فقط — **بيفقد `Level`, `IsLeaf`, `Type`**.
- `GetAccountBranch` و `GetChartAsync` **مفيش أي حد بيستدعيهم** (dead code).
- مفيش Cadence للـ invariants (level = parent.Level+1، الأب مش هو ده IsLeaf، إلخ).

---

## 3. 🔴 AccountService — Logic خطأ في توليد الأكواد

### المشكلة الجوهرية (`AccountService.cs:42`):
```csharp
Code = leafSeq + (10 * level)
```
نظام الترقيم الفعلي في الشارت هو **الدمج (Concatenation)**:
- الأبناء تحت الأب level-3 `311` = `1311, 2311, 3311...330311` (أي `[seq]+[parentCode]`)
- code جديد لازم يكون `331311`
- لكن المعادلة هتدي: `330311 + 40 = 330351` — **غلط، وبيقع في فضاء الأكواد العالمي ويصطدم**

والأخطر:
- `Query(a => a.Code == pearntCode)` (سطر 24) — البحث بالأب على **Code عالمي غير فريد**. أثبت من البيانات إن في تكرار: كود `1111` موجود كـ level-3 (`Advances to Subcontractors`) وكـ level-4 (`Cash On Hand (EGP)`) → `FirstOrDefaultAsync` هياخد واحد عشوائي.
- **Race condition**: `leafSeq` بيُقرأ وبعدين يُحفظ من غير lock → اتنين concurrent تحت نفس الأب هياخدوا نفس الكود.
- `CreateBankCommandHandler:32` **بيرمي الـ Guid الراجع** → `Bank.AccountId` مش بيتحط أبدًا → العلاقة Bank↔Account ضايعة.
- `CreateCustomerCommandHandler:44-46` بيبني 3 حسابات تحت `311/511/312` — والأب `312` (Trade Receivables أصلًا) وهو parent لـ Liabilities — **mix أنواع غلط**، والـ IDs الراجعة مهملة.

---

## 4. 🟠 Database / Domain

### مشاكل مؤكدة:
1. **`JournalEntry` و `JournalEntryLine` — الجدولين مش موجودين**. عندك الكينونتات + `JournalEntrySource/Status` enums، لكن: لا DbSet ولا Configuration ولا Migration. كل نظام اليوميات **dead code**.
2. **`OrderItem.cs`** — `AddOrderId` و `ReleaseOrderId` **الاتنين required** رغم أن الـ item ليه نوع واحد بس → item تبع PurchaseOrder مستحيل يتعمل من غير ReleaseOrder و AddOrder.
3. **Ghost navigation defaults** — `OrderItem.Product = new Product()`, `BOMList.FinalProduct = new Product()`, `SheetOffer.TechEngineer = new Employee()` على FKs غير nullable → خطر EF يعمل INSERT لكائنات وهمية بـ `Guid.Empty`.
4. **`ManufacturingOrder.BOMListId`** — عمود موجود في migration من غير FK constraint. و `BOMListConfigration.cs` بيظبط علاقة `FinalProduct` **مرتين** (one-to-many + one-to-one).
5. **Typos مؤكدة:**
   - `PearntAccountId` / `PearntAccount` → في الكينونت + الـ DB column + migration + seeder + service ♂
   - ملف `BOMListConfigration.cs` (Configration) و `CastomerConfiguration.cs`
   - `Milatery` في `LeaveReason.cs` (Military)
   - `Interior` في `EmployeeLevels.cs` (مش داخل Intern)
   - `SupplierDetalisDto` + `GetProductWarehouseByIdQurey`/`GatProductWarehousesById`.
6. **Dead enums**: `JournalEntryStatus`, `JournalEntrySource` (مفيش جدول بيستخدمهم).

---

## 5. 🟠 API — تناقضات وسخونة

1. **مفيش Auth endpoints** → أنظمة الأمن كله شغال بس معزول (أخطر حاجة في الطبقة دي).
2. **`DbInitializer.cs:39-47`** — **كل ما الـ app يشتغل بيعمل reset لكلمة سر الـ admin إلى `P@ssw0rd`** — لو admin غيّر الباسورد هيترجع للضعيفة عند كل startup. الـ account الجديد كمان بيتعمل بـ `P@ssw0rd` fix.
3. `Program.cs` — مفيش `UseHttpsRedirection()`, CORS `AllowAll` مفتوح (سطر 51-55), مفيش rate limiting / health checks.
4. Type/Contract mismatchs:
   - `ProductsController.GetProductCardById` بيعلن `ApiResponse<ProductDto>` ويعمل `ApiResponse<ProductCardDto>`.
   - `WarehousesController` — 3 مقاطع بنوع DTO غلط.
   - `Delete` بيرجّع `ApiResponse<bool>` (4 كونترولرات) وباقي بتقوم `ApiResponse<Unit>`.
5. Routes مش موحدة: `api/Brand` مفردة / `api/Banks` جمع، `api/Department` / `api/Customers`.
6. `ApplicationServiceExtensions.cs` أنا فالطاقة البنفسجية لما ضفنا الـ ILogger — لسه شغال بس مش typed.

---

## 6. 🟡 Build / الـ DI

- **الـ build ينجح** (0 errors). الـ Agent ادّعى الـ compile break بخصوص `Bank.Code` لكن **ده اتصلّح بالفعل** — `BankDto.cs` دلوقتي بيعتمد `b.Name` بس. ✅
- الـ warning المعروف: `DeleteWarehouseCommandHandler` فيه `ILogger` غير معيّن (nullable) — قديم، مش مُصلّح.
- **`Application.csproj`** يمسك:
  - `Microsoft.Extensions.Hosting.Abstractions` **10.0.11** على مشروع net8.0 (باقي كل الحزم 8.0.11) → multi-version للمرة الأولى.
  - `Microsoft.AspNetCore.Http` **2.2.2** — قديمة جداً وغير لازمة تحت FrameworkReference.
- `<Folder Include="Features\Transactions\Commands\CreateTransaction" />` — **فولدر مش موجود** (dangling reference).

---

## 7. قائمة باللي محتاج يتعمل (مرتب بالأولوية)

### 🔴 Priority 1 — نشغّل المنتج
1. **بِناء `AuthController`** بعملية `[AllowAnonymous]` على `POST api/Auth/register`, `POST api/Auth/login`, `POST api/Auth/refresh`, `POST api/Auth/revoke`. الهاندلرز كلهم جاهزين.
2. **إصلاح `CreateAccountCommandHandler`** — شيل الـ `CompleteAsync` الثاني والـ throw الخاطئ (حل الكود: خلي الخدمة ترجّع الـ DTO أو سيبها ترجّع بعد نجاح واحد).
3. **إصلاح `UpdateAccountCommandHandler`** — شيل `NotImplementedException` ورجّع DTO.
4. **بناء `DeleteAccountCommandHandler`** الفاضي حقيقي (بيرفّع delete + الـ check اذا للأب ليه أبناء).

### 🟠 Priority 2 — صحّة Logic
5. **إصلاح توليد الأكواد** في `AccountService` ليعتمد **الدمج**: `[seq][parentCode]`، + lock/unique index على `(Code, Level)` لمنع race، + `parent.Level == level-1` check.
6. **ربط `Bank.AccountId`** بالـ Guid الراجع في `CreateBank`.
7. **تصحيح Parent الثنائي في `CreateCustomer`** (ابديل لا ينفع 312 لـ Liabilities بدون التحقق إن الأب فعلاً في الذراع الصحيحة).
8. **إصلاح الـ `AccountDto`** ليضيف `Level`, `IsLeaf`, `Type` + إظهار Queries لـ Accounts (GetAll/GetById/Chart).

### 🟠 Priority 3 — Security / Infrastructure
9. **إيقاف password reset في `DbInitializer`** وإزالة `P@ssw0rd` الثابتة (كلمة سر عشوائية + console log مرة واحدة).
10. **CORS مقيد** + `UseHttpsRedirection` + JWT secret من env variable.
11. **تثبيت lockout** (سجّل `SignInManager` وقم استخدامه في login) + تنفيذ reuse detection فعلًا في `RefreshAccessTokenAsync`.

### 🟡 Priority 4 — DB / نظافة
12. **خلق جِدولة `JournalEntry`/`JournalEntryLine`** (DbSet + Configs + Migration) أو اختيار حذفهم إذا مش لازمين.
13. **إصلاح `OrderItem`** (AddOrderId/ReleaseOrderId → nullable، اختر type واحد بس).
14. **إصلاح الـ ghost nav defaults** (`= new()` على غير nullable) في OrderItem/BOMList/SheetOffer.
15. إصلاح الـ typos + توحيد الـ routes + تثبيت DTO generics + مسح الحزم القديمة.
16. إضافة Migrations لكل الـ Domain entities غير المميبنة (ManufacturingOrder FK, الانت.)

---

*الجميع من أعمل فحص فعلي للكود والبيانات (الـ xlsx/CSV) — مش مجرد تخمين. الـ build نجح بعد آخر تعديل.*