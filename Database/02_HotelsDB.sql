-- База данных: Оценка отелей
USE master;
GO
IF DB_ID(N'HotelsDB') IS NOT NULL
BEGIN
    ALTER DATABASE HotelsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HotelsDB;
END
GO

CREATE DATABASE HotelsDB;
GO

USE HotelsDB;
GO

CREATE TABLE Users (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Login    NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email    NVARCHAR(100) NOT NULL
);

CREATE TABLE Hotels (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(150) NOT NULL,
    City        NVARCHAR(100) NOT NULL,
    Address     NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NOT NULL
);

CREATE TABLE Reviews (
    Id                  INT IDENTITY(1,1) PRIMARY KEY,
    HotelId             INT NOT NULL REFERENCES Hotels(Id),
    UserId              INT NOT NULL REFERENCES Users(Id),
    CleanlinessRating   INT NOT NULL CHECK (CleanlinessRating BETWEEN 1 AND 5),
    ServiceRating       INT NOT NULL CHECK (ServiceRating BETWEEN 1 AND 5),
    ComfortRating       INT NOT NULL CHECK (ComfortRating BETWEEN 1 AND 5),
    LocationRating      INT NOT NULL CHECK (LocationRating BETWEEN 1 AND 5),
    Comment             NVARCHAR(1000) NULL,
    ReviewDate          DATETIME NOT NULL DEFAULT GETDATE()
);

INSERT INTO Users (Login, Password, FullName, Email) VALUES
(N'demo', N'1234', N'Демо Пров', N'demo@mail.ru');

INSERT INTO Hotels (Name, City, Address, Description) VALUES
(N'Grand Plaza', N'Москва', N'ул. Тверская, 10', N'Пятизвёздочный отель в центре города'),
(N'Северный бриз', N'Санкт-Петербург', N'Невский пр., 25', N'Уютный отель у канала'),
(N'Горный отдых', N'Сочи', N'ул. Морская, 5', N'Отель с видом на море');

GO
