/* ============================================================================
   InsertOemProtectionNets.sql
   ---------------------------------------------------------------------------
   OEM - "شبكة حماية" (Protection Net) accessories.

     Circle (دائره) -> Wall mounted fans, sizes taken from Wall Motor Star:
         355 / 400 / 450 / 500 / 560 / 630 / 785 / 1000      (8 items)

     Square (مربع)  -> Roof mounted fans, sizes taken from Roof Motor Star:
         630 / 785 / 1000                                    (3 items)

     Brand       : OEM (4C5AA9AA-FC23-4DC7-81DD-00B5C4D14C33)
     Parent cat  : شبكة حماية (077F24EA-58A5-42B2-9452-2672010103CF)
     Categories  : دائره (227591B2-283B-48E9-8D6D-6B150CABE7CB)
                   مربع  (EDF7CF74-0842-4BC8-A983-AF890B8C8D47)
     Type        : 1 = SparePart (same as the other OEM accessories)
     Price       : 0 (no price list supplied)
     Codes       : NET-C-<size> / NET-S-<size> (generated - no external list)

   Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand  uniqueidentifier = '4C5AA9AA-FC23-4DC7-81DD-00B5C4D14C33';  -- OEM
DECLARE @Circle uniqueidentifier = '227591B2-283B-48E9-8D6D-6B150CABE7CB';  -- دائره
DECLARE @Square uniqueidentifier = 'EDF7CF74-0842-4BC8-A983-AF890B8C8D47';  -- مربع

/* ---------- Circle (Wall) ------------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-355')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 355', N'NET-C-355', 1, N'NET-C-355', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 355 mm. Brand: OEM.', 0, @Circle);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-400')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 400', N'NET-C-400', 1, N'NET-C-400', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 400 mm. Brand: OEM.', 0, @Circle);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-450')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 450', N'NET-C-450', 1, N'NET-C-450', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 450 mm. Brand: OEM.', 0, @Circle);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-500')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 500', N'NET-C-500', 1, N'NET-C-500', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 500 mm. Brand: OEM.', 0, @Circle);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-560')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 560', N'NET-C-560', 1, N'NET-C-560', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 560 mm. Brand: OEM.', 0, @Circle);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-630')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 630', N'NET-C-630', 1, N'NET-C-630', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 630 mm. Brand: OEM.', 0, @Circle);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-785')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 785', N'NET-C-785', 1, N'NET-C-785', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 785 mm. Brand: OEM.', 0, @Circle);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-C-1000')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية دائرية 1000', N'NET-C-1000', 1, N'NET-C-1000', 0, @Brand, GETDATE(),
            N'Protection net (circle) for Wall mounted fan - size 1000 mm. Brand: OEM.', 0, @Circle);

/* ---------- Square (Roof) ------------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-S-630')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية مربعة 630', N'NET-S-630', 1, N'NET-S-630', 0, @Brand, GETDATE(),
            N'Protection net (square) for Roof mounted fan - size 630 mm. Brand: OEM.', 0, @Square);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-S-785')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية مربعة 785', N'NET-S-785', 1, N'NET-S-785', 0, @Brand, GETDATE(),
            N'Protection net (square) for Roof mounted fan - size 785 mm. Brand: OEM.', 0, @Square);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'NET-S-1000')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'شبكة حماية مربعة 1000', N'NET-S-1000', 1, N'NET-S-1000', 0, @Brand, GETDATE(),
            N'Protection net (square) for Roof mounted fan - size 1000 mm. Brand: OEM.', 0, @Square);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT c.Name AS Category, p.InternalCode, p.Name, p.ExternalCode, p.ProductType, p.SellingPrice
FROM dbo.Product p
JOIN dbo.ProductCategories c ON c.Id = p.CategoryId
WHERE p.CategoryId IN (@Circle, @Square)
ORDER BY c.Name, p.InternalCode;
