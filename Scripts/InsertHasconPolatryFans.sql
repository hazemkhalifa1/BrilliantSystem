/* ============================================================================
   InsertHasconPolatryFans.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "Polatry" (JS-I poultry fans).

     1. Writes the supply voltage in the name of the 4 existing products.
     2. Updates their SellingPrice from the supplied list.
     3. Adds the 21 missing variants (HA-2089 .. HA-2109), price = 0.
     4. Fixes HA-2002 (JS-I-1100) description: air flow 37000 -> 34000.

     Brand        : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category     : Polatry (979C7052-144B-4998-B815-E1CE66DADDFA)
     ProductType  : 0 = FinalProduct

     JS-I-1530 exists in 380 V only; every other model has a 220 V and a
     380 V version, so the voltage is part of the name to keep them unique.

     Description format follows the rows already in the category.
     Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat   uniqueidentifier = '979C7052-144B-4998-B815-E1CE66DADDFA';  -- Polatry

/* ---------- 1) Existing rows: voltage in name + price list --------------- */
UPDATE dbo.Product SET Name = N'JS-I-1000 (380V)', ExternalCode = N'NPF-HA-JS-I-1000-380V', SellingPrice = 16190.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2001';
UPDATE dbo.Product SET Name = N'JS-I-1100 (380V)', ExternalCode = N'NPF-HA-JS-I-1100-380V', SellingPrice = 17140.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2002';
UPDATE dbo.Product SET Name = N'JS-I-1380 (380V)', ExternalCode = N'NPF-HA-JS-I-1380-380V', SellingPrice = 21510.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2003';
UPDATE dbo.Product SET Name = N'JS-I-1530 (380V)', ExternalCode = N'NPF-HA-JS-I-1530-380V', SellingPrice = 27440.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2004';

/* ---------- 2) Fix: JS-I-1100 described 37000 CMH (that is JS-I-1220) --- */
UPDATE dbo.Product
SET Description = N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1100
Dimension: 1100 × 1100 × 380 mm
Impeller Diameter: 1000 mm
Air flow: 34000 CMH
Motor: 750 W, (380/3/50)
Speed: 480 RPM',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2002';

