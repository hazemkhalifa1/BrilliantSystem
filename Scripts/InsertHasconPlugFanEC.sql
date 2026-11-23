/* ============================================================================
   InsertHasconPlugFanEC.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "plug fan (EC)" (EC series, EC motors).

     1. Updates the SellingPrice of the 5 existing products from the list.
     2. Fixes HA-2026 (EC630A1) description: air flow 20710 -> 20100.
     3. Adds the 14 missing models (HA-2110 .. HA-2123), price = 0.

     Brand        : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category     : plug fan (EC) (DE8BC685-99C1-4BB2-8F95-C40724538CB8)
     ProductType  : 0 = FinalProduct

     Names stay as the model number (each model has a single supply voltage).
     Voltage 230 V -> (220/1/50), 380 V -> (380/3/50), matching the existing
     rows. Description format follows the 5 rows already in the category.

     Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat   uniqueidentifier = 'DE8BC685-99C1-4BB2-8F95-C40724538CB8';  -- plug fan (EC)

/* ---------- 1) Existing rows: price list --------------------------------- */
UPDATE dbo.Product SET SellingPrice =  26280.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2022';  -- EC355A1
UPDATE dbo.Product SET SellingPrice =  28155.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2023';  -- EC400B1
UPDATE dbo.Product SET SellingPrice = 106090.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2024';  -- EC450C1
UPDATE dbo.Product SET SellingPrice = 109035.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2025';  -- EC560C1
UPDATE dbo.Product SET SellingPrice = 101025.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2026';  -- EC630A1

/* ---------- 2) Fix: EC630A1 described 20710 CMH (that is EC560C1) ------- */
UPDATE dbo.Product
SET Description = N'Brand: Hascon Agent, Totally imported.
Model: EC630A1
Air flow: 20100 CMH
Static Pressure: 1000 Pa
Motor: 3850 W, (380/3/50)
Speed: 1380 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2026';

/* ---------- 3) Missing models -------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2110')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC133A1', N'ECF-HA-EC133A1', 0, N'HA-2110', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC133A1
Air flow: 5220 CMH
Static Pressure: 450 Pa
Motor: 88 W, (220/1/50)
Speed: 500 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2111')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC175A1', N'ECF-HA-EC175A1', 0, N'HA-2111', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC175A1
Air flow: 5030 CMH
Static Pressure: 880 Pa
Motor: 166 W, (220/1/50)
Speed: 800 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2112')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC190A1', N'ECF-HA-EC190A1', 0, N'HA-2112', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC190A1
Air flow: 4230 CMH
Static Pressure: 810 Pa
Motor: 150 W, (220/1/50)
Speed: 750 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2113')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC225A1', N'ECF-HA-EC225A1', 0, N'HA-2113', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC225A1
Air flow: 3060 CMH
Static Pressure: 650 Pa
Motor: 215 W, (220/1/50)
Speed: 1455 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2114')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC250A1', N'ECF-HA-EC250A1', 0, N'HA-2114', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC250A1
Air flow: 3170 CMH
Static Pressure: 800 Pa
Motor: 295 W, (220/1/50)
Speed: 1505 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2115')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC310A1', N'ECF-HA-EC310A1', 0, N'HA-2115', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC310A1
Air flow: 2710 CMH
Static Pressure: 1250 Pa
Motor: 1510 W, (380/3/50)
Speed: 5935 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2116')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC320A1', N'ECF-HA-EC320A1', 0, N'HA-2116', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC320A1
Air flow: 2730 CMH
Static Pressure: 600 Pa
Motor: 355 W, (220/1/50)
Speed: 2150 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2117')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC320B1', N'ECF-HA-EC320B1', 0, N'HA-2117', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC320B1
Air flow: 3250 CMH
Static Pressure: 900 Pa
Motor: 655 W, (220/1/50)
Speed: 2600 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2118')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC400A1', N'ECF-HA-EC400A1', 0, N'HA-2118', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC400A1
Air flow: 6700 CMH
Static Pressure: 900 Pa
Motor: 1480 W, (380/3/50)
Speed: 2060 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2119')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC400C1', N'ECF-HA-EC400C1', 0, N'HA-2119', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC400C1
Air flow: 8305 CMH
Static Pressure: 1800 Pa
Motor: 3585 W, (380/3/50)
Speed: 2745 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2120')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC400D1', N'ECF-HA-EC400D1', 0, N'HA-2120', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC400D1
Air flow: 5215 CMH
Static Pressure: 590 Pa
Motor: 650 W, (220/1/50)
Speed: 1520 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2121')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC450B1', N'ECF-HA-EC450B1', 0, N'HA-2121', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC450B1
Air flow: 13964 CMH
Static Pressure: 1700 Pa
Motor: 3950 W, (380/3/50)
Speed: 2250 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2122')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC520A1', N'ECF-HA-EC520A1', 0, N'HA-2122', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC520A1
Air flow: 12830 CMH
Static Pressure: 1500 Pa
Motor: 4260 W, (380/3/50)
Speed: 2200 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2123')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'EC560A1', N'ECF-HA-EC560A1', 0, N'HA-2123', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: EC560A1
Air flow: 15275 CMH
Static Pressure: 1100 Pa
Motor: 3660 W, (380/3/50)
Speed: 1620 RPM
Protection level: IP 54
Insulation grade: F
Working temperature: [-25℃:60℃]
Relative humidity: Up to 95%', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = @Cat
ORDER BY InternalCode;
