-- База данных: Сборка автомобиля
USE master;
GO
IF DB_ID(N'CarAssemblyDB') IS NOT NULL
BEGIN
    ALTER DATABASE CarAssemblyDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CarAssemblyDB;
END
GO

CREATE DATABASE CarAssemblyDB;
GO

USE CarAssemblyDB;
GO

CREATE TABLE Users (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Login    NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL
);

CREATE TABLE CarBodies (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(100) NOT NULL,
    BodyType NVARCHAR(50) NOT NULL
);

CREATE TABLE Engines (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL,
    Power      INT NOT NULL,
    CarBodyId  INT NOT NULL REFERENCES CarBodies(Id)
);

CREATE TABLE Transmissions (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Type      NVARCHAR(50) NOT NULL,
    CarBodyId INT NOT NULL REFERENCES CarBodies(Id)
);

CREATE TABLE Wheels (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Size      INT NOT NULL,
    CarBodyId INT NOT NULL REFERENCES CarBodies(Id)
);

CREATE TABLE Interiors (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Material  NVARCHAR(50) NOT NULL,
    CarBodyId INT NOT NULL REFERENCES CarBodies(Id)
);

CREATE TABLE CarConfigurations (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT NOT NULL REFERENCES Users(Id),
    BodyId         INT NOT NULL REFERENCES CarBodies(Id),
    EngineId       INT NOT NULL REFERENCES Engines(Id),
    TransmissionId INT NOT NULL REFERENCES Transmissions(Id),
    WheelId        INT NOT NULL REFERENCES Wheels(Id),
    InteriorId     INT NOT NULL REFERENCES Interiors(Id),
    Name           NVARCHAR(100) NOT NULL,
    CreatedDate    DATETIME NOT NULL DEFAULT GETDATE(),
    IsPublic       BIT NOT NULL DEFAULT 1
);

INSERT INTO Users (Login, Password, FullName) VALUES
(N'demo', N'1234', N'Демо Пользователь');

INSERT INTO CarBodies (Name, BodyType) VALUES
(N'Sedan Sport', N'Седан'),
(N'Cross SUV', N'Кроссовер'),
(N'Compact City', N'Хэтчбек');

INSERT INTO Engines (Name, Power, CarBodyId) VALUES
(N'1.6 Turbo', 150, 1), (N'2.0 Turbo', 200, 1),
(N'2.0 Diesel', 180, 2), (N'3.0 V6', 280, 2),
(N'1.4 Eco', 110, 3), (N'1.8 Hybrid', 140, 3);

INSERT INTO Transmissions (Name, Type, CarBodyId) VALUES
(N'6MT Sport', N'Механика', 1), (N'8AT Premium', N'Автомат', 1),
(N'7DCT', N'Робот', 2), (N'8AT AWD', N'Автомат', 2),
(N'5MT', N'Механика', 3), (N'CVT Eco', N'Вариатор', 3);

INSERT INTO Wheels (Name, Size, CarBodyId) VALUES
(N'17" Alloy', 17, 1), (N'18" Sport', 18, 1),
(N'19" Offroad', 19, 2), (N'20" Premium', 20, 2),
(N'16" Standard', 16, 3), (N'17" City', 17, 3);

INSERT INTO Interiors (Name, Material, CarBodyId) VALUES
(N'Black Leather', N'Кожа', 1), (N'Fabric Sport', N'Ткань', 1),
(N'Beige Leather', N'Кожа', 2), (N'Gray Fabric', N'Ткань', 2),
(N'Black Fabric', N'Ткань', 3), (N'Red Accent', N'Комбинированный', 3);

GO
