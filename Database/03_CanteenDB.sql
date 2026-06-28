-- База данных: Сборка обеда в столовой
USE master;
GO
IF DB_ID(N'CanteenDB') IS NOT NULL
BEGIN
    ALTER DATABASE CanteenDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CanteenDB;
END
GO

CREATE DATABASE CanteenDB;
GO

USE CanteenDB;
GO

CREATE TABLE DishTypes (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Dishes (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    TypeId      INT NOT NULL REFERENCES DishTypes(Id),
    Price       DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(200) NULL
);

CREATE TABLE Combos (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Price       DECIMAL(10,2) NOT NULL,
    Description NVARCHAR(200) NULL
);

CREATE TABLE ComboDishes (
    ComboId INT NOT NULL REFERENCES Combos(Id),
    DishId  INT NOT NULL REFERENCES Dishes(Id),
    PRIMARY KEY (ComboId, DishId)
);

CREATE TABLE Seats (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    SeatNumber INT NOT NULL UNIQUE,
    IsOccupied BIT NOT NULL DEFAULT 0
);

CREATE TABLE Orders (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    SeatId        INT NOT NULL REFERENCES Seats(Id),
    PaymentMethod NVARCHAR(20) NOT NULL,
    CashGiven     DECIMAL(10,2) NULL,
    TotalPrice    DECIMAL(10,2) NOT NULL,
    OrderDate     DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE OrderItems (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES Orders(Id),
    DishId  INT NULL REFERENCES Dishes(Id),
    ComboId INT NULL REFERENCES Combos(Id)
);

INSERT INTO DishTypes (Name) VALUES (N'Суп'), (N'Второе'), (N'Салат'), (N'Напиток');

INSERT INTO Dishes (Name, TypeId, Price, Description) VALUES
(N'Борщ', 1, 120.00, N'Классический борщ'),
(N'Суп-пюре', 1, 100.00, N'Овощной суп-пюре'),
(N'Котлета с пюре', 2, 180.00, N'Домашняя котлета'),
(N'Рыба с рисом', 2, 200.00, N'Запечённая рыба'),
(N'Оливье', 3, 90.00, N'Классический салат'),
(N'Цезарь', 3, 130.00, N'Салат Цезарь'),
(N'Компот', 4, 40.00, N'Ягодный компот'),
(N'Чай', 4, 30.00, N'Чёрный чай');

INSERT INTO Combos (Name, Price, Description) VALUES
(N'Обед №1', 350.00, N'Борщ + котлета + компот'),
(N'Обед №2', 380.00, N'Суп-пюре + рыба + чай');

INSERT INTO ComboDishes (ComboId, DishId) VALUES (1, 1), (1, 3), (1, 7), (2, 2), (2, 4), (2, 8);

INSERT INTO Seats (SeatNumber, IsOccupied) VALUES
(1, 0), (2, 0), (3, 1), (4, 0), (5, 0), (6, 1);

GO
