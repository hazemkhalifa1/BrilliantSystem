/* ============================================================================
   RevertSonnigerGuardPrices.sql
   ---------------------------------------------------------------------------
   Restores the original SellingPrice of the 5 existing Sonniger Guard air
   curtains that were overwritten by the Sonniger price-list update.

     SO-2001  Guard 100 C      ->  9,200
     SO-2002  Guard 150 C      -> 12,400
     SO-2003  Guard 200 C      -> 18,400
     SO-2004  Guard Pro 150 C  -> 56,400
     SO-2005  Guard Pro 200 C  -> 64,700

   The 6 new "Sonniger Design" products (SO-2006 .. SO-2011) are NOT touched.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

UPDATE dbo.Product SET SellingPrice =  9200.00, UpdatedAt = GETDATE() WHERE InternalCode = N'SO-2001';
UPDATE dbo.Product SET SellingPrice = 12400.00, UpdatedAt = GETDATE() WHERE InternalCode = N'SO-2002';
UPDATE dbo.Product SET SellingPrice = 18400.00, UpdatedAt = GETDATE() WHERE InternalCode = N'SO-2003';
UPDATE dbo.Product SET SellingPrice = 56400.00, UpdatedAt = GETDATE() WHERE InternalCode = N'SO-2004';
UPDATE dbo.Product SET SellingPrice = 64700.00, UpdatedAt = GETDATE() WHERE InternalCode = N'SO-2005';

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, SellingPrice
FROM dbo.Product
WHERE InternalCode IN (N'SO-2001', N'SO-2002', N'SO-2003', N'SO-2004', N'SO-2005')
ORDER BY InternalCode;
