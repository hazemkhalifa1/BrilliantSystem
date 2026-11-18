-- =====================================================================
-- JHCOOL Spare Parts - JH22AP-32D8 (JH 22000, Down discharge)
-- 18 parts, codes JH-630001 .. JH-630018
-- Brand: Jhcool (423DC0E6-FB03-4289-8612-AE94C860AB6D)
-- Category: Spare Parts (reuses the one created with the JH-62 set)
-- Specs: 3PH 380V/50Hz, 2-speed, air flow 22000 m3/h, pressure 200 Pa,
--        body 1340x1340x1130mm (Down), vent 800x800mm, tank 40L,
--        pad (840+30)x900x120mm, consumption 25-30 L/h, noise <73dB(A)
-- Motor named 1.5kW per customer parts list (table states 0.8/1.6KW).
-- ProductType: 1 (SparePart) | Prices: 0
-- =====================================================================

DECLARE @Brand uniqueidentifier = '423DC0E6-FB03-4289-8612-AE94C860AB6D';
DECLARE @Cat  uniqueidentifier = (SELECT Id FROM dbo.ProductCategories WHERE Name = N'Spare Parts' AND BrandId = @Brand);

IF @Cat IS NULL
BEGIN
    SET @Cat = NEWID();
    INSERT INTO dbo.ProductCategories (Id, Name, BrandId, CreatedAt)
    VALUES (@Cat, N'Spare Parts', @Brand, GETDATE());
END

-- ---------- 1. Top Cover ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Top Cover 1340x1340mm', N'SP-JH-630001', 1, N'JH-630001', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed, air flow 22000 m3/h, static pressure 200 Pa, body 1340x1340x1130mm (Down), vent size 800x800mm. Top casing panel 1340x1340mm.', 0, @Cat);

-- ---------- 2. Pillar ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Pillar (Body 1340x1340x1130mm)', N'SP-JH-630002', 1, N'JH-630002', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Support pillar for the body 1340x1340x1130mm, net weight 120 kg / gross weight 135 kg / operating weight 175 kg (Down).', 0, @Cat);

-- ---------- 3. Fan Tub ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Fan Tub (Body 1340x1340x1130mm)', N'SP-JH-630003', 1, N'JH-630003', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Axial fan tub for the body 1340x1340x1130mm, vent size 800x800mm (Down), air flow 22000 m3/h.', 0, @Cat);

-- ---------- 4. Water Distributor ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Distributor (Pad Width 900mm)', N'SP-JH-630004', 1, N'JH-630004', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Distributes water evenly over the cooling pad (840+30)x900x120mm, water consumption 25-30 L/h.', 0, @Cat);

-- ---------- 5. Side Panel ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Side Panel 1340x1340mm', N'SP-JH-630005', 1, N'JH-630005', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed, body 1340x1340x1130mm (Down). Side casing panel 1340x1340mm.', 0, @Cat);

-- ---------- 6. Bottom Tank ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Bottom Tank 40L', N'SP-JH-630006', 1, N'JH-630006', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Bottom water tank, capacity 40 L, water consumption 25-30 L/h, auto water inlet / auto water drain / pump protection.', 0, @Cat);

-- ---------- 7. Cooling Pad ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Cooling Pad (840+30)x900x120mm', N'SP-JH-630007', 1, N'JH-630007', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Cooling pad, height x width x thickness: (840+30)x900x120mm.', 0, @Cat);

-- ---------- 8. Water Pump ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Pump (Tank 40L)', N'SP-JH-630008', 1, N'JH-630008', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Circulation water pump for the 40 L tank, water consumption 25-30 L/h, pump protection yes.', 0, @Cat);

-- ---------- 9. Water Level Sensor ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Level Sensor (Tank 40L)', N'SP-JH-630009', 1, N'JH-630009', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Water level sensor for the 40 L tank, auto water inlet yes.', 0, @Cat);

-- ---------- 10. Motor with 1.5kw ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Motor 1.5kW 380V/50Hz', N'SP-JH-630010', 1, N'JH-630010', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge. Axial fan motor, 1.5 kW per supplied parts list (catalog rating 0.8/1.6 kW), 3PH 380V/50Hz, 2-speed, fan type axial 11 blades, air flow 22000 m3/h, static pressure 200 Pa, cover area 180-220 m2.', 0, @Cat);

-- ---------- 11. PCB ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'PCB 2-Speed Control (LCD + Remote)', N'SP-JH-630011', 1, N'JH-630011', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz. Main control PCB, 2-speed control, LCD + remote control type, phase loss protection yes, overload protection yes, pump protection yes, auto water drain yes.', 0, @Cat);

-- ---------- 12. Water Inlet Valve ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Water Inlet Valve (Auto Water Inlet)', N'SP-JH-630012', 1, N'JH-630012', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Solenoid water inlet valve, auto water inlet yes.', 0, @Cat);

-- ---------- 13. Drain Valve ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Drain Valve (Auto Water Drain)', N'SP-JH-630013', 1, N'JH-630013', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Drain valve with auto water drain function, 40 L tank.', 0, @Cat);

-- ---------- 14. 11-blade axial fan ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Axial Fan 11-Blade 22000 m3/h', N'SP-JH-630014', 1, N'JH-630014', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge. 11-blade axial fan, air flow 22000 m3/h, static pressure 200 Pa, vent size 800x800mm, driven by the 1.5 kW motor.', 0, @Cat);

-- ---------- 15. LCD Wall controller with thermostat sensor ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'LCD Wall Controller with Thermostat Sensor', N'SP-JH-630015', 1, N'JH-630015', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. LCD wall controller with thermostat sensor, LCD + remote control type.', 0, @Cat);

-- ---------- 16. Filter net Set ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Filter Net Set (840+30)x900x120mm', N'SP-JH-630016', 1, N'JH-630016', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Filter net set for the cooling pad (840+30)x900x120mm.', 0, @Cat);

-- ---------- 17. Motor bracket ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Motor Bracket (1.5kW Motor)', N'SP-JH-630017', 1, N'JH-630017', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Mounting bracket for the 1.5 kW axial fan motor.', 0, @Cat);

-- ---------- 18. Cooling pad holder Set ----------
INSERT INTO dbo.Product (Id, Name, ExternalCode, ProductType, InternalCode, PurchasePrice, BrandId, CreatedAt, Description, SellingPrice, CategoryId)
VALUES (NEWID(), N'Cooling Pad Holder Set (840+30)x900x120mm', N'SP-JH-630018', 1, N'JH-630018', 0, @Brand, GETDATE(),
    N'Spare part for JHCOOL JH22AP-32D8 (JH 22000 evaporative cooler). Down discharge, 3PH 380V/50Hz, 2-speed. Cooling pad holder set for the cooling pad (840+30)x900x120mm.', 0, @Cat);
