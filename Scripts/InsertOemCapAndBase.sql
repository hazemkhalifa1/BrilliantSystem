/* ============================================================================
   InsertOemCapAndBase.sql
   ---------------------------------------------------------------------------
   OEM - "كاب" (Cap) and "قاعده" (Base) for Roof mounted fans.

     The two categories do not exist yet, so they are created under the OEM
     brand at root level (same level as فريم / جليه / سوسته ...).

     Sizes taken from Roof Motor Star: 630 / 785 / 1000      (3 + 3 items)

     Brand       : OEM (4C5AA9AA-FC23-4DC7-81DD-00B5C4D14C33)
     Categories  : كاب  (created if missing)
                   قاعده (created if missing)
     Type        : 1 = SparePart (same as the other OEM accessories)
     Price       : 0 (no price list supplied)
     Codes       : CAP-<size> / BASE-<size> (generated - no external list)

   Idempotent: categories are matched by Name + Brand, products by InternalCode.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = '4C5AA9AA-FC23-4DC7-81DD-00B5C4D14C33';  -- OEM

/* ---------- 1) Categories ------------------------------------------------ */

DECLARE @CapCat uniqueidentifier;
SELECT @CapCat = Id FROM dbo.ProductCategories WHERE Name = N'كاب' AND BrandId = @Brand;
IF @CapCat IS NULL
BEGIN
    SET @CapCat = NEWID();
    INSERT INTO dbo.ProductCategories (Id, Name, BrandId, CreatedAt)
    VALUES (@CapCat, N'كاب', @Brand, GETDATE());
END

DECLARE @BaseCat uniqueidentifier;
SELECT @BaseCat = Id FROM dbo.ProductCategories WHERE Name = N'قاعده' AND BrandId = @Brand;
IF @BaseCat IS NULL
BEGIN
    SET @BaseCat = NEWID();
    INSERT INTO dbo.ProductCategories (Id, Name, BrandId, CreatedAt)
    VALUES (@BaseCat, N'قاعده', @Brand, GETDATE());
END

/* ---------- 2) Cap (Roof) ------------------------------------------------ */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'CAP-630')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'كاب 630', N'CAP-630', 1, N'CAP-630', 0, @Brand, GETDATE(),
            N'Cap for Roof mounted fan - size 630 mm. Brand: OEM.', 0, @CapCat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'CAP-785')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'كاب 785', N'CAP-785', 1, N'CAP-785', 0, @Brand, GETDATE(),
            N'Cap for Roof mounted fan - size 785 mm. Brand: OEM.', 0, @CapCat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'CAP-1000')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'كاب 1000', N'CAP-1000', 1, N'CAP-1000', 0, @Brand, GETDATE(),
            N'Cap for Roof mounted fan - size 1000 mm. Brand: OEM.', 0, @CapCat);

/* ---------- 3) Base (Roof) ----------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'BASE-630')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'قاعده 630', N'BASE-630', 1, N'BASE-630', 0, @Brand, GETDATE(),
            N'Base for Roof mounted fan - size 630 mm. Brand: OEM.', 0, @BaseCat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'BASE-785')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'قاعده 785', N'BASE-785', 1, N'BASE-785', 0, @Brand, GETDATE(),
            N'Base for Roof mounted fan - size 785 mm. Brand: OEM.', 0, @BaseCat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'BASE-1000')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'قاعده 1000', N'BASE-1000', 1, N'BASE-1000', 0, @Brand, GETDATE(),
            N'Base for Roof mounted fan - size 1000 mm. Brand: OEM.', 0, @BaseCat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT c.Name AS Category, p.InternalCode, p.Name, p.ExternalCode, p.ProductType, p.SellingPrice
FROM dbo.Product p
JOIN dbo.ProductCategories c ON c.Id = p.CategoryId
WHERE p.CategoryId IN (@CapCat, @BaseCat)
ORDER BY c.Name, p.InternalCode;

SELECT c.Name AS Category, CONVERT(varchar(36), c.Id) AS Id
FROM dbo.ProductCategories c
WHERE c.BrandId = @Brand AND c.Name IN (N'كاب', N'قاعده')
ORDER BY c.Name;
