/* ============================================================================
   InsertHasconCircularFzyYt.sql
   ---------------------------------------------------------------------------
   Hascon Agent - "Circular" (FZY-YT circular duct fans).

     1. Updates the SellingPrice of the 6 existing products from the list.
     2. Adds the missing FZY-160-YT (HA-2148), price = 0 (not in the list).

     Brand      : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     Category   : Circular (from the brand's category tree)
     Type       : 0 = FinalProduct
     Description follows the existing rows (incl. the ambient-temperature note).

     Idempotent: the new row is only inserted when the InternalCode is absent.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Brand uniqueidentifier = 'B015AC5D-9085-450B-9A9A-6DFD96F25A08';  -- Hascon Agent
DECLARE @Cat   uniqueidentifier = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'Circular' AND BrandId = @Brand);

/* ---------- 1) Existing rows: price list --------------------------------- */
UPDATE dbo.Product SET SellingPrice =  3025.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2011';  -- FZY-100-YT
UPDATE dbo.Product SET SellingPrice =  3170.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2012';  -- FZY-125-YT
UPDATE dbo.Product SET SellingPrice =  3420.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2013';  -- FZY-150-YT
UPDATE dbo.Product SET SellingPrice =  3855.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2014';  -- FZY-200-YT
UPDATE dbo.Product SET SellingPrice =  4200.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2015';  -- FZY-250-YT
UPDATE dbo.Product SET SellingPrice =  4425.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2016';  -- FZY-315-YT

/* ---------- 2) Missing model: FZY-160-YT --------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Product WHERE InternalCode = N'HA-2148')
    INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
    VALUES (NEWID(), N'FZY-160-YT', N'CIN-HA-FZY-160-YT', 0, N'HA-2148', 0, @Brand, GETDATE(),
            N'Brand: Hascon Agent, Totally imported.
Model: FZY-160-YT
Air flow: 590 CMH
Static Pressure: 420 Pa
Motor: 145 W, (220/1/50)
Speed: 2650 RPM
Noise: 45 dB
Fan ambient temperatures between [-30℃:60℃], relative humidity for less than 90%, Altitude less than 1000m.', 0, @Cat);

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = @Cat
ORDER BY InternalCode;
