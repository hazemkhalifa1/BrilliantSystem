-- =====================================================================
-- Move PID accessories into the "20" / "30" sub-categories of Accessories
-- Brand: PID (6B6A8817-E5E1-46A5-999F-E43C2F2F0051)
-- =====================================================================

DECLARE @Brand uniqueidentifier = '6B6A8817-E5E1-46A5-999F-E43C2F2F0051';
DECLARE @Cat20 uniqueidentifier = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'20' AND BrandId = @Brand);
DECLARE @Cat30 uniqueidentifier = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'30' AND BrandId = @Brand);

PRINT 'Cat20 = ' + ISNULL(CONVERT(varchar(50), @Cat20), 'NOT FOUND');
PRINT 'Cat30 = ' + ISNULL(CONVERT(varchar(50), @Cat30), 'NOT FOUND');

-- 20 mm series
UPDATE dbo.Product
SET CategoryId = @Cat20,
    UpdatedAt  = GETDATE()
WHERE BrandId = @Brand
  AND InternalCode LIKE N'PID-20-6%';

-- 30 mm series
UPDATE dbo.Product
SET CategoryId = @Cat30,
    UpdatedAt  = GETDATE()
WHERE BrandId = @Brand
  AND InternalCode LIKE N'PID-30-6%';
