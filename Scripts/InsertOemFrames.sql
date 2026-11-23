/* ============================================================================
   InsertOemFrames.sql
   ---------------------------------------------------------------------------
   OEM - "فريم" (Frames) for Wall mounted fans.

     Sizes taken from Wall Motor Star:
         355 / 400 / 450 / 500 / 560 / 630 / 785 / 1000      (8 items)

     Brand       : OEM (4C5AA9AA-FC23-4DC7-81DD-00B5C4D14C33)
     Category    : فريم (B7CB0FCC-D770-4200-8B65-8F4C3CC2E652)
     Type        : 1 = SparePart (same as the other OEM accessories)
     Price       : 0 (no price list supplied)
     Codes       : FRM-<size> (generated - no external list)

   Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = '4C5AA9AA-FC23-4DC7-81DD-00B5C4D14C33';  -- OEM
DECLARE @Cat   uniqueidentifier = 'B7CB0FCC-D770-4200-8B65-8F4C3CC2E652';  -- فريم

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-355')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 355', N'FRM-355', 1, N'FRM-355', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 355 mm. Brand: OEM.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-400')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 400', N'FRM-400', 1, N'FRM-400', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 400 mm. Brand: OEM.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-450')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 450', N'FRM-450', 1, N'FRM-450', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 450 mm. Brand: OEM.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-500')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 500', N'FRM-500', 1, N'FRM-500', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 500 mm. Brand: OEM.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-560')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 560', N'FRM-560', 1, N'FRM-560', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 560 mm. Brand: OEM.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-630')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 630', N'FRM-630', 1, N'FRM-630', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 630 mm. Brand: OEM.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-785')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 785', N'FRM-785', 1, N'FRM-785', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 785 mm. Brand: OEM.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'FRM-1000')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'فريم 1000', N'FRM-1000', 1, N'FRM-1000', 0, @Brand, GETDATE(),
            N'Frame for Wall mounted fan - size 1000 mm. Brand: OEM.', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT p.InternalCode, p.Name, p.ExternalCode, p.ProductType, p.SellingPrice
FROM dbo.Product p
WHERE p.CategoryId = @Cat
ORDER BY p.InternalCode;
