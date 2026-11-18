-- =====================================================================
-- PID (Pre-Insulated Duct System) - ACCESSORIES
-- Source: "PID Acc.pdf" (ERO / ECO Pre Insulated Duct System - Accessories, pages 6-7)
-- Brand: PID (6B6A8817-E5E1-46A5-999F-E43C2F2F0051)
-- New category: Accessories | ProductType: 1 (SparePart) | Prices: 0
-- InternalCode = ExternalCode (as requested)
--
-- Numbering:
--   20 mm series : PID-20-610001 .. PID-20-610017
--   30 mm series : PID-30-620001 .. PID-30-620007
--   Accessories available in both duct thicknesses are registered twice
--   (once per series). Universal items (glues, tapes, screws, disk, VCD,
--   bayonet, reinforcement bar) are registered once in the 20 mm series.
--
--   7 doubled accessories x 2 sizes = 14 rows + 10 single rows = 24 rows
-- =====================================================================

DECLARE @Brand uniqueidentifier = '6B6A8817-E5E1-46A5-999F-E43C2F2F0051';
DECLARE @Cat   uniqueidentifier;

IF NOT EXISTS (SELECT 1 FROM dbo.ProductCategories WHERE Name = N'Accessories' AND BrandId = @Brand)
BEGIN
    SET @Cat = NEWID();
    INSERT INTO dbo.ProductCategories (Id, Name, BrandId, CreatedAt)
    VALUES (@Cat, N'Accessories', @Brand, GETDATE());
END
ELSE
    SET @Cat = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'Accessories' AND BrandId = @Brand);

-- =====================================================================
-- 20 mm SERIES (PID-20-61xxxx)
-- =====================================================================

-- ---------- 610001. Invisible flange joint aluminium 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Invisible Flange Joint Aluminium 20 mm', N'PID-20-610001', 1, N'PID-20-610001', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Invisible flange joint, aluminium, for 20 mm thick ducts. This special aluminium flange permits 20 mm th. ducts to be joined with extremely low leakage. The bars are supplied in 4 meter lengths. Equivalent ERO code: EZ-F102L0.', 0, @Cat);

-- ---------- 610002. Tee connector flange joint 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Tee Connector Flange Joint 20 mm', N'PID-20-610002', 1, N'PID-20-610002', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Tee connector flange joint for 20 mm ducts. This flange permits the flanging of one duct into the side of another take-off as tap-in or plenum chamber. The bars are supplied in 4 meter length. Equivalent ERO code: EZ-FT02L0.', 0, @Cat);

-- ---------- 610003. Covering angle 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Covering Angle 20 mm', N'PID-20-610003', 1, N'PID-20-610003', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Grey polymer covering angle for 20 mm ducts. Equivalent ERO code: EZ-AP92L0.', 0, @Cat);

-- ---------- 610004. Zinc-coated steel angle bracket 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Zinc-Coated Steel Angle Bracket 20 mm', N'PID-20-610004', 1, N'PID-20-610004', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Zinc-coated steel angle bracket for 20 mm ducts, 1.5 mm thick zinc-coated steel. Equivalent ERO code: EZ-AZ92L0.', 0, @Cat);

-- ---------- 610005. "U" section bar aluminium 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'"U" Section Bar Aluminium 20 mm', N'PID-20-610005', 1, N'PID-20-610005', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. "U" section bar in aluminium, 20 mm. Used for fastening of anti-vibration joints, grills and volume control dampers. Supplied in 4 meter rods. Equivalent ERO code: EZ-FU02L0.', 0, @Cat);

-- ---------- 610006. "F" section bar aluminium 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'"F" Section Bar Aluminium 20 mm', N'PID-20-610006', 1, N'PID-20-610006', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. "F" section bar in aluminium, 20 mm. Permits all accessories with fastening frames higher than 20 mm to be fastened to the ducts. Supplied in 4 meter rods. Equivalent ERO code: EZ-FF02L0.', 0, @Cat);

-- ---------- 610007. Chair section bar aluminium 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Chair Section Bar Aluminium 20 mm', N'PID-20-610007', 1, N'PID-20-610007', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Chair section bar in aluminium, 20 mm. Used to fasten ducts to air handling units and in the assembly of linear diffusers. Supplied in 4 meter rods. Equivalent ERO code: EZ-FC02L0.', 0, @Cat);

-- ---------- 610008. Invisible flange joint polymer 20 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Invisible Flange Joint Polymer 20 mm', N'PID-20-610008', 1, N'PID-20-610008', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Invisible flange joint, polymer, for 20 mm thick ducts. This special flange permits 20 mm th. ducts to be joined with extremely low leakage. The bars are supplied in 4 meter lengths. Equivalent ERO code: EZ-FI2L0.', 0, @Cat);

-- ---------- 610009. H polymer bayonet ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'H Polymer Bayonet', N'PID-20-610009', 1, N'PID-20-610009', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Built in shock-resistant polymer, this piece permits "invisible flanges" to be connected. Supplied in 4 meter rods. Equivalent ERO code: EZ-FH00L0.', 0, @Cat);

-- ---------- 610010. Reinforcement section bar aluminium ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Reinforcement Section Bar Aluminium', N'PID-20-610010', 1, N'PID-20-610010', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Special high stiffness aluminium alloy reinforcement section bar. Bars are supplied in 4 meter rods. Equivalent ERO code: EZ-FR00L0.', 0, @Cat);

