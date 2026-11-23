/* ============================================================================
   MoveXhfToMixedFlow.sql
   ---------------------------------------------------------------------------
   Hascon Agent - XHF duct inline fans.

   The 5 XHF products were created under "Domestic" with the placeholder price
   130,000. They belong to "Mixed Flow", so this script:

     1. Moves HA-2017 .. HA-2021 to the Mixed Flow category.
     2. Sets their SellingPrice from the supplied list.

   Names, external codes and descriptions already match the supplied data and
   are not changed.

     Brand      : Hascon Agent (B015AC5D-9085-450B-9A9A-6DFD96F25A08)
     From       : Domestic   (16CB2233-AB6A-4F85-8E68-8C74D16B910B)
     To         : Mixed Flow (BA15C2E2-640C-4C96-827F-ED7197373E0B)
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

DECLARE @Mixed uniqueidentifier = 'BA15C2E2-640C-4C96-827F-ED7197373E0B';  -- Mixed Flow

UPDATE dbo.Product SET CategoryId = @Mixed, SellingPrice =  3140.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2017';
UPDATE dbo.Product SET CategoryId = @Mixed, SellingPrice =  3530.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2018';
UPDATE dbo.Product SET CategoryId = @Mixed, SellingPrice =  5995.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2019';
UPDATE dbo.Product SET CategoryId = @Mixed, SellingPrice =  7955.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2020';
UPDATE dbo.Product SET CategoryId = @Mixed, SellingPrice = 10310.00, UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2021';

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT p.InternalCode, p.Name, p.ExternalCode, p.SellingPrice, c.Name AS Category
FROM dbo.Product p
LEFT JOIN dbo.ProductCategories c ON c.Id = p.CategoryId
WHERE p.InternalCode BETWEEN N'HA-2017' AND N'HA-2021'
ORDER BY p.InternalCode;
