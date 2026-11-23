/* ============================================================================
   InsertSonnigerDesign.sql
   ---------------------------------------------------------------------------
   Sonniger - "Sonniger Design" series (Made in Egypt).

     1. Adds 6 new "Sonniger Design" air curtains (SO-2006 .. SO-2011).
     2. Fixes the description of SO-2005 (see below).

     Prices of the 5 existing Guard products (SO-2001 .. SO-2005) are NOT
     modified by this script.

     Brand          : Sonniger  (60518D87-80BA-46A0-9C80-5D00FB8CBD7E)
     Category       : "Sonniger Design" (new, under the Sonniger brand)
     ProductType    : 0 = FinalProduct
     PurchasePrice  : 0 (not supplied)
     External codes : derived from the model following the existing
                      AC-GUARD-xxx pattern (replace with the real factory
                      codes when available).

   Also fixes an existing data bug: SO-2005 (Guard Pro 200 C) had a copy of
   the Guard Pro 150 C description.

   Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = '60518D87-80BA-46A0-9C80-5D00FB8CBD7E';  -- Sonniger
DECLARE @Cat   uniqueidentifier;

/* ---------- Category: Sonniger Design ------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.ProductCategories WHERE Name = N'Sonniger Design' AND BrandId = @Brand)
BEGIN
    SET @Cat = NEWID();
    INSERT INTO dbo.ProductCategories (Id, Name, BrandId, CreatedAt)
    VALUES (@Cat, N'Sonniger Design', @Brand, GETDATE());
END
ELSE
    SET @Cat = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'Sonniger Design' AND BrandId = @Brand);

/* ---------- Shared description prefix ------------------------------------- */
DECLARE @Head nvarchar(max) =
    N'Supply Only commercial air curtain C/W limit switch.  Brand: Sonniger Design (Made in Egypt).  ';

/* ---------- 1) 4P series (0.37 kW motors) --------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'SO-2006')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'Sonniger Design 1.5m 4P', N'AC-DESIGN-150C-4P', 0, N'SO-2006', 0, @Brand, GETDATE(),
            @Head + N'Model: Sonniger Design 150 C-4P  Width: 1.5 m, Air curtain flow rate: 12210 m3/h  AC Motor Power: 2 x 0.37 kW (Gammak or equivalent)  Supply Voltage: 220/1/50',
            54900.00, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'SO-2007')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'Sonniger Design 2m 4P', N'AC-DESIGN-200C-4P', 0, N'SO-2007', 0, @Brand, GETDATE(),
            @Head + N'Model: Sonniger Design 200 C-4P  Width: 2 m, Air curtain flow rate: 18315 m3/h  AC Motor Power: 3 x 0.37 kW (Gammak or equivalent)  Supply Voltage: 220/1/50',
            63100.00, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'SO-2008')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'Sonniger Design 2.5m 4P', N'AC-DESIGN-250C-4P', 0, N'SO-2008', 0, @Brand, GETDATE(),
            @Head + N'Model: Sonniger Design 250 C-4P  Width: 2.5 m, Air curtain flow rate: 24420 m3/h  AC Motor Power: 4 x 0.37 kW (Gammak or equivalent)  Supply Voltage: 220/1/50',
            72800.00, @Cat);

/* ---------- 2) 2P series (1.1 kW motors) ---------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'SO-2009')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'Sonniger Design 1.5m 2P', N'AC-DESIGN-150C-2P', 0, N'SO-2009', 0, @Brand, GETDATE(),
            @Head + N'Model: Sonniger Design 150 C-2P  Width: 1.5 m, Air curtain flow rate: 16880 m3/h  AC Motor Power: 2 x 1.1 kW (Gammak or equivalent)  Supply Voltage: 220/1/50',
            56400.00, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'SO-2010')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'Sonniger Design 2m 2P', N'AC-DESIGN-200C-2P', 0, N'SO-2010', 0, @Brand, GETDATE(),
            @Head + N'Model: Sonniger Design 200 C-2P  Width: 2 m, Air curtain flow rate: 25320 m3/h  AC Motor Power: 3 x 1.1 kW (Gammak or equivalent)  Supply Voltage: 220/1/50',
            64600.00, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'SO-2011')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'Sonniger Design 2.5m 2P', N'AC-DESIGN-250C-2P', 0, N'SO-2011', 0, @Brand, GETDATE(),
            @Head + N'Model: Sonniger Design 250 C-2P  Width: 2.5 m, Air curtain flow rate: 33760 m3/h  AC Motor Power: 4 x 1.1 kW (Gammak or equivalent)  Supply Voltage: 220/1/50',
            74300.00, @Cat);

/* ---------- 4) Fix: SO-2005 described the Guard Pro 150 C ----------------- */
UPDATE dbo.Product
SET Description = N'Supply Only commercial air curtain C/W limit switch.  Brand: Sonniger (Made in Poland - Totally Imported).  '
                + N'Model: Guard Pro 200 C  Width: 2 m, Air flow: 9200 m3/h  AC Motor Power: 0.75 kW, Supply Voltage: 230/1/50  '
                + N'Rated current: 3.6 A  Weight: 51 KG, IP: 54  '
                + N'Optional: Automatic control including panel comfort, magnetic door switch & BMS',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'SO-2005';

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT p.InternalCode, p.ExternalCode, p.Name, p.ProductType,
       c.Name AS Category, p.PurchasePrice, p.SellingPrice
FROM dbo.Product p
LEFT JOIN dbo.ProductCategories c ON c.Id = p.CategoryId
WHERE p.BrandId = @Brand
ORDER BY p.InternalCode;
