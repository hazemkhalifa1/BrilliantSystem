/* ============================================================================
   InsertHasconPortableFans.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "portable Fan" (SF-I series).

     1. Writes the supply voltage and the number of poles in the name of the
        two existing products (SF-I-3 / SF-I-4), e.g. "SF-I-3 (220V, 2P)".
        The pole count comes from the "Power" column of the performance table,
        where the value is written as <kW>-<poles> (e.g. 0.5-2 -> 2 poles).
     2. Adds the 14 missing variants (HA-2075 .. HA-2088) with price = 0
        (no price list supplied).

     Brand        : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category     : portable Fan (10C64053-A873-43DE-A663-29E6C1991BA9)
     ProductType  : 0 = FinalProduct

     External code pattern: PTF-HA-<model>-<voltage>-<poles>
     Description format follows the two existing rows.
     The table writes "/" in the Speed column for SF-I-3.5 and SF-I-4.5;
     those two are stored with "Rotation speed: -".

   Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat   uniqueidentifier = '10C64053-A873-43DE-A663-29E6C1991BA9';  -- portable Fan

/* ---------- 1) Existing rows: voltage + poles in the name ---------------- */
UPDATE dbo.Product
SET Name = N'SF-I-3 (220V, 2P)',
    ExternalCode = N'PTF-HA-SF-I-3-220V-2P',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2031';

UPDATE dbo.Product
SET Name = N'SF-I-4 (220V, 2P)',
    ExternalCode = N'PTF-HA-SF-I-4-220V-2P',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2032';

/* ---------- 2) Missing variants ------------------------------------------ */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2075')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-2 (220V, 2P)', N'PTF-HA-SF-I-2-220V-2P', 0, N'HA-2075', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-2
Air flow range: 1600 CMH
Rotation speed: 2800 RPM
Static pressure: 250 Pa
Power: 180 W - 2Pole, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2076')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-2.5 (220V, 2P)', N'PTF-HA-SF-I-2.5-220V-2P', 0, N'HA-2076', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-2.5
Air flow range: 2800 CMH
Rotation speed: 2800 RPM
Static pressure: 300 Pa
Power: 300 W - 2Pole, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2077')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-2.5 (380V, 2P)', N'PTF-HA-SF-I-2.5-380V-2P', 0, N'HA-2077', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-2.5
Air flow range: 2800 CMH
Rotation speed: 2800 RPM
Static pressure: 300 Pa
Power: 300 W - 2Pole, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2078')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-3 (220V, 4P)', N'PTF-HA-SF-I-3-220V-4P', 0, N'HA-2078', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-3
Air flow range: 2200 CMH
Rotation speed: 1450 RPM
Static pressure: 110 Pa
Power: 150 W - 4Pole, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2079')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-3 (380V, 4P)', N'PTF-HA-SF-I-3-380V-4P', 0, N'HA-2079', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-3
Air flow range: 2200 CMH
Rotation speed: 1450 RPM
Static pressure: 110 Pa
Power: 150 W - 4Pole, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2080')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-3 (380V, 2P)', N'PTF-HA-SF-I-3-380V-2P', 0, N'HA-2080', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-3
Air flow range: 4000 CMH
Rotation speed: 2800 RPM
Static pressure: 390 Pa
Power: 500 W - 2Pole, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2081')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-3.5 (220V, 2P)', N'PTF-HA-SF-I-3.5-220V-2P', 0, N'HA-2081', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-3.5
Air flow range: 4500 CMH
Rotation speed: -
Static pressure: 300 Pa
Power: 500 W - 2Pole, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2082')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-4 (220V, 4P)', N'PTF-HA-SF-I-4-220V-4P', 0, N'HA-2082', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-4
Air flow range: 4900 CMH
Rotation speed: 1450 RPM
Static pressure: 310 Pa
Power: 500 W - 4Pole, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2083')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-4 (380V, 4P)', N'PTF-HA-SF-I-4-380V-4P', 0, N'HA-2083', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-4
Air flow range: 4900 CMH
Rotation speed: 1450 RPM
Static pressure: 310 Pa
Power: 500 W - 4Pole, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2084')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-4 (380V, 2P)', N'PTF-HA-SF-I-4-380V-2P', 0, N'HA-2084', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-4
Air flow range: 7300 CMH
Rotation speed: 2800 RPM
Static pressure: 710 Pa
Power: 1200 W - 2Pole, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2085')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-4.5 (220V, 4P)', N'PTF-HA-SF-I-4.5-220V-4P', 0, N'HA-2085', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-4.5
Air flow range: 7000 CMH
Rotation speed: -
Static pressure: 350 Pa
Power: 550 W - 4Pole, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2086')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-5 (220V, 4P)', N'PTF-HA-SF-I-5-220V-4P', 0, N'HA-2086', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-5
Air flow range: 9960 CMH
Rotation speed: 1450 RPM
Static pressure: 460 Pa
Power: 1100 W - 4Pole, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2087')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-5 (380V, 4P)', N'PTF-HA-SF-I-5-380V-4P', 0, N'HA-2087', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-5
Air flow range: 9960 CMH
Rotation speed: 1450 RPM
Static pressure: 460 Pa
Power: 1100 W - 4Pole, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2088')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'SF-I-6 (380V, 4P)', N'PTF-HA-SF-I-6-380V-4P', 0, N'HA-2088', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: SF-I-6
Air flow range: 14460 CMH
Rotation speed: 1450 RPM
Static pressure: 500 Pa
Power: 1800 W - 4Pole, (380/3/50)', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = @Cat
ORDER BY InternalCode;
