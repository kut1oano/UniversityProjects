USE master
GO

IF EXISTS (SELECT * FROM sys.databases WHERE name = 'u24892272_HW02_DB')
DROP DATABASE u24892272_HW02_DB
GO

CREATE DATABASE u24892272_HW02_DB;
GO

USE u24892272_HW02_DB;
GO

-- Lookup Tables
CREATE TABLE Categories 
(
    CategoryId INT NOT NULL PRIMARY KEY,
    CategoryName VARCHAR(MAX) NOT NULL
);

CREATE TABLE Suburbs 
(
    SuburbId INT NOT NULL PRIMARY KEY,
    SuburbName NVARCHAR(MAX) NOT NULL
);

CREATE TABLE Users 
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(MAX) NOT NULL,
    LastName NVARCHAR(MAX) NOT NULL,
    PhoneNumber VARCHAR(MAX) NOT NULL
);

-- Dependent Lookup Table (One-to-many relationship)
CREATE TABLE ItemTypes 
(
    ItemTypeId INT NOT NULL PRIMARY KEY,
    TypeName VARCHAR(MAX) NOT NULL,
    CategoryId INT NOT NULL,
    CONSTRAINT FK_ItemTypes_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

-- Transaction Tables
CREATE TABLE FoodItems 
(
    FoodItemId INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(MAX) NOT NULL,
    Quantity INT NOT NULL,
    Storage VARCHAR(MAX) NOT NULL,
    BestBeforeDate DATETIME2 NOT NULL,
    ItemNotes NVARCHAR(MAX) NULL,
    ItemStatus VARCHAR(MAX) NOT NULL,
    ImageString VARCHAR(MAX) NULL,
    CategoryId INT NOT NULL,
    ItemTypeId INT NOT NULL,
    SuburbId INT NOT NULL,
    PostedByUserId INT NOT NULL,
    ClaimedByUserId INT NULL,
    CONSTRAINT FK_FoodItems_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId),
    CONSTRAINT FK_FoodItems_ItemTypes FOREIGN KEY (ItemTypeId) REFERENCES ItemTypes(ItemTypeId),
    CONSTRAINT FK_FoodItems_Suburbs FOREIGN KEY (SuburbId) REFERENCES Suburbs(SuburbId),
    CONSTRAINT FK_FoodItems_Users_PostedBy FOREIGN KEY (PostedByUserId) REFERENCES Users(UserId),
    CONSTRAINT FK_FoodItems_Users_ClaimedBy FOREIGN KEY (ClaimedByUserId) REFERENCES Users(UserId)
);

CREATE TABLE Donations 
(
    DonationId INT IDENTITY(1,1) PRIMARY KEY,
    Amount DECIMAL(18,2) NOT NULL,
    UserId INT NOT NULL,
    CONSTRAINT FK_Donations_Users FOREIGN KEY (UserId) REFERENCES Users(UserId)
);
GO


--========================================================
-- SEED DATA
--========================================================

-- Categories
INSERT INTO Categories (CategoryId, CategoryName) VALUES
    (1, 'Bakery'),
    (2, 'Produce'),
    (3, 'Cooked Meals'),
    (4, 'Dairy'),
    (5, 'Pantry');
GO

-- Food Item Tyeps
-- Links back to the Categories table using the CategoryId foreign key
INSERT INTO ItemTypes (ItemTypeId, TypeName, CategoryId) VALUES
    (1, 'Bread', 1), 
    (2, 'Pastries', 1), 
    (3, 'Cakes', 1),
    (4, 'Fruit', 2), 
    (5, 'Vegetables', 2), 
    (6, 'Herbs', 2),
    (7, 'Curry', 3), 
    (8, 'Stew', 3), 
    (9, 'Rice & Pap', 3), 
    (10, 'Sandwiches', 3),
    (11, 'Milk', 4), 
    (12, 'Yoghurt', 4), 
    (13, 'Cheese', 4),
    (14, 'Tinned Goods', 5), 
    (15, 'Grains & Cereal', 5), 
    (16, 'Beverages', 5);
GO

-- Suburbs
INSERT INTO Suburbs (SuburbId, SuburbName) VALUES
    (1, 'Hatfield'),
    (2, 'Sunnyside'),
    (3, 'Arcadia'),
    (4, 'Brooklyn'),
    (5, 'Menlyn');
GO

-- USERS
INSERT INTO Users (FirstName, LastName, PhoneNumber) VALUES
    ('Kutloano', 'Toti', '082 555 0101'),
    ('Ciána', 'Chetty', '082 555 0102'),
    ('Andani', 'Mafhara', '082 555 0103'),
    ('Ejembi', 'Agbo', '082 555 0104');
GO 