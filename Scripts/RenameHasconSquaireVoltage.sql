/* ============================================================================
   RenameHasconSquaireVoltage.sql
   ---------------------------------------------------------------------------
   Makes the 6 original Squaire fans follow the same naming as the models
   added afterwards: the supply voltage is written in the product name
   (and in the external code) instead of being implicit.

     HA-2005  FZY-250-FX-2  ->  FZY-250-FX-2 (220V)
     HA-2006  FZY-300-FX-2  ->  FZY-300-FX-2 (220V)
     HA-2007  FZY-300-FX-4  ->  FZY-300-FX-4 (220V)
     HA-2008  FZY-350-FX-2  ->  FZY-350-FX-2 (220V)
     HA-2009  FZY-350-FX-4  ->  FZY-350-FX-4 (220V)
     HA-2010  FZY-400-FX-2  ->  FZY-400-FX-2 (220V)

   Prices / descriptions / categories are not touched.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

BEGIN TRANSACTION;

UPDATE dbo.Product SET Name = N'FZY-250-FX-2 (220V)', ExternalCode = N'AXS-HA-FZY-250-FX-2-220V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2005';
UPDATE dbo.Product SET Name = N'FZY-300-FX-2 (220V)', ExternalCode = N'AXS-HA-FZY-300-FX-2-220V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2006';
UPDATE dbo.Product SET Name = N'FZY-300-FX-4 (220V)', ExternalCode = N'AXS-HA-FZY-300-FX-4-220V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2007';
UPDATE dbo.Product SET Name = N'FZY-350-FX-2 (220V)', ExternalCode = N'AXS-HA-FZY-350-FX-2-220V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2008';
UPDATE dbo.Product SET Name = N'FZY-350-FX-4 (220V)', ExternalCode = N'AXS-HA-FZY-350-FX-4-220V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2009';
UPDATE dbo.Product SET Name = N'FZY-400-FX-2 (220V)', ExternalCode = N'AXS-HA-FZY-400-FX-2-220V', UpdatedAt = GETDATE() WHERE InternalCode = N'HA-2010';

COMMIT TRANSACTION;

/* ---------- Verify ------------------------------------------------------- */
SELECT InternalCode, Name, ExternalCode, SellingPrice
FROM dbo.Product
WHERE CategoryId = '132844AD-091F-4053-89C5-77FA35B6D2C5'
ORDER BY InternalCode;
