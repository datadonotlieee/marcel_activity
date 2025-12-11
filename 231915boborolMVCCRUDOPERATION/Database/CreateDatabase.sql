-- =============================================
-- Database: 231915boborolDB
-- Student: 23-1893 Reyes
-- Assignment: SMALL SYSTEM CRUD OPERATION USING ASP.NET MVC, C# ENTITY FRAMEWORK AND MS SQL
-- =============================================

-- Create Database (run this separately if needed)
-- CREATE DATABASE [231915boborolDB];
-- GO
-- USE [231915boborolDB];
-- GO

-- =============================================
-- Table: 231915boborolCOURSE
-- =============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='231915boborolCOURSE' AND xtype='U')
BEGIN
    CREATE TABLE [231915boborolCOURSE] (
        [COURSEID] INT IDENTITY(1,1) PRIMARY KEY,
        [DESCRIPTION] NVARCHAR(255) NOT NULL
    );
    PRINT 'Table 231915boborolCOURSE created successfully.';
END
GO

-- =============================================
-- Table: 231915boborolSTUDENT
-- =============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='231915boborolSTUDENT' AND xtype='U')
BEGIN
    CREATE TABLE [231915boborolSTUDENT] (
        [STUDENTID] INT IDENTITY(1,1) PRIMARY KEY,
        [FNAME] NVARCHAR(100) NOT NULL,
        [LNAME] NVARCHAR(100) NOT NULL,
        [MNAME] NVARCHAR(100) NULL,
        [BDAY] DATE NOT NULL,
        [GENDER] NVARCHAR(10) NOT NULL,
        [COURSEID] INT NOT NULL,
        CONSTRAINT [FK_231915boborolSTUDENT_COURSE] FOREIGN KEY ([COURSEID]) 
            REFERENCES [231915boborolCOURSE]([COURSEID])
    );
    PRINT 'Table 231915boborolSTUDENT created successfully.';
END
GO

-- =============================================
-- Table: 231915boborolUSER
-- =============================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='231915boborolUSER' AND xtype='U')
BEGIN
    CREATE TABLE [231915boborolUSER] (
        [USERID] INT IDENTITY(1,1) PRIMARY KEY,
        [FNAME] NVARCHAR(100) NOT NULL,
        [LNAME] NVARCHAR(100) NOT NULL,
        [MNAME] NVARCHAR(100) NULL,
        [PASSWORD] NVARCHAR(255) NOT NULL
    );
    PRINT 'Table 231915boborolUSER created successfully.';
END
GO

-- =============================================
-- Seed Data: Courses
-- =============================================
IF NOT EXISTS (SELECT * FROM [231915boborolCOURSE])
BEGIN
    SET IDENTITY_INSERT [231915boborolCOURSE] ON;
    
    INSERT INTO [231915boborolCOURSE] ([COURSEID], [DESCRIPTION]) VALUES 
        (1, 'Bachelor of Science in Information Technology'),
        (2, 'Bachelor of Science in Computer Science'),
        (3, 'Bachelor of Science in Civil Engineering'),
        (4, 'Bachelor of Science in Accountancy'),
        (5, 'Bachelor of Science in Business Administration');
    
    SET IDENTITY_INSERT [231915boborolCOURSE] OFF;
    PRINT 'Course seed data inserted successfully.';
END
GO

-- =============================================
-- Seed Data: Students
-- =============================================
IF NOT EXISTS (SELECT * FROM [231915boborolSTUDENT])
BEGIN
    SET IDENTITY_INSERT [231915boborolSTUDENT] ON;
    
    INSERT INTO [231915boborolSTUDENT] ([STUDENTID], [FNAME], [LNAME], [MNAME], [BDAY], [GENDER], [COURSEID]) VALUES 
        (1, 'Juan', 'Dela Cruz', 'Santos', '2000-05-15', 'Male', 1),
        (2, 'Maria', 'Garcia', 'Lopez', '2001-08-22', 'Female', 2),
        (3, 'Pedro', 'Reyes', 'Martinez', '1999-12-03', 'Male', 1),
        (4, 'Ana', 'Santos', 'Rivera', '2000-03-28', 'Female', 3),
        (5, 'Carlos', 'Mendoza', 'Torres', '2001-01-10', 'Male', 4),
        (6, 'Sofia', 'Fernandez', 'Cruz', '2000-07-19', 'Female', 5),
        (7, 'Miguel', 'Ramos', 'Aquino', '1999-11-25', 'Male', 2),
        (8, 'Isabella', 'Torres', 'Bautista', '2001-04-08', 'Female', 1);
    
    SET IDENTITY_INSERT [231915boborolSTUDENT] OFF;
    PRINT 'Student seed data inserted successfully.';
END
GO

-- =============================================
-- Seed Data: Default Admin User
-- Username: Admin, Password: admin123
-- =============================================
IF NOT EXISTS (SELECT * FROM [231915boborolUSER])
BEGIN
    SET IDENTITY_INSERT [231915boborolUSER] ON;
    
    INSERT INTO [231915boborolUSER] ([USERID], [FNAME], [LNAME], [MNAME], [PASSWORD]) VALUES 
        (1, 'Admin', 'User', '', 'admin123');
    
    SET IDENTITY_INSERT [231915boborolUSER] OFF;
    PRINT 'Default admin user created successfully.';
END
GO

-- =============================================
-- Verify Tables Created
-- =============================================
PRINT '';
PRINT '=== Tables Created ===';
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_NAME LIKE '231915boborol%';

PRINT '';
PRINT '=== Data Summary ===';
SELECT 'Courses' AS [Table], COUNT(*) AS [Count] FROM [231915boborolCOURSE]
UNION ALL
SELECT 'Students' AS [Table], COUNT(*) AS [Count] FROM [231915boborolSTUDENT]
UNION ALL
SELECT 'Users' AS [Table], COUNT(*) AS [Count] FROM [231915boborolUSER];
GO
