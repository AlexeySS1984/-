-- BarbershopDB
USE master;
GO
IF DB_ID(N'BarbershopDB') IS NOT NULL
BEGIN
    ALTER DATABASE BarbershopDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BarbershopDB;
END
GO

CREATE DATABASE BarbershopDB;
GO

USE BarbershopDB;
GO

CREATE TABLE Masters (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(100) NOT NULL,
    Specialization NVARCHAR(100) NOT NULL
);

CREATE TABLE Hairstyles (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Price       DECIMAL(10,2) NOT NULL,
    DurationMinutes INT NOT NULL
);

CREATE TABLE Appointments (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    MasterId        INT NOT NULL REFERENCES Masters(Id),
    HairstyleId     INT NULL REFERENCES Hairstyles(Id),
    ClientName      NVARCHAR(100) NOT NULL,
    AppointmentDate DATE NOT NULL,
    AppointmentTime TIME NOT NULL
);

INSERT INTO Masters (FullName, Specialization) VALUES
(N'Иванова Анна', N'Стрижки и укладки'),
(N'Петров Сергей', N'Мужские стрижки'),
(N'Сидорова Мария', N'Окрашивание');

INSERT INTO Hairstyles (Name, Price, DurationMinutes) VALUES
(N'Женская стрижка', 1500.00, 60),
(N'Мужская стрижка', 800.00, 30),
(N'Укладка', 600.00, 45),
(N'Окрашивание', 3500.00, 120),
(N'Бритьё', 500.00, 20);

INSERT INTO Appointments (MasterId, HairstyleId, ClientName, AppointmentDate, AppointmentTime) VALUES
(1, 1, N'Клиент 1', CAST(GETDATE() AS DATE), '10:00'),
(2, 2, N'Клиент 2', CAST(GETDATE() AS DATE), '11:30');

GO
