/* ============================================================================
   InsertHasconVartexFans.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "Vartex (Side Chanel)" (side channel blowers, XY series).

   Completes the range from the performance table:

     1. Adds the 18 missing variants (HA-2057 .. HA-2074), price = 0
        (no price list supplied for these).
     2. Renames the 10 existing rows so the supply voltage is part of the
        name, matching the new rows and the Squaire category convention.
     3. Fixes two wrong descriptions on existing rows:
           HA-2033  XY-212  power 300 W  -> 370 W   (per the table)
           HA-2037  XY-711  was a copy of XY-611 (384 CMH / [31000:39000])
                           -> 390 CMH / [35000:40000]

     Brand        : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category     : Vartex (Side Chanel) (E468A112-46F9-489A-B34D-A4655569988C)
     ProductType  : 0 = FinalProduct
     Prices       : existing rows untouched, new rows 0

     Description format follows the rows already in the category:
        Air flow range / Rotation speed / Static pressure range [neg:pos] Pa /
        Power + supply voltage.
     The table gives pressure in kPa; it is stored in Pa like the existing rows.

     Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat   uniqueidentifier = 'E468A112-46F9-489A-B34D-A4655569988C';  -- Vartex (Side Chanel)

/* ---------- 1) Existing rows: voltage in name + external code ------------ */
UPDATE dbo.Product SET Name = N'XY-212 (220V)', ExternalCode = N'VBL-HA-XY-212-220V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2033';
UPDATE dbo.Product SET Name = N'XY-410 (380V)', ExternalCode = N'VBL-HA-XY-410-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2034';
UPDATE dbo.Product SET Name = N'XY-511 (380V)', ExternalCode = N'VBL-HA-XY-511-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2035';
UPDATE dbo.Product SET Name = N'XY-611 (380V)', ExternalCode = N'VBL-HA-XY-611-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2036';
UPDATE dbo.Product SET Name = N'XY-711 (380V)', ExternalCode = N'VBL-HA-XY-711-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2037';
UPDATE dbo.Product SET Name = N'XY-811 (380V)', ExternalCode = N'VBL-HA-XY-811-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2038';
UPDATE dbo.Product SET Name = N'XY-812 (380V)', ExternalCode = N'VBL-HA-XY-812-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2039';
UPDATE dbo.Product SET Name = N'XY-911 (380V)', ExternalCode = N'VBL-HA-XY-911-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2040';
UPDATE dbo.Product SET Name = N'XY-912 (380V)', ExternalCode = N'VBL-HA-XY-912-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2041';
UPDATE dbo.Product SET Name = N'XY-913 (380V)', ExternalCode = N'VBL-HA-XY-913-380V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2042';

/* ---------- 2) Existing rows: description fixes -------------------------- */

UPDATE dbo.Product
SET Description = N'Brand: Hascon Agent, Totally imported.
Model: XY-212
Air flow range: 89 CMH
Rotation speed: 2800 RPM
Static pressure range: [15000:17000] Pa
Power: 370 W, (220/1/50)',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2033';

UPDATE dbo.Product
SET Description = N'Brand: Hascon Agent, Totally imported.
Model: XY-711
Air flow range: 390 CMH
Rotation speed: 2800 RPM
Static pressure range: [35000:40000] Pa
Power: 3000 W, (380/3/50)',
    UpdatedAt = GETDATE()
WHERE InternalCode = N'HA-2037';

