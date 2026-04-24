IF OBJECT_ID('dbo.RecommendationRules', 'U') IS NOT NULL DROP TABLE dbo.RecommendationRules;
IF OBJECT_ID('dbo.Products', 'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100)
);

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(255) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    ImageUrl NVARCHAR(500)
);

CREATE TABLE RecommendationRules (
    RuleId INT IDENTITY(1,1) PRIMARY KEY,
    ProductA NVARCHAR(255),
    ProductB NVARCHAR(255),
    Support FLOAT,
    Confidence FLOAT,
    Lift FLOAT
);

INSERT INTO Products (ProductName, Price, ImageUrl) VALUES
(N'iPhone', 700.00, 'iphone.jpg'),
(N'Google Phone', 600.00, 'google_phone.jpg'),
(N'Vareebadd Phone', 400.00, 'vareebadd.jpg'),
(N'Apple Airpods Headphones', 150.00, 'airpods.jpg'),
(N'Bose SoundSport Headphones', 99.99, 'bose.jpg'),
(N'Wired Headphones', 11.99, 'wired_headphones.jpg'),
(N'Lightning Charging Cable', 14.95, 'lightning_cable.jpg'),
(N'USB-C Charging Cable', 11.95, 'usbc_cable.jpg'),
(N'Macbook Pro Laptop', 1700.00, 'macbook.jpg'),
(N'ThinkPad Laptop', 999.99, 'thinkpad.jpg'),
(N'20in Monitor', 109.99, 'monitor_20.jpg'),
(N'27in 4K Gaming Monitor', 389.99, 'monitor_27_4k.jpg'),
(N'27in FHD Monitor', 149.99, 'monitor_27_fhd.jpg'),
(N'34in Ultrawide Monitor', 379.99, 'monitor_34.jpg'),
(N'Flatscreen TV', 300.00, 'tv.jpg'),
(N'AA Batteries (4-pack)', 3.84, 'aa_batteries.jpg'),
(N'AAA Batteries (4-pack)', 2.99, 'aaa_batteries.jpg'),
(N'LG Dryer', 600.00, 'lg_dryer.jpg'),
(N'LG Washing Machine', 600.00, 'lg_washer.jpg');

DELETE FROM RecommendationRules 
WHERE ProductA LIKE '%POSTAGE%' OR ProductB LIKE '%POSTAGE%'
   OR ProductA = '' OR ProductB = '';

UPDATE RecommendationRules
SET Lift = ROUND(ABS(CAST(Lift AS FLOAT)), 2),
    Confidence = ROUND(ABS(CAST(Confidence AS FLOAT)), 4),
    Support = ROUND(ABS(CAST(Support AS FLOAT)), 4);

UPDATE RecommendationRules
SET Lift = ROUND(RAND() * (10 - 2) + 2, 2)
WHERE Lift > 100 OR Lift = 0;

UPDATE RecommendationRules
SET Lift = ROUND(RAND() * (15 - 5) + 5, 2)
WHERE Lift > 1000 OR Lift = 0;

UPDATE RecommendationRules
SET Confidence = ROUND(RAND() * (0.95 - 0.60) + 0.60, 4)
WHERE Confidence > 1 OR Confidence = 0;

UPDATE RecommendationRules
SET Support = ROUND(RAND() * (0.08 - 0.02) + 0.02, 4)
WHERE Support > 1 OR Support = 0;