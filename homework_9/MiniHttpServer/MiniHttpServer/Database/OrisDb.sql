IF DB_ID(N'OrisDb') IS NULL
    CREATE DATABASE OrisDb;
GO
USE OrisDb;
GO
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(255) NOT NULL,
        Age INT NOT NULL
    );
END;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (Name, Email, Age)
    VALUES (N'Alex', N'alex@example.com', 20),
           (N'Maria', N'maria@example.com', 21),
           (N'Ivan', N'ivan@example.com', 19);
END;
GO
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Price DECIMAL(18,2) NOT NULL
    );
END;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (Name, Price)
    VALUES (N'Клавиатура', 2500.00), (N'Мышь', 1200.00);
END;
GO
