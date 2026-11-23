/* ============================================================================
   InsertHasconXhfMixedFlow.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "Mixed Flow" (XHF duct inline fans).

     1. Renames the 5 existing products with their speed mode:
        XHF125 -> XHF125 (Single), ...
     2. Corrects data that differs from the parameter PDF:
           XHF250  air flow 1450 -> 1405,  noise 50 -> 66 dB
           XHF315  current 1.5  -> 1.65 A, noise 60 -> 65 dB
     3. Adds the 9 missing models (HA-2124 .. HA-2132), price = 0:
           XHF75 (Single), XHF100 (Single), XHF100B (Single),
           XHF100B (Double), XHF125 (Double), XHF150 (Double),
           XHF200 (Double), XHF250 (Double), XHF315 (Double)

     Brand        : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category     : Mixed Flow (BA15C2E2-640C-4C96-827F-ED7197373E0B)
     ProductType  : 0 = FinalProduct

     "Bigger 100" from the PDF is stored as XHF100B.
     Double-speed rows keep the two values as low/high (e.g. 34/40 W).
     External codes: DIF-HA-<model>-S  /  DIF-HA-<model>-D

     Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat   uniqueidentifier = 'BA15C2E2-640C-4C96-827F-ED7197373E0B';  -- Mixed Flow

/* ---------- 1) Existing rows: name + speed mode + PDF corrections -------- */

UPDATE dbo.Product
SET Name = N'XHF125 (Single)',
    ExternalCode = N'DIF-HA-XHF125-S',
    Description = N'Brand: Hascon Agent, Totally imported.
Model: XHF125
Speed mode: Single
Air flow: 310 CMH
Static Pressure: 180 Pa
Motor: 40 W, (220/1/50)
Speed: 2600 RPM
Current: 0.14 A
Noise: 34 dB',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2017';

UPDATE dbo.Product
SET Name = N'XHF150 (Single)',
    ExternalCode = N'DIF-HA-XHF150-S',
    Description = N'Brand: Hascon Agent, Totally imported.
Model: XHF150
Speed mode: Single
Air flow: 540 CMH
Static Pressure: 300 Pa
Motor: 75 W, (220/1/50)
Speed: 2600 RPM
Current: 0.22 A
Noise: 38 dB',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2018';

UPDATE dbo.Product
SET Name = N'XHF200 (Single)',
    ExternalCode = N'DIF-HA-XHF200-S',
    Description = N'Brand: Hascon Agent, Totally imported.
Model: XHF200
Speed mode: Single
Air flow: 900 CMH
Static Pressure: 380 Pa
Motor: 130 W, (220/1/50)
Speed: 2600 RPM
Current: 0.53 A
Noise: 43 dB',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2019';

UPDATE dbo.Product
SET Name = N'XHF250 (Single)',
    ExternalCode = N'DIF-HA-XHF250-S',
    Description = N'Brand: Hascon Agent, Totally imported.
Model: XHF250
Speed mode: Single
Air flow: 1405 CMH
Static Pressure: 488 Pa
Motor: 225 W, (220/1/50)
Speed: 2450 RPM
Current: 1.2 A
Noise: 66 dB',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2020';

UPDATE dbo.Product
SET Name = N'XHF315 (Single)',
    ExternalCode = N'DIF-HA-XHF315-S',
    Description = N'Brand: Hascon Agent, Totally imported.
Model: XHF315
Speed mode: Single
Air flow: 2900 CMH
Static Pressure: 630 Pa
Motor: 320 W, (220/1/50)
Speed: 2500 RPM
Current: 1.65 A
Noise: 65 dB',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2021';

/* ---------- 2) Missing models -------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2124')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF75 (Single)', N'DIF-HA-XHF75-S', 0, N'HA-2124', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF75
Speed mode: Single
Air flow: 220 CMH
Static Pressure: 150 Pa
Motor: 35 W, (220/1/50)
Speed: 2600 RPM
Current: 0.13 A
Noise: 31 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2125')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF100 (Single)', N'DIF-HA-XHF100-S', 0, N'HA-2125', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF100
Speed mode: Single
Air flow: 220 CMH
Static Pressure: 150 Pa
Motor: 35 W, (220/1/50)
Speed: 2600 RPM
Current: 0.13 A
Noise: 31 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2126')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF100B (Single)', N'DIF-HA-XHF100B-S', 0, N'HA-2126', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF100B (Bigger 100)
Speed mode: Single
Air flow: 220 CMH
Static Pressure: 150 Pa
Motor: 35 W, (220/1/50)
Speed: 2600 RPM
Current: 0.13 A
Noise: 31 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2127')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF100B (Double)', N'DIF-HA-XHF100B-D', 0, N'HA-2127', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF100B (Bigger 100)
Speed mode: Double
Air flow: 180/220 CMH
Static Pressure: 130/150 Pa
Motor: 28/35 W, (220/1/50)
Speed: 2200/2600 RPM
Current: 0.1/0.13 A
Noise: 26/31 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2128')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF125 (Double)', N'DIF-HA-XHF125-D', 0, N'HA-2128', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF125
Speed mode: Double
Air flow: 270/310 CMH
Static Pressure: 155/180 Pa
Motor: 34/40 W, (220/1/50)
Speed: 2200/2600 RPM
Current: 0.12/0.14 A
Noise: 29/34 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2129')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF150 (Double)', N'DIF-HA-XHF150-D', 0, N'HA-2129', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF150
Speed mode: Double
Air flow: 500/540 CMH
Static Pressure: 270/300 Pa
Motor: 58/75 W, (220/1/50)
Speed: 2200/2600 RPM
Current: 0.2/0.22 A
Noise: 34/38 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2130')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF200 (Double)', N'DIF-HA-XHF200-D', 0, N'HA-2130', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF200
Speed mode: Double
Air flow: 700/900 CMH
Static Pressure: 302/380 Pa
Motor: 100/130 W, (220/1/50)
Speed: 2200/2600 RPM
Current: 0.5/0.53 A
Noise: 40/43 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2131')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF250 (Double)', N'DIF-HA-XHF250-D', 0, N'HA-2131', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF250
Speed mode: Double
Air flow: 1064/1405 CMH
Static Pressure: 371/488 Pa
Motor: 165/225 W, (220/1/50)
Speed: 1850/2450 RPM
Current: 0.75/1.2 A
Noise: 58/66 dB', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2132')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XHF315 (Double)', N'DIF-HA-XHF315-D', 0, N'HA-2132', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XHF315
Speed mode: Double
Air flow: 2300/2900 CMH
Static Pressure: 567/630 Pa
Motor: 270/320 W, (220/1/50)
Speed: 1900/2500 RPM
Current: 1.4/1.65 A
Noise: 61/65 dB', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = @Cat
ORDER BY InternalCode;