/* ---------- 3) Missing variants ------------------------------------------ */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2057')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-90 (220V)', N'VBL-HA-XY-90-220V', 0, N'HA-2057', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-90
Air flow range: 23 CMH
Rotation speed: 2800 RPM
Static pressure range: [4000:5000] Pa
Power: 90 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2058')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-110 (220V)', N'VBL-HA-XY-110-220V', 0, N'HA-2058', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-110
Air flow range: 38 CMH
Rotation speed: 2800 RPM
Static pressure range: [6000:7000] Pa
Power: 120 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2059')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-112 (220V)', N'VBL-HA-XY-112-220V', 0, N'HA-2059', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-112
Air flow range: 42 CMH
Rotation speed: 2800 RPM
Static pressure range: [7000:8000] Pa
Power: 180 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2060')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-113 (220V)', N'VBL-HA-XY-113-220V', 0, N'HA-2060', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-113
Air flow range: 63 CMH
Rotation speed: 2800 RPM
Static pressure range: [8000:9000] Pa
Power: 200 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2061')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-114 (220V)', N'VBL-HA-XY-114-220V', 0, N'HA-2061', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-114
Air flow range: 63 CMH
Rotation speed: 2800 RPM
Static pressure range: [10000:13000] Pa
Power: 250 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2062')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-114 (380V)', N'VBL-HA-XY-114-380V', 0, N'HA-2062', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-114
Air flow range: 63 CMH
Rotation speed: 2800 RPM
Static pressure range: [10000:13000] Pa
Power: 250 W, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2063')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-212 (380V)', N'VBL-HA-XY-212-380V', 0, N'HA-2063', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-212
Air flow range: 89 CMH
Rotation speed: 2800 RPM
Static pressure range: [15000:17000] Pa
Power: 370 W, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2064')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-310 (220V)', N'VBL-HA-XY-310-220V', 0, N'HA-2064', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-310
Air flow range: 105 CMH
Rotation speed: 2800 RPM
Static pressure range: [18000:19000] Pa
Power: 550 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2065')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-310 (380V)', N'VBL-HA-XY-310-380V', 0, N'HA-2065', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-310
Air flow range: 105 CMH
Rotation speed: 2800 RPM
Static pressure range: [18000:19000] Pa
Power: 550 W, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2066')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-410 (220V)', N'VBL-HA-XY-410-220V', 0, N'HA-2066', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-410
Air flow range: 147 CMH
Rotation speed: 2800 RPM
Static pressure range: [22000:25000] Pa
Power: 750 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2067')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-510 (220V)', N'VBL-HA-XY-510-220V', 0, N'HA-2067', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-510
Air flow range: 263 CMH
Rotation speed: 2800 RPM
Static pressure range: [27000:34000] Pa
Power: 1100 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2068')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-510 (380V)', N'VBL-HA-XY-510-380V', 0, N'HA-2068', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-510
Air flow range: 263 CMH
Rotation speed: 2800 RPM
Static pressure range: [27000:34000] Pa
Power: 1100 W, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2069')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-511 (220V)', N'VBL-HA-XY-511-220V', 0, N'HA-2069', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-511
Air flow range: 263 CMH
Rotation speed: 2800 RPM
Static pressure range: [27000:34000] Pa
Power: 1500 W, (220/1/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2070')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-610 (220/380V)', N'VBL-HA-XY-610', 0, N'HA-2070', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-610
Air flow range: 315 CMH
Rotation speed: 2800 RPM
Static pressure range: [32000:40000] Pa
Power: 2200 W, (220/380/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2071')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-710 (380V)', N'VBL-HA-XY-710-380V', 0, N'HA-2071', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-710
Air flow range: 378 CMH
Rotation speed: 2800 RPM
Static pressure range: [35000:43000] Pa
Power: 3000 W, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2072')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-712 (380V)', N'VBL-HA-XY-712-380V', 0, N'HA-2072', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-712
Air flow range: 399 CMH
Rotation speed: 2800 RPM
Static pressure range: [39000:48000] Pa
Power: 3800 W, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2073')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-713 (380V)', N'VBL-HA-XY-713-380V', 0, N'HA-2073', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-713
Air flow range: 440 CMH
Rotation speed: 2800 RPM
Static pressure range: [42000:53000] Pa
Power: 4000 W, (380/3/50)', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2074')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'XY-910 (380V)', N'VBL-HA-XY-910-380V', 0, N'HA-2074', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: XY-910
Air flow range: 900 CMH
Rotation speed: 2800 RPM
Static pressure range: [74000:85000] Pa
Power: 9000 W, (380/3/50)', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = @Cat
ORDER BY InternalCode;
