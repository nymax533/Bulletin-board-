
CREATE DATABASE BulletinBoardDb;
GO

USE BulletinBoardDb;
GO


CREATE TABLE Announcements
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    CreatedDate DATETIME NOT NULL,
    Status BIT NOT NULL,
    Category NVARCHAR(100),
    SubCategory NVARCHAR(100)
)
GO



CREATE PROCEDURE sp_GetAllAnnouncements
AS
BEGIN
    SELECT
        Id,
        Title,
        Description,
        CreatedDate,
        Status,
        Category,
        SubCategory
    FROM Announcements
    ORDER BY CreatedDate DESC
END
GO

CREATE PROCEDURE sp_GetAnnouncementById
    @Id INT
AS
BEGIN
    SELECT
        Id,
        Title,
        Description,
        CreatedDate,
        Status,
        Category,
        SubCategory
    FROM Announcements
    WHERE Id = @Id
END
GO

CREATE PROCEDURE sp_CreateAnnouncement
    @Title NVARCHAR(200),
    @Description NVARCHAR(MAX),
    @Status BIT,
    @Category NVARCHAR(100),
    @SubCategory NVARCHAR(100)
AS
BEGIN
    INSERT INTO Announcements
    (
        Title,
        Description,
        CreatedDate,
        Status,
        Category,
        SubCategory
    )
    VALUES
    (
        @Title,
        @Description,
        GETDATE(),
        @Status,
        @Category,
        @SubCategory
    );
    
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

CREATE PROCEDURE sp_UpdateAnnouncement
    @Id INT,
    @Title NVARCHAR(200),
    @Description NVARCHAR(MAX),
    @Status BIT,
    @Category NVARCHAR(100),
    @SubCategory NVARCHAR(100)
AS
BEGIN
    UPDATE Announcements
    SET
        Title = @Title,
        Description = @Description,
        Status = @Status,
        Category = @Category,
        SubCategory = @SubCategory
    WHERE Id = @Id;
    
    SELECT @@ROWCOUNT AS AffectedRows;
END
GO

CREATE PROCEDURE sp_DeleteAnnouncement
    @Id INT
AS
BEGIN
    DELETE FROM Announcements
    WHERE Id = @Id;
    
    SELECT @@ROWCOUNT AS AffectedRows;
END
GO
