-- SQL Server script to create CoffeeDB and tables with sample data.
IF EXISTS(SELECT * FROM sys.databases WHERE name = 'CoffeeDB')
BEGIN
    ALTER DATABASE CoffeeDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CoffeeDB;
END
CREATE DATABASE CoffeeDB;
GO
USE CoffeeDB;
GO

CREATE TABLE Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100),
    Username NVARCHAR(50),
    [Password] NVARCHAR(200)
);

CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100),
    Phone NVARCHAR(20)
);

CREATE TABLE MenuItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100),
    Price DECIMAL(10,2)
);

CREATE TABLE Invoices (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceDate DATETIME,
    CustomerId INT NULL,
    EmployeeId INT NULL,
    Total DECIMAL(10,2) DEFAULT 0
);

CREATE TABLE InvoiceItems (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceId INT,
    MenuItemId INT,
    Quantity INT,
    SubTotal DECIMAL(10,2),
    CONSTRAINT FK_InvoiceItems_Invoices FOREIGN KEY (InvoiceId) REFERENCES Invoices(Id),
    CONSTRAINT FK_InvoiceItems_MenuItems FOREIGN KEY (MenuItemId) REFERENCES MenuItems(Id)
);

-- Sample data (passwords hashed with SHA256)
INSERT INTO Employees ([Name], Username, [Password]) VALUES (N'Admin', 'admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9');
INSERT INTO Employees ([Name], Username, [Password]) VALUES (N'Người bán', 'seller', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92');

INSERT INTO Customers ([Name], Phone) VALUES (N'Khách A', '0123456789');
INSERT INTO Customers ([Name], Phone) VALUES (N'Khách B', '0987654321');

INSERT INTO MenuItems ([Name], Price) VALUES (N'Cà phê đen', 20.00);
INSERT INTO MenuItems ([Name], Price) VALUES (N'Cà phê sữa', 25.00);
INSERT INTO MenuItems ([Name], Price) VALUES (N'Sinh tố xoài', 35.00);
GO
