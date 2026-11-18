-- =====================================================================
-- COMEFRI Centrifugal Fans - 16 items, codes CO-2001 .. CO-2016
-- Brand: Comefir (E8D53B14-8709-441D-ACAB-B93C2DE61F91)
-- New category: Centrifugal Fan | ProductType: 0 (FinalProduct)
-- SellingPrice from the supplied price list, PurchasePrice = 0
-- External codes copied EXACTLY as in the list.
-- =====================================================================

DECLARE @Brand uniqueidentifier = 'E8D53B14-8709-441D-ACAB-B93C2DE61F91';
DECLARE @Cat  uniqueidentifier;

-- ---------- Category: Centrifugal Fan (Comefir) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.ProductCategories WHERE Name = N'Centrifugal Fan' AND BrandId = @Brand)
BEGIN
    SET @Cat = NEWID();
    INSERT INTO dbo.ProductCategories (Id, Name, BrandId, CreatedAt)
    VALUES (@Cat, N'Centrifugal Fan', @Brand, GETDATE());
END
ELSE
    SET @Cat = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'Centrifugal Fan' AND BrandId = @Brand);

-- ---------- Shared descriptions (per group) ----------
-- Group A: SISW Backward Curved (CO-2001..2005)
DECLARE @DescA nvarchar(max) =
    N'Comefri (italy origin-totally imported) centrifugal SISW, Backward Curved blades steel, Forefinger'
    + NCHAR(174) + N' is an innovative device fully developed and engineered by the Aeraulic and Acoustic Test Lab of Comefri.';

-- Group B: DIDW Backward (CO-2006..2010)
DECLARE @DescB nvarchar(max) =
    N'Comefri (italy origin-totally imported) centrifugal DIDW Backward type c/w inlet cone forefinger'
    + NCHAR(174) + N' (patented), Steel impeller with 11 backward-curved blades, welded and painted, Housing with Pittsburgh closure, Trapezoidal cut-off, 40,000 ball bearing.';

-- Group C: DIDW Forward (CO-2011..2016)
DECLARE @DescC nvarchar(max) =
    N'Comefri (italy origin-totally imported) centrifugal DIDW Forward type, galvanized sheet steel, impeller supplied with aerodynamically shaped.';

-- ---------- Group A: NTHE TIA RD S3 (SISW Backward) ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHE 450 TIA RD S3', N'R4505001', 0, N'CO-2001', 0, @Brand, GETDATE(), @DescA, 88740.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHE 500 TIA RD S3', N'R5005001', 0, N'CO-2002', 0, @Brand, GETDATE(), @DescA, 103415.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHE 630 TIA RD S3', N'R6305001', 0, N'CO-2003', 0, @Brand, GETDATE(), @DescA, 143230.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHE 710 TIA RD S3', N'R7105001', 0, N'CO-2004', 0, @Brand, GETDATE(), @DescA, 190340.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHE 800 TIA RD S3', N'R8005001', 0, N'CO-2005', 0, @Brand, GETDATE(), @DescA, 217300.00, @Cat);

-- ---------- Group B: NTHZ TI (DIDW Backward) ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHZ 560 TI', N'H1004F00', 0, N'CO-2006', 0, @Brand, GETDATE(), @DescB, 120100.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHZ 710 TI', N'H5604F00', 0, N'CO-2007', 0, @Brand, GETDATE(), @DescB, 179000.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHZ 800 TI', N'H7104F00', 0, N'CO-2008', 0, @Brand, GETDATE(), @DescB, 210200.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHZ 900 TI', N'H8004F00', 0, N'CO-2009', 0, @Brand, GETDATE(), @DescB, 271700.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN NTHZ 1000 TI', N'H9004F00', 0, N'CO-2010', 0, @Brand, GETDATE(), @DescB, 302000.00, @Cat);

-- ---------- Group C: TLZ T (DIDW Forward) ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN TLZ 450 T', N'I4504000', 0, N'CO-2011', 0, @Brand, GETDATE(), @DescC, 51730.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN TLZ 500 T', N'I5004000', 0, N'CO-2012', 0, @Brand, GETDATE(), @DescC, 69375.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN TLZ 630 T', N'I6304000', 0, N'CO-2013', 0, @Brand, GETDATE(), @DescC, 103700.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN TLZ 710 T', N'I7104000', 0, N'CO-2014', 0, @Brand, GETDATE(), @DescC, 142890.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN TLZ 800 T', N'I8004000', 0, N'CO-2015', 0, @Brand, GETDATE(), @DescC, 166200.00, @Cat);

INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'FAN TLZ 900 T', N'I9004000', 0, N'CO-2016', 0, @Brand, GETDATE(), @DescC, 228610.00, @Cat);