/* ---------- 3) Missing variants ------------------------------------------ */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2089')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-300 (220V)', N'NPF-HA-JS-I-300-220V', 0, N'HA-2089', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-300
Dimension: 300 × 300 × 200 mm
Impeller Diameter: 200 mm
Air flow: 1000 CMH
Motor: 60 W, (220/1/50)
Speed: 1450 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2090')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-300 (380V)', N'NPF-HA-JS-I-300-380V', 0, N'HA-2090', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-300
Dimension: 300 × 300 × 200 mm
Impeller Diameter: 200 mm
Air flow: 1000 CMH
Motor: 60 W, (380/3/50)
Speed: 1450 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2091')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-400 (220V)', N'NPF-HA-JS-I-400-220V', 0, N'HA-2091', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-400
Dimension: 400 × 400 × 320 mm
Impeller Diameter: 300 mm
Air flow: 2500 CMH
Motor: 120 W, (220/1/50)
Speed: 1450 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2092')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-400 (380V)', N'NPF-HA-JS-I-400-380V', 0, N'HA-2092', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-400
Dimension: 400 × 400 × 320 mm
Impeller Diameter: 300 mm
Air flow: 2500 CMH
Motor: 120 W, (380/3/50)
Speed: 1450 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2093')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-500 (220V)', N'NPF-HA-JS-I-500-220V', 0, N'HA-2093', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-500
Dimension: 500 × 500 × 320 mm
Impeller Diameter: 400 mm
Air flow: 4500 CMH
Motor: 180 W, (220/1/50)
Speed: 1450 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2094')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-500 (380V)', N'NPF-HA-JS-I-500-380V', 0, N'HA-2094', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-500
Dimension: 500 × 500 × 320 mm
Impeller Diameter: 400 mm
Air flow: 4500 CMH
Motor: 180 W, (380/3/50)
Speed: 1450 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2095')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-600 (220V)', N'NPF-HA-JS-I-600-220V', 0, N'HA-2095', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-600
Dimension: 600 × 600 × 380 mm
Impeller Diameter: 500 mm
Air flow: 7000 CMH
Motor: 370 W, (220/1/50)
Speed: 960 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2096')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-600 (380V)', N'NPF-HA-JS-I-600-380V', 0, N'HA-2096', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-600
Dimension: 600 × 600 × 380 mm
Impeller Diameter: 500 mm
Air flow: 7000 CMH
Motor: 370 W, (380/3/50)
Speed: 960 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2097')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-700 (220V)', N'NPF-HA-JS-I-700-220V', 0, N'HA-2097', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-700
Dimension: 700 × 700 × 380 mm
Impeller Diameter: 600 mm
Air flow: 12000 CMH
Motor: 370 W, (220/1/50)
Speed: 960 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2098')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-700 (380V)', N'NPF-HA-JS-I-700-380V', 0, N'HA-2098', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-700
Dimension: 700 × 700 × 380 mm
Impeller Diameter: 600 mm
Air flow: 12000 CMH
Motor: 370 W, (380/3/50)
Speed: 960 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2099')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-800 (220V)', N'NPF-HA-JS-I-800-220V', 0, N'HA-2099', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-800
Dimension: 800 × 800 × 380 mm
Impeller Diameter: 700 mm
Air flow: 20000 CMH
Motor: 370 W, (220/1/50)
Speed: 600 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2100')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-800 (380V)', N'NPF-HA-JS-I-800-380V', 0, N'HA-2100', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-800
Dimension: 800 × 800 × 380 mm
Impeller Diameter: 700 mm
Air flow: 20000 CMH
Motor: 370 W, (380/3/50)
Speed: 600 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2101')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-900 (220V)', N'NPF-HA-JS-I-900-220V', 0, N'HA-2101', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-900
Dimension: 900 × 900 × 380 mm
Impeller Diameter: 800 mm
Air flow: 28000 CMH
Motor: 370 W, (220/1/50)
Speed: 600 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2102')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-900 (380V)', N'NPF-HA-JS-I-900-380V', 0, N'HA-2102', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-900
Dimension: 900 × 900 × 380 mm
Impeller Diameter: 800 mm
Air flow: 28000 CMH
Motor: 370 W, (380/3/50)
Speed: 600 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2103')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-1000 (220V)', N'NPF-HA-JS-I-1000-220V', 0, N'HA-2103', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1000
Dimension: 1000 × 1000 × 380 mm
Impeller Diameter: 900 mm
Air flow: 30000 CMH
Motor: 550 W, (220/1/50)
Speed: 480 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2104')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-1060 (220V)', N'NPF-HA-JS-I-1060-220V', 0, N'HA-2104', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1060
Dimension: 1060 × 1060 × 380 mm
Impeller Diameter: 900 mm
Air flow: 32000 CMH
Motor: 550 W, (220/1/50)
Speed: 480 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2105')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-1060 (380V)', N'NPF-HA-JS-I-1060-380V', 0, N'HA-2105', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1060
Dimension: 1060 × 1060 × 380 mm
Impeller Diameter: 900 mm
Air flow: 32000 CMH
Motor: 550 W, (380/3/50)
Speed: 480 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2106')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-1100 (220V)', N'NPF-HA-JS-I-1100-220V', 0, N'HA-2106', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1100
Dimension: 1100 × 1100 × 380 mm
Impeller Diameter: 1000 mm
Air flow: 34000 CMH
Motor: 750 W, (220/1/50)
Speed: 480 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2107')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-1220 (220V)', N'NPF-HA-JS-I-1220-220V', 0, N'HA-2107', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1220
Dimension: 1220 × 1220 × 380 mm
Impeller Diameter: 1100 mm
Air flow: 37000 CMH
Motor: 750 W, (220/1/50)
Speed: 480 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2108')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-1220 (380V)', N'NPF-HA-JS-I-1220-380V', 0, N'HA-2108', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1220
Dimension: 1220 × 1220 × 380 mm
Impeller Diameter: 1100 mm
Air flow: 37000 CMH
Motor: 750 W, (380/3/50)
Speed: 480 RPM', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2109')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'JS-I-1380 (220V)', N'NPF-HA-JS-I-1380-220V', 0, N'HA-2109', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: JS-I-1380
Dimension: 1380 × 1380 × 380 mm
Impeller Diameter: 1270 mm
Air flow: 44500 CMH
Motor: 1100 W, (220/1/50)
Speed: 480 RPM', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = @Cat
ORDER BY InternalCode;