-- ---------- 610011. Aluminium shaped disk ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Aluminium Shaped Disk 100 mm', N'PID-20-610011', 1, N'PID-20-610011', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Aluminium disk to distribute the pressure created at the centre over a wider surface to prevent damage to the panel. Disk diameter 100 mm, hole diameter 10 mm. Equivalent ERO code: EZ-AD90L0.', 0, @Cat);

-- ---------- 610012. Self threading screws ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Self-Threading Screws (Hexagon Head with Washer)', N'PID-20-610012', 1, N'PID-20-610012', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Hexagon head self-threading screws with washer. Used to fasten reinforcement section bars, wing-profile turning vanes and splitters in elbows, etc. Equivalent ERO code: EZ-ASC230.', 0, @Cat);

-- ---------- 610013. VCD Volume Control Damper ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'VCD Volume Control Damper', N'PID-20-610013', 1, N'PID-20-610013', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Volume Control Damper (VCD) to maintain or control the air volume inside the duct. Specifically designed for low pressure duct system. Available in 20 mm and 30 mm duct thickness.', 0, @Cat);

-- ---------- 610014. Paint glue 15 kg ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Paint Glue 15 kg', N'PID-20-610014', 1, N'PID-20-610014', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Special glue formulated to obtain perfect adhesion on easy panels foam. The product is supplied ready-to-use. Dilution is possible with special solvent. Pack: 15 kg. Equivalent ERO code: EZ-AG 90L0.', 0, @Cat);

-- ---------- 610015. Easy aluminium tape ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Easy Aluminium Tape', N'PID-20-610015', 1, N'PID-20-610015', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Self-adhesive aluminium tape to use in the construction of the ducts. Equivalent ERO code: EZ-AT89L0.', 0, @Cat);

-- ---------- 610016. Duct sealant ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Duct Sealant 280 cc', N'PID-20-610016', 1, N'PID-20-610016', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Single component silicone sealant. 280 cc stick. Equivalent ERO code: EZ-AS90L0.', 0, @Cat);

-- ---------- 610017. Profiles glue 500 gr ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Profiles Glue 500 gr', N'PID-20-610017', 1, N'PID-20-610017', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Medium-viscosity adhesive for the gluing of aluminium and polymer section bars. 500 gr pack. Equivalent ERO code: EZ-AG85L0.', 0, @Cat);

-- =====================================================================
-- 30 mm SERIES (PID-30-62xxxx)
-- =====================================================================

-- ---------- 620001. Invisible flange joint aluminium 30 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Invisible Flange Joint Aluminium 30 mm', N'PID-30-620001', 1, N'PID-30-620001', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Invisible flange joint, aluminium, for 30 mm thick ducts. This special aluminium flange permits 30 mm th. ducts to be joined with extremely low leakage. The bars are supplied in 4 meter lengths. Equivalent ERO code: EZ-FI03L0.', 0, @Cat);

-- ---------- 620002. Tee connector flange joint 30 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Tee Connector Flange Joint 30 mm', N'PID-30-620002', 1, N'PID-30-620002', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Tee connector flange joint for 30 mm ducts. This flange permits the flanging of one duct into the side of another take-off as tap-in or plenum chamber. The bars are supplied in 4 meter length. Equivalent ERO code: EZ-FT03L0.', 0, @Cat);

-- ---------- 620003. Covering angle 30 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Covering Angle 30 mm', N'PID-30-620003', 1, N'PID-30-620003', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Grey polymer covering angle for 30 mm ducts. Equivalent ERO code: EZ-AP93L0.', 0, @Cat);

-- ---------- 620004. Zinc-coated steel angle bracket 30 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Zinc-Coated Steel Angle Bracket 30 mm', N'PID-30-620004', 1, N'PID-30-620004', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Zinc-coated steel angle bracket for 30 mm ducts, 1.5 mm thick zinc-coated steel. Equivalent ERO code: EZ-AZ93L0.', 0, @Cat);

-- ---------- 620005. "U" section bar aluminium 30 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'"U" Section Bar Aluminium 30 mm', N'PID-30-620005', 1, N'PID-30-620005', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. "U" section bar in aluminium, 30 mm. Used for fastening of anti-vibration joints, grills and volume control dampers. Supplied in 4 meter rods. Equivalent ERO code: EZ-FU03L0.', 0, @Cat);

-- ---------- 620006. "F" section bar aluminium 30 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'"F" Section Bar Aluminium 30 mm', N'PID-30-620006', 1, N'PID-30-620006', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. "F" section bar in aluminium, 30 mm. Permits all accessories with fastening frames higher than 30 mm to be fastened to the ducts. Supplied in 4 meter rods. Equivalent ERO code: EZ-FF03L0.', 0, @Cat);

-- ---------- 620007. Chair section bar aluminium 30 mm ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Chair Section Bar Aluminium 30 mm', N'PID-30-620007', 1, N'PID-30-620007', 0, @Brand, GETDATE(),
    N'PID pre-insulated duct system accessory. Chair section bar in aluminium, 30 mm. Used to fasten ducts to air handling units and in the assembly of linear diffusers. Supplied in 4 meter rods. Equivalent ERO code: EZ-FC03L0.', 0, @Cat);
