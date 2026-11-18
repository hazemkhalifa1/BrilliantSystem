-- =====================================================================
-- JHCOOL Spare Parts - JH18AP-18D8-B1 (JH 18000, Down discharge)
-- 18 parts, codes JH-620001 .. JH-620018
-- Brand: Jhcool (423DC0E6-FB03-4289-8612-AE94C860AB6D)
-- New category: Spare Parts | ProductType: 1 (SparePart) | Prices: 0
-- =====================================================================

DECLARE @Brand uniqueidentifier = '423DC0E6-FB03-4289-8612-AE94C860AB6D';
DECLARE @Cat  uniqueidentifier;

-- ---------- Category: Spare Parts (Jhcool) ----------
IF NOT EXISTS (SELECT 1 FROM dbo.ProductCategories WHERE Name = N'Spare Parts' AND BrandId = @Brand)
BEGIN
    SET @Cat = NEWID();
    INSERT INTO dbo.ProductCategories (Id, Name, BrandId, CreatedAt)
    VALUES (@Cat, N'Spare Parts', @Brand, GETDATE());
END
ELSE
    SET @Cat = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'Spare Parts' AND BrandId = @Brand);

-- ---------- 1. Top Cover ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Top Cover 1160x1160mm', N'SP-JH-620001', 1, N'JH-620001', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter, air flow 18000 m3/h, body 1160x1160x940mm. Top casing panel 1160x1160mm.', 0, @Cat);

-- ---------- 2. Pillar ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Pillar (Body 1160x1160x940mm)', N'SP-JH-620002', 1, N'JH-620002', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Support pillar for the body 1160x1160x940mm, net weight 80 kg / gross weight 90 kg.', 0, @Cat);

-- ---------- 3. Fan Tub ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Fan Tub (Body 1160x1160x940mm)', N'SP-JH-620003', 1, N'JH-620003', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Axial fan tub for the body 1160x1160x940mm, vent size 675x675mm (down), air flow 18000 m3/h.', 0, @Cat);

-- ---------- 4. Water Distributor ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Distributor (Pad Width 900mm)', N'SP-JH-620004', 1, N'JH-620004', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Distributes water evenly over the cooling pad (840+30)x900x120mm, water consumption 15-20 L/h.', 0, @Cat);

-- ---------- 5. Side Panel ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Side Panel 1160x1160mm', N'SP-JH-620005', 1, N'JH-620005', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter, body 1160x1160x940mm. Side casing panel 1160x1160mm.', 0, @Cat);

-- ---------- 6. Bottom Tank ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Bottom Tank 30L', N'SP-JH-620006', 1, N'JH-620006', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Bottom water tank, capacity 30 L, water consumption 15-20 L/h, auto water inlet / auto drain / pump protection.', 0, @Cat);

-- ---------- 7. Cooling Pad ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Cooling Pad (840+30)x900x120mm', N'SP-JH-620007', 1, N'JH-620007', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Cooling pad, height x width x thickness: (840+30)x900x120mm.', 0, @Cat);

-- ---------- 8. Water Pump ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Pump 220V/50Hz (Tank 30L)', N'SP-JH-620008', 1, N'JH-620008', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Circulation water pump, 1PH 220V/50Hz, for the 30 L tank, water consumption 15-20 L/h, pump protection yes.', 0, @Cat);

-- ---------- 9. Water Level Sensor ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Level Sensor (Tank 30L)', N'SP-JH-620009', 1, N'JH-620009', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Water level sensor for the 30 L tank, auto water inlet yes.', 0, @Cat);

-- ---------- 10. Motor with 1.1kw ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Motor 1.1kW 220V/50Hz', N'SP-JH-620010', 1, N'JH-620010', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge. Axial fan motor, 1.1 kW, 1PH 220V/50Hz, 16-speed inverter, fan type axial, air flow 18000 m3/h, static pressure 180 Pa.', 0, @Cat);

-- ---------- 11. PCB ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'PCB 16-Speed Inverter (Touch Screen + Remote)', N'SP-JH-620011', 1, N'JH-620011', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz. Main control PCB, 16-speed inverter control, intelligent touch screen control + remote, intelligent clean yes, exhaust yes (down/top).', 0, @Cat);

-- ---------- 12. Water Inlet Valve ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Inlet Valve 220V', N'SP-JH-620012', 1, N'JH-620012', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Solenoid water inlet valve, 220V, auto water inlet yes.', 0, @Cat);

-- ---------- 13. Drain Valve ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Drain Valve (Auto Drain)', N'SP-JH-620013', 1, N'JH-620013', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Drain valve with auto drain function, 30 L tank.', 0, @Cat);

-- ---------- 14. 11-blade axial fan ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Axial Fan 11-Blade 18000 m3/h', N'SP-JH-620014', 1, N'JH-620014', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge. 11-blade axial fan, air flow 18000 m3/h, static pressure 180 Pa, driven by the 1.1 kW motor.', 0, @Cat);

-- ---------- 15. LCD Wall controller with thermostat sensor ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'LCD Wall Controller with Thermostat Sensor', N'SP-JH-620015', 1, N'JH-620015', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. LCD wall controller with thermostat sensor, intelligent touch screen control + remote, group control optional, thermostatic yes.', 0, @Cat);

-- ---------- 16. Filter net Set ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Filter Net Set (840+30)x900x120mm', N'SP-JH-620016', 1, N'JH-620016', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Filter net set for the cooling pad (840+30)x900x120mm.', 0, @Cat);

-- ---------- 17. Motor bracket ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Motor Bracket (1.1kW Motor)', N'SP-JH-620017', 1, N'JH-620017', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Mounting bracket for the 1.1 kW axial fan motor.', 0, @Cat);

-- ---------- 18. Cooling pad holder Set ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Cooling Pad Holder Set (840+30)x900x120mm', N'SP-JH-620018', 1, N'JH-620018', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH18AP-18D8-B1 (JH 18000 evaporative cooler). Down discharge, 1PH 220V/50Hz, 16-speed inverter. Cooling pad holder set for the cooling pad (840+30)x900x120mm.', 0, @Cat);
