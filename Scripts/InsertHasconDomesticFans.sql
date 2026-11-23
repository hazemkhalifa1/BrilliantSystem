/* ============================================================================
   InsertHasconDomesticFans.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "Domestic" (WW / BPT wall & ceiling fans).

   Creates the 15 line items of the supplied quotation sheet:

      1- 9   WW-100Q / WW-125Q / WW-150Q in White, Gray and Black
      10-11  WW-100J (4") / WW-150J (6") - White
      12-13  BPT-25 / BPT-30
      14-15  WW-100G (4") / WW-150G (6")

   Prices (from the supplied list, applied to every colour of the model):
      WW-100Q 1100 / WW-125Q 1300 / WW-150Q 1500
      WW-100J, WW-150J, BPT-25, BPT-30, WW-100G, WW-150G -> 0 (not supplied)

   The Q models have full performance data; J / BPT / G only the quotation
   specification, so no performance figures are invented for them.

     Brand     : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category  : Domestic (16CB2233-AB6A-4F85-8E68-8C74D16B910B)
     Type      : 0 = FinalProduct
     Codes     : HA-2133 .. HA-2147
     External  : the item code exactly as in the sheet (colours share it)

   Idempotent: rows are only inserted when the InternalCode does not exist.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat   uniqueidentifier = '16CB2233-AB6A-4F85-8E68-8C74D16B910B';  -- Domestic

/* ---------- WW-100Q (4") - White / Gray / Black -------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2133')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-100Q (4", White)', N'WW-100Q', 0, N'HA-2133', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-100Q
Size: 4"
Color: White
Air flow: 80 CMH
Static Pressure: 34 Pa
Motor: 14 W, (220/1/50)
Speed: 2400 RPM
Specification: Ultra-quiet high-end model, ABS White, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1100, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2136')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-100Q (4", Gray)', N'WW-100Q', 0, N'HA-2136', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-100Q
Size: 4"
Color: Gray
Air flow: 80 CMH
Static Pressure: 34 Pa
Motor: 14 W, (220/1/50)
Speed: 2400 RPM
Specification: Ultra-quiet high-end model, ABS Gray, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1100, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2139')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-100Q (4", Black)', N'WW-100Q', 0, N'HA-2139', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-100Q
Size: 4"
Color: Black
Air flow: 80 CMH
Static Pressure: 34 Pa
Motor: 14 W, (220/1/50)
Speed: 2400 RPM
Specification: Ultra-quiet high-end model, ABS Black, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1100, @Cat);

/* ---------- WW-125Q (5") - White / Gray / Black -------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2134')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-125Q (5", White)', N'WW-125Q', 0, N'HA-2134', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-125Q
Size: 5"
Color: White
Air flow: 150 CMH
Static Pressure: 40 Pa
Motor: 17 W, (220/1/50)
Speed: 2200 RPM
Specification: Ultra-quiet high-end model, ABS White, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1300, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2137')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-125Q (5", Gray)', N'WW-125Q', 0, N'HA-2137', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-125Q
Size: 5"
Color: Gray
Air flow: 150 CMH
Static Pressure: 40 Pa
Motor: 17 W, (220/1/50)
Speed: 2200 RPM
Specification: Ultra-quiet high-end model, ABS Gray, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1300, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2140')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-125Q (5", Black)', N'WW-125Q', 0, N'HA-2140', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-125Q
Size: 5"
Color: Black
Air flow: 150 CMH
Static Pressure: 40 Pa
Motor: 17 W, (220/1/50)
Speed: 2200 RPM
Specification: Ultra-quiet high-end model, ABS Black, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1300, @Cat);

/* ---------- WW-150Q (6") - White / Gray / Black -------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2135')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-150Q (6", White)', N'WW-150Q', 0, N'HA-2135', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-150Q
Size: 6"
Color: White
Air flow: 250 CMH
Static Pressure: 68 Pa
Motor: 22 W, (220/1/50)
Speed: 2000 RPM
Specification: Ultra-quiet high-end model, ABS White, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1500, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2138')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-150Q (6", Gray)', N'WW-150Q', 0, N'HA-2138', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-150Q
Size: 6"
Color: Gray
Air flow: 250 CMH
Static Pressure: 68 Pa
Motor: 22 W, (220/1/50)
Speed: 2000 RPM
Specification: Ultra-quiet high-end model, ABS Gray, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1500, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2141')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-150Q (6", Black)', N'WW-150Q', 0, N'HA-2141', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-150Q
Size: 6"
Color: Black
Air flow: 250 CMH
Static Pressure: 68 Pa
Motor: 22 W, (220/1/50)
Speed: 2000 RPM
Specification: Ultra-quiet high-end model, ABS Black, 100% copper coil motor, without power cord, with transparent thin valve plate.', 1500, @Cat);

/* ---------- WW-100J / WW-150J - White ------------------------------------ */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2142')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-100J (4", White)', N'WW-100J', 0, N'HA-2142', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-100J
Size: 4"
Color: White
Voltage: 220V
Specification: Ultra-quiet high-end model, ABS White, 100% copper coil motor, without power cord, with transparent thin valve plate.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2143')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-150J (6", White)', N'WW-150J', 0, N'HA-2143', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-150J
Size: 6"
Color: White
Voltage: 220V
Specification: Ultra-quiet high-end model, ABS White, 100% copper coil motor, without power cord, with transparent thin valve plate.', 0, @Cat);

/* ---------- BPT-25 / BPT-30 ---------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2144')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'BPT-25', N'BPT-25', 0, N'HA-2144', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: BPT-25
Voltage: 220V
Specification: PP material, oil-containing motor, three-core power cord.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2145')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'BPT-30', N'BPT-30', 0, N'HA-2145', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: BPT-30
Voltage: 220V
Specification: PP material, oil-containing motor, three-core power cord.', 0, @Cat);

/* ---------- WW-100G / WW-150G -------------------------------------------- */

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2146')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-100G (4")', N'WW-100G', 0, N'HA-2146', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-100G
Size: 4"
Voltage: 220V
Specification: ABS plastic, 100% copper coil motor, sealed copper wire, with 3x0.75 mm² power cord.', 0, @Cat);

IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2147')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'WW-150G (6")', N'WW-150G', 0, N'HA-2147', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: WW-150G
Size: 6"
Voltage: 220V
Specification: ABS plastic, 100% copper coil motor, sealed copper wire, with 3x0.75 mm² power cord.', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = @Cat
ORDER BY InternalCode;
