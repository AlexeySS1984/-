-- База данных: Регистрация на конференции
USE master;
GO
IF DB_ID(N'ConferenceDB') IS NOT NULL
BEGIN
    ALTER DATABASE ConferenceDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ConferenceDB;
END
GO

CREATE DATABASE ConferenceDB;
GO

USE ConferenceDB;
GO

CREATE TABLE Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Login        NVARCHAR(50) NOT NULL UNIQUE,
    Password     NVARCHAR(100) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(100) NOT NULL,
    Phone        NVARCHAR(20) NULL,
    Organization NVARCHAR(150) NULL
);

CREATE TABLE Conferences (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NOT NULL,
    StartDate   DATE NOT NULL,
    EndDate     DATE NOT NULL,
    Location    NVARCHAR(200) NOT NULL,
    Speaker     NVARCHAR(150) NOT NULL
);

CREATE TABLE Registrations (
    Id               INT IDENTITY(1,1) PRIMARY KEY,
    ConferenceId     INT NOT NULL REFERENCES Conferences(Id),
    UserId           INT NOT NULL REFERENCES Users(Id),
    RegistrationDate DATETIME NOT NULL DEFAULT GETDATE(),
    UNIQUE (ConferenceId, UserId)
);

INSERT INTO Users (Login, Password, FullName, Email, Phone, Organization) VALUES
(N'demo', N'1234', N'Иванов Иван', N'ivanov@mail.ru', N'+7-900-111-22-33', N'ООО Техно'),
(N'maria', N'1234', N'Петрова Мария', N'petrova@mail.ru', N'+7-900-444-55-66', N'ИТ Академия');

INSERT INTO Conferences (Title, Description, StartDate, EndDate, Location, Speaker) VALUES
(N'IT Summit 2026', N'Конференция по информационным технологиям', CAST(GETDATE() AS DATE), DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), N'Москва, Экспоцентр', N'А. Смирнов'),
(N'Data Science Day', N'Машинное обучение и анализ данных', DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), N'Санкт-Петербург, Лофт', N'Еслимова Е.'),
(N'Web Dev Forum', N'Современная веб-разработка', DATEADD(DAY, 10, CAST(GETDATE() AS DATE)), DATEADD(DAY, 11, CAST(GETDATE() AS DATE)), N'Казань, IT Park', N'К. Волков'),
(N'Cyber Security', N'Безопасность информационных систем', CAST(GETDATE() AS DATE), CAST(GETDATE() AS DATE), N'Новосибирск, Tech Hub', N'Д. Орлов');

INSERT INTO Registrations (ConferenceId, UserId) VALUES (1, 1);

GO
