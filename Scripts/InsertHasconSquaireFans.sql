/* ============================================================================
   InsertHasconSquaireFans.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "Squaire" category (axial square fans, FZY series).

     1. Sets the SellingPrice of the 6 existing fans (HA-2005 .. HA-2010)
        to the supplied price list.
     2. Adds the 14 missing models taken from the performance table
        (380 V variants + 200 / 400-4 / 450-4 / 500-4 / 600-4 sizes).
        Models without a supplied price are inserted with 0.

     Brand        : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category     : Squaire (132844AD-091F-4053-89C5-77FA35B6D2C5)
     ProductType  : 0 = FinalProduct
     Prices       : selling only, purchase = 0

     Naming: existing rows keep their model name. When a model exists in both
     220 V and 380 V the voltage is appended, e.g. "FZY-300-FX-2 (380V)".

     Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand    uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat      uniqueidentifier = '132844AD-091F-4053-89C5-77FA35B6D2C5';  -- Squaire
DECLARE @Suffix   nvarchar(200) =
    N'
Fan ambient temperatures between [-30℃:60℃], relative humidity for less than 90%, Altitude less than 1000m.';

/* ---------- 1) Existing models: price list -------------------------------- */
UPDATE dbo.Product SET SellingPrice = 3960.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2005';  -- FZY-250-FX-2
UPDATE dbo.Product SET SellingPrice = 4460.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2006';  -- FZY-300-FX-2
UPDATE dbo.Product SET SellingPrice = 4370.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2007';  -- FZY-300-FX-4
UPDATE dbo.Product SET SellingPrice = 5550.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2008';  -- FZY-350-FX-2
UPDATE dbo.Product SET SellingPrice = 5435.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2009';  -- FZY-350-FX-4
UPDATE dbo.Product SET SellingPrice = 6645.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2010';  -- FZY-400-FX-2

/* ---------- 2) Missing models (price 0) ----------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2043')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-200-FX-2', N'AXS-HA-FZY-200-FX-2', 0, N'HA-2043', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-200-FX-2
Air flow: 1080 CMH
Static Pressure: 180 Pa
Motor: 70 W, (220/1/50)
Speed: 2650 RPM
Noise: 57 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2044')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-300-FX-2 (380V)', N'AXS-HA-FZY-300-FX-2-380V', 0, N'HA-2044', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-300-FX-2
Air flow: 3300 CMH
Static Pressure: 260 Pa
Motor: 140 W, (380/3/50)
Speed: 2550 RPM
Noise: 67 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2045')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-300-FX-4 (380V)', N'AXS-HA-FZY-300-FX-4-380V', 0, N'HA-2045', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-300-FX-4
Air flow: 2200 CMH
Static Pressure: 110 Pa
Motor: 80 W, (380/3/50)
Speed: 1400 RPM
Noise: 61 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2046')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-350-FX-2 (380V)', N'AXS-HA-FZY-350-FX-2-380V', 0, N'HA-2046', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-350-FX-2
Air flow: 4800 CMH
Static Pressure: 285 Pa
Motor: 420 W, (380/3/50)
Speed: 2350 RPM
Noise: 73 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2047')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-350-FX-4 (380V)', N'AXS-HA-FZY-350-FX-4-380V', 0, N'HA-2047', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-350-FX-4
Air flow: 3270 CMH
Static Pressure: 140 Pa
Motor: 120 W, (380/3/50)
Speed: 1400 RPM
Noise: 65 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2048')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-400-FX-2 (380V)', N'AXS-HA-FZY-400-FX-2-380V', 0, N'HA-2048', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-400-FX-2
Air flow: 6480 CMH
Static Pressure: 310 Pa
Motor: 580 W, (380/3/50)
Speed: 2350 RPM
Noise: 82 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2049')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-400-FX-4 (220V)', N'AXS-HA-FZY-400-FX-4-220V', 0, N'HA-2049', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-400-FX-4
Air flow: 4800 CMH
Static Pressure: 150 Pa
Motor: 190 W, (220/1/50)
Speed: 1420 RPM
Noise: 68 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2050')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-400-FX-4 (380V)', N'AXS-HA-FZY-400-FX-4-380V', 0, N'HA-2050', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-400-FX-4
Air flow: 4800 CMH
Static Pressure: 150 Pa
Motor: 180 W, (380/3/50)
Speed: 1400 RPM
Noise: 68 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2051')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-450-FX-4 (220V)', N'AXS-HA-FZY-450-FX-4-220V', 0, N'HA-2051', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-450-FX-4
Air flow: 5410 CMH
Static Pressure: 160 Pa
Motor: 280 W, (220/1/50)
Speed: 1450 RPM
Noise: 73 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2052')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-450-FX-4 (380V)', N'AXS-HA-FZY-450-FX-4-380V', 0, N'HA-2052', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-450-FX-4
Air flow: 5410 CMH
Static Pressure: 160 Pa
Motor: 210 W, (380/3/50)
Speed: 1450 RPM
Noise: 73 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2053')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-500-FX-4 (220V)', N'AXS-HA-FZY-500-FX-4-220V', 0, N'HA-2053', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-500-FX-4
Air flow: 8850 CMH
Static Pressure: 200 Pa
Motor: 370 W, (220/1/50)
Speed: 1400 RPM
Noise: 74 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2054')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-500-FX-4 (380V)', N'AXS-HA-FZY-500-FX-4-380V', 0, N'HA-2054', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-500-FX-4
Air flow: 8850 CMH
Static Pressure: 200 Pa
Motor: 280 W, (380/3/50)
Speed: 1350 RPM
Noise: 74 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2055')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-600-FX-4 (220V)', N'AXS-HA-FZY-600-FX-4-220V', 0, N'HA-2055', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-600-FX-4
Air flow: 13000 CMH
Static Pressure: 270 Pa
Motor: 750 W, (220/1/50)
Speed: 1400 RPM
Noise: 78 dB' + @Suffix, 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2056')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-600-FX-4 (380V)', N'AXS-HA-FZY-600-FX-4-380V', 0, N'HA-2056', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-600-FX-4
Air flow: 13000 CMH
Static Pressure: 260 Pa
Motor: 680 W, (380/3/50)
Speed: 1400 RPM
Noise: 78 dB' + @Suffix, 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT p.InternalCode, p.Name, p.ExternalCode, p.SellingPrice
FROM dbo.Product p
WHERE p.CategoryId = @Cat
ORDER BY p.InternalCode;
