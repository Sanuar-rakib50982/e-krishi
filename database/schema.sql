-- E-Krishi database (SQL Server)
-- Run this in SQL Server Management Studio (SSMS).

CREATE DATABASE E_Krishi_DB;
GO
USE E_Krishi_DB;
GO

CREATE TABLE Users (
    UserID   INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(100),
    Phone    NVARCHAR(20),
    Password NVARCHAR(100),
    Role     NVARCHAR(50)      -- N'কৃষক' (farmer), N'কৃষি অফিসার' (officer) or N'অ্যাডমিন' (admin)
);

CREATE TABLE Crops (
    CropID          INT PRIMARY KEY IDENTITY(1,1),
    FarmerPhone     NVARCHAR(20),
    CropName        NVARCHAR(100),
    Season          NVARCHAR(50),
    LandArea        FLOAT,
    SeedType        NVARCHAR(100),
    CultivationTips NVARCHAR(MAX),
    EstimatedYield  FLOAT,
    EstimatedCost   FLOAT,
    EntryDate       DATETIME
);

CREATE TABLE MarketInfo (
    Id                INT PRIMARY KEY IDENTITY,
    Phone             NVARCHAR(20),
    CropName          NVARCHAR(100),
    Quantity          INT,
    SellingPricePerKg DECIMAL(10,2),
    BuyerName         NVARCHAR(100)
);

CREATE TABLE Notices (
    NoticeID  INT PRIMARY KEY IDENTITY,
    Title     NVARCHAR(100),
    Message   NVARCHAR(1000),
    CreatedBy NVARCHAR(100),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- No sample data is needed: open the app and use the registration form
-- to create a farmer, officer or admin account.
