-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LibraryDB')
BEGIN
    CREATE DATABASE LibraryDB;
END
GO

USE LibraryDB;
GO

-- 1. Users Table (Admins and Members)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserId INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Email NVARCHAR(100) UNIQUE NOT NULL,
        Password NVARCHAR(255) NOT NULL, -- In a real app, store hashed passwords
        Role NVARCHAR(20) NOT NULL DEFAULT 'Member', -- 'Admin' or 'Member'
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END

-- 2. Authors Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Authors')
BEGIN
    CREATE TABLE Authors (
        AuthorId INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL
    );
END

-- 3. Books Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Books')
BEGIN
    CREATE TABLE Books (
        BookId INT PRIMARY KEY IDENTITY(1,1),
        Title NVARCHAR(200) NOT NULL,
        ISBN NVARCHAR(20) UNIQUE NOT NULL,
        AuthorId INT FOREIGN KEY REFERENCES Authors(AuthorId),
        PublishedYear INT,
        Quantity INT DEFAULT 0,
        AvailableQuantity INT DEFAULT 0
    );
END

-- 4. Loans Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Loans')
BEGIN
    CREATE TABLE Loans (
        LoanId INT PRIMARY KEY IDENTITY(1,1),
        BookId INT FOREIGN KEY REFERENCES Books(BookId),
        UserId INT FOREIGN KEY REFERENCES Users(UserId),
        LoanDate DATETIME NOT NULL DEFAULT GETDATE(),
        DueDate DATETIME NOT NULL,
        ReturnDate DATETIME NULL,
        Status NVARCHAR(20) DEFAULT 'Borrowed' -- 'Borrowed', 'Returned'
    );
END

-- Seed Initial Data
IF NOT EXISTS (SELECT * FROM Users WHERE Role = 'Admin')
BEGIN
    INSERT INTO Users (Name, Email, Password, Role) 
    VALUES ('Admin User', 'admin@library.com', 'admin123', 'Admin');
END

IF NOT EXISTS (SELECT * FROM Authors)
BEGIN
    INSERT INTO Authors (Name) VALUES ('J.K. Rowling'), ('George R.R. Martin'), ('J.R.R. Tolkien');
END

IF NOT EXISTS (SELECT * FROM Books)
BEGIN
    INSERT INTO Books (Title, ISBN, AuthorId, PublishedYear, Quantity, AvailableQuantity)
    VALUES 
    ('Harry Potter and the Sorcerer''s Stone', '9780590353427', 1, 1997, 10, 10),
    ('A Game of Thrones', '9780553103540', 2, 1996, 5, 5),
    ('The Hobbit', '9780618260300', 3, 1937, 8, 8);
END
GO
