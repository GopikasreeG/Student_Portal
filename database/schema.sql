/* StudentPortal database - run with SSMS or:
   sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\schema.sql  */
IF DB_ID(N'StudentPortalDb') IS NULL
    CREATE DATABASE StudentPortalDb;
GO
USE StudentPortalDb;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id            INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    Name          NVARCHAR(100)  NOT NULL,
    DateOfBirth   DATE           NOT NULL,
    Designation   NVARCHAR(10)   NOT NULL CONSTRAINT CK_Users_Designation CHECK (Designation IN (N'Teacher', N'Student')),
    Email         NVARCHAR(256)  NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash  NVARCHAR(512)  NOT NULL,
    CreatedAt     DATETIME2      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
CREATE TABLE dbo.Courses (
    Id          INT IDENTITY(1,1) CONSTRAINT PK_Courses PRIMARY KEY,
    Title       NVARCHAR(150)  NOT NULL,
    Description NVARCHAR(1000) NULL,
    Credits     INT            NOT NULL CONSTRAINT CK_Courses_Credits CHECK (Credits BETWEEN 1 AND 10),
    CreatedAt   DATETIME2      NOT NULL CONSTRAINT DF_Courses_CreatedAt DEFAULT SYSUTCDATETIME()
);
GO

CREATE OR ALTER PROCEDURE dbo.usp_CreateCourse
    @Title       NVARCHAR(150),
    @Description NVARCHAR(1000),
    @Credits     INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Courses (Title, Description, Credits) VALUES (@Title, @Description, @Credits);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO

-- Sample data
IF NOT EXISTS (SELECT 1 FROM dbo.Courses)
INSERT INTO dbo.Courses (Title, Description, Credits) VALUES
 (N'Mathematics I',   N'Algebra and calculus basics', 4),
 (N'Computer Science',N'Programming fundamentals',    3),
 (N'Physics',         N'Mechanics and waves',         3);
GO
