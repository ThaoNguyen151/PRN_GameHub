--
-- File: Enhanced_GameHub.sql
-- Description: Enhanced GameHub database with image upload, file storage, payment, and additional features
--

-- Create the database
USE master;
GO

IF DB_ID('GameHubProject') IS NOT NULL
    DROP DATABASE GameHubProject;
GO

CREATE DATABASE GameHubProject;
GO

USE GameHubProject;
GO

-- Set ANSI NULLS and QUOTED IDENTIFIER for standard behavior
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE [User] (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Role NVARCHAR(20) DEFAULT 'Player', -- Player, Developer, Admin
    PasswordHash NVARCHAR(256) NOT NULL,
    JoinDate DATETIME NOT NULL DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    LastLoginDate DATETIME,
    ProfilePictureUrl NVARCHAR(500)
);

-- 1. Create the GameCategory table
CREATE TABLE GameCategory (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
);

-- 2. Create the Developer table
CREATE TABLE Developer (

    DeveloperId INT PRIMARY KEY IDENTITY(1,1),
	UserId INT UNIQUE NOT NULL,
    DeveloperName NVARCHAR(200) NOT NULL UNIQUE,
    Website NVARCHAR(250),
    Country NVARCHAR(100),
	FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- 3. Create the User table

-- 4. Enhanced Game table with media support
CREATE TABLE Game (
    GameId INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Price DECIMAL(18,2) NOT NULL CHECK (Price >= 0),
    ReleaseDate DATE,
    DeveloperId INT,
    CategoryId INT,
    AgeRating NVARCHAR(10), -- E, T, M, etc.
    GameSize BIGINT, -- Size in bytes
    Version NVARCHAR(50) DEFAULT '1.0',
    IsActive BIT DEFAULT 1,
    CountPlayer INT DEFAULT 0,
    FOREIGN KEY (DeveloperId) REFERENCES Developer(DeveloperId),
    FOREIGN KEY (CategoryId) REFERENCES GameCategory(CategoryId)
);

-- 5. Game Media table for images and videos
CREATE TABLE GameMedia (
    MediaId INT PRIMARY KEY IDENTITY(1,1),
    GameId INT NOT NULL,
    MediaType NVARCHAR(20) NOT NULL, -- 'thumbnail', 'screenshot', 'video', 'banner'
    MediaUrl NVARCHAR(500) NOT NULL,
    CloudinaryPublicId NVARCHAR(200), -- For Cloudinary integration
    UploadDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (GameId) REFERENCES Game(GameId) ON DELETE CASCADE
);

-- 6. Game Files table for downloadable content
CREATE TABLE GameFile (
    FileId INT PRIMARY KEY IDENTITY(1,1),
    GameId INT NOT NULL,
    FileName NVARCHAR(200) NOT NULL,
    FileUrl NVARCHAR(500) NOT NULL,
    FileSize BIGINT NOT NULL, -- Size in bytes
    FileType NVARCHAR(50) NOT NULL, -- 'installer', 'patch', 'dlc'
    Platform NVARCHAR(50), -- 'Windows', 'Mac', 'Linux'
    IsActive BIT DEFAULT 1,
    UploadDate DATETIME DEFAULT GETDATE(),
    DownloadCount INT DEFAULT 0,
    FOREIGN KEY (GameId) REFERENCES Game(GameId) ON DELETE CASCADE
);

-- 7. Enhanced Player table
CREATE TABLE Player (
    PlayerId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT UNIQUE NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    DisplayName NVARCHAR(100),
    LastLogin DATETIME,
    Country NVARCHAR(100),
    FOREIGN KEY (UserId) REFERENCES [User](UserId)
);

-- 8. Enhanced PlayerGame table (Game Library)
CREATE TABLE PlayerGame (
    PlayerId INT NOT NULL,
    GameId INT NOT NULL,
    PurchaseDate DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (PlayerId, GameId),
    FOREIGN KEY (PlayerId) REFERENCES Player(PlayerId),
    FOREIGN KEY (GameId) REFERENCES Game(GameId)
);

-- 9. Payment Methods table
CREATE TABLE PaymentMethod (
    PaymentMethodId INT PRIMARY KEY IDENTITY(1,1),
    MethodName NVARCHAR(50) NOT NULL, -- 'Credit Card', 'PayPal', 'Bank Transfer', etc.
    IsActive BIT DEFAULT 1
);

CREATE TABLE Payment (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    PlayerId INT NOT NULL,
    GameId INT NOT NULL,
    PaymentMethodId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Completed, Failed
    TransactionCode NVARCHAR(200),        -- Mã giao dịch từ cổng thanh toán
    FOREIGN KEY (PlayerId) REFERENCES [User](UserId),
    FOREIGN KEY (GameId) REFERENCES Game(GameId),
    FOREIGN KEY (PaymentMethodId) REFERENCES PaymentMethod(PaymentMethodId)
);




--
-- Insert sample data
--

-- Insert User data
SET IDENTITY_INSERT [User] ON;
INSERT INTO [User] (UserId, Email, Role, PasswordHash, JoinDate, ProfilePictureUrl) VALUES
    (1, N'john.doe@email.com', N'Developer', N'1', '2023-01-15 10:30:00', N'/avatars/john.jpg'),
    (2, N'jane.smith@email.com', N'Developer', N'2', '2023-02-20 12:45:00', N'/avatars/jane.jpg'),
    (3, N'peter.jones@email.com', N'Player', N'1', '2023-03-05 15:00:00', N'/avatars/peter.jpg'),
    (4, N'lisa.wong@email.com', N'Player', N'1', '2023-04-10 09:00:00', N'/avatars/lisa.jpg'),
    (5, N'admin@gamehub.com', N'Admin', N'1', '2023-01-01 00:00:00', N'/avatars/admin.jpg');
SET IDENTITY_INSERT [User] OFF;


-- Insert GameCategory data
SET IDENTITY_INSERT GameCategory ON;
INSERT INTO GameCategory (CategoryId, CategoryName) VALUES
    (1, N'Action'),
    (2, N'Adventure'),
    (3, N'RPG'),
    (4, N'Strategy'),
    (5, N'Simulation'),
    (6, N'Sports'),
    (7, N'Racing'),
    (8, N'Puzzle');
SET IDENTITY_INSERT GameCategory OFF;


-- Insert Developer data (gắn với UserId 1 và 2 ở trên)
SET IDENTITY_INSERT Developer ON;
INSERT INTO Developer (DeveloperId, UserId, DeveloperName, Website, Country) VALUES
    (1, 1, N'CD Projekt Red', N'https://en.cdprojektred.com/', N'Poland'),
    (2, 2, N'Ubisoft', N'https://www.ubisoft.com/',  N'France');
SET IDENTITY_INSERT Developer OFF;


-- Insert Game data (bỏ cột ShortDescription, AverageRating, TotalRatings)
SET IDENTITY_INSERT Game ON;
INSERT INTO Game (GameId, Title, Description, Price, ReleaseDate, DeveloperId, CategoryId, AgeRating, GameSize) VALUES
    (1, N'The Witcher 3: Wild Hunt', 
        N'A story-driven, next-generation open world role-playing game set in a visually stunning fantasy universe full of meaningful choices and impactful consequences.',
        29.99, '2015-05-19', 1, 3, N'M', 50000000000),
    (2, N'Assassin''s Creed Valhalla', 
        N'Become Eivor, a legendary Viking raider on a quest for glory. Explore England''s Dark Ages as you raid your enemies, grow your settlement, and build your political power.',
        59.99, '2020-11-10', 2, 1, N'M', 45000000000),
    (3, N'FIFA 23', 
        N'FIFA 23 brings even more of the action and realism of football to the pitch in The World''s Game.',
        69.99, '2022-09-30', 2, 6, N'E', 35000000000);
SET IDENTITY_INSERT Game OFF;


-- Insert Player data
SET IDENTITY_INSERT Player ON;
INSERT INTO Player (PlayerId, UserId, Username, DisplayName, LastLogin, Country) VALUES
    (1, 3, N'P-J_23', N'Peter Jones', '2024-06-20 20:30:00', N'Vietnam'),
    (2, 4, N'Lisa_Gaming', N'Lisa Wong', '2024-06-21 19:15:00', N'Vietnam');
SET IDENTITY_INSERT Player OFF;


-- Insert PaymentMethod data
SET IDENTITY_INSERT PaymentMethod ON;
INSERT INTO PaymentMethod (PaymentMethodId, MethodName) VALUES
    (1, N'Credit Card'),
    (2, N'PayPal'),
    (3, N'VNPay');
SET IDENTITY_INSERT PaymentMethod OFF;


-- Insert GameMedia data (bỏ AltText, DisplayOrder)
INSERT INTO GameMedia (GameId, MediaType, MediaUrl) VALUES
    (1, 'thumbnail', '/game-images/witcher3/thumbnail.jpg'),
    (1, 'screenshot', '/game-images/witcher3/screenshot1.jpg'),
    (1, 'screenshot', '/game-images/witcher3/screenshot2.jpg'),
    (2, 'thumbnail', '/game-images/valhalla/thumbnail.jpg'),
    (2, 'banner', '/game-images/valhalla/banner.jpg'),
    (3, 'thumbnail', '/game-images/fifa23/thumbnail.jpg');