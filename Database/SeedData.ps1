# Seed all databases with correct Unicode (Russian) text via .NET SqlClient.
$ErrorActionPreference = "Stop"
$server = "(LocalDB)\MSSQLLocalDB"
$master = "Data Source=$server;Initial Catalog=master;Integrated Security=True"

function Invoke-Db([string]$connStr, [string]$sql) {
    $conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
    $conn.Open()
    try {
        foreach ($batch in ($sql -split "\r?\nGO\r?\n")) {
            $t = $batch.Trim()
            if ($t) {
                $cmd = $conn.CreateCommand()
                $cmd.CommandText = $t
                $cmd.ExecuteNonQuery() | Out-Null
            }
        }
    } finally { $conn.Close() }
}

function Reset-Database([string]$name) {
    Invoke-Db $master @"
IF DB_ID(N'$name') IS NOT NULL
BEGIN
    ALTER DATABASE [$name] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [$name];
END
CREATE DATABASE [$name];
"@
}

function Get-Conn([string]$db) { "Data Source=$server;Initial Catalog=$db;Integrated Security=True" }

Write-Host "BarbershopDB..."
Reset-Database "BarbershopDB"
Invoke-Db (Get-Conn "BarbershopDB") @"
CREATE TABLE Masters (Id INT IDENTITY PRIMARY KEY, FullName NVARCHAR(100) NOT NULL, Specialization NVARCHAR(100) NOT NULL);
CREATE TABLE Hairstyles (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Price DECIMAL(10,2) NOT NULL, DurationMinutes INT NOT NULL);
CREATE TABLE Appointments (Id INT IDENTITY PRIMARY KEY, MasterId INT NOT NULL REFERENCES Masters(Id), HairstyleId INT NULL REFERENCES Hairstyles(Id), ClientName NVARCHAR(100) NOT NULL, AppointmentDate DATE NOT NULL, AppointmentTime TIME NOT NULL);
INSERT INTO Masters (FullName, Specialization) VALUES (N'Иванова Анна', N'Стрижки и укладки'), (N'Петров Сергей', N'Мужские стрижки'), (N'Сидорова Мария', N'Окрашивание');
INSERT INTO Hairstyles (Name, Price, DurationMinutes) VALUES (N'Женская стрижка', 1500, 60), (N'Мужская стрижка', 800, 30), (N'Укладка', 600, 45), (N'Окрашивание', 3500, 120), (N'Бритьё', 500, 20);
INSERT INTO Appointments (MasterId, HairstyleId, ClientName, AppointmentDate, AppointmentTime) VALUES (1, 1, N'Клиент 1', CAST(GETDATE() AS DATE), '10:00'), (2, 2, N'Клиент 2', CAST(GETDATE() AS DATE), '11:30');
"@

Write-Host "HotelsDB..."
Reset-Database "HotelsDB"
Invoke-Db (Get-Conn "HotelsDB") @"
CREATE TABLE Users (Id INT IDENTITY PRIMARY KEY, Login NVARCHAR(50) NOT NULL UNIQUE, Password NVARCHAR(100) NOT NULL, FullName NVARCHAR(100) NOT NULL, Email NVARCHAR(100) NOT NULL);
CREATE TABLE Hotels (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(150) NOT NULL, City NVARCHAR(100) NOT NULL, Address NVARCHAR(200) NOT NULL, Description NVARCHAR(500) NOT NULL);
CREATE TABLE Reviews (Id INT IDENTITY PRIMARY KEY, HotelId INT NOT NULL REFERENCES Hotels(Id), UserId INT NOT NULL REFERENCES Users(Id), CleanlinessRating INT NOT NULL, ServiceRating INT NOT NULL, ComfortRating INT NOT NULL, LocationRating INT NOT NULL, Comment NVARCHAR(1000) NULL, ReviewDate DATETIME NOT NULL DEFAULT GETDATE());
INSERT INTO Users (Login, Password, FullName, Email) VALUES (N'demo', N'1234', N'Демо Пользователь', N'demo@mail.ru');
INSERT INTO Hotels (Name, City, Address, Description) VALUES (N'Grand Plaza', N'Москва', N'ул. Тверская, 10', N'Пятизвёздочный отель в центре города'), (N'Северный бриз', N'Санкт-Петербург', N'Невский пр., 25', N'Уютный отель у канала'), (N'Горный отдых', N'Сочи', N'ул. Морская, 5', N'Отель с видом на море');
"@

Write-Host "CanteenDB..."
Reset-Database "CanteenDB"
Invoke-Db (Get-Conn "CanteenDB") @"
CREATE TABLE DishTypes (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(50) NOT NULL);
CREATE TABLE Dishes (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, TypeId INT NOT NULL REFERENCES DishTypes(Id), Price DECIMAL(10,2) NOT NULL, Description NVARCHAR(200) NULL);
CREATE TABLE Combos (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Price DECIMAL(10,2) NOT NULL, Description NVARCHAR(200) NULL);
CREATE TABLE ComboDishes (ComboId INT NOT NULL REFERENCES Combos(Id), DishId INT NOT NULL REFERENCES Dishes(Id), PRIMARY KEY (ComboId, DishId));
CREATE TABLE Seats (Id INT IDENTITY PRIMARY KEY, SeatNumber INT NOT NULL UNIQUE, IsOccupied BIT NOT NULL DEFAULT 0);
CREATE TABLE Orders (Id INT IDENTITY PRIMARY KEY, SeatId INT NOT NULL REFERENCES Seats(Id), PaymentMethod NVARCHAR(20) NOT NULL, CashGiven DECIMAL(10,2) NULL, TotalPrice DECIMAL(10,2) NOT NULL, OrderDate DATETIME NOT NULL DEFAULT GETDATE());
CREATE TABLE OrderItems (Id INT IDENTITY PRIMARY KEY, OrderId INT NOT NULL REFERENCES Orders(Id), DishId INT NULL REFERENCES Dishes(Id), ComboId INT NULL REFERENCES Combos(Id));
INSERT INTO DishTypes (Name) VALUES (N'Суп'), (N'Второе'), (N'Салат'), (N'Напиток');
INSERT INTO Dishes (Name, TypeId, Price, Description) VALUES (N'Борщ', 1, 120, N'Классический борщ'), (N'Суп-пюре', 1, 100, N'Овощной суп-пюре'), (N'Котлета с пюре', 2, 180, N'Домашняя котлета'), (N'Рыба с рисом', 2, 200, N'Запечённая рыба'), (N'Оливье', 3, 90, N'Классический салат'), (N'Цезарь', 3, 130, N'Салат Цезарь'), (N'Компот', 4, 40, N'Ягодный компот'), (N'Чай', 4, 30, N'Чёрный чай');
INSERT INTO Combos (Name, Price, Description) VALUES (N'Обед №1', 350, N'Борщ + котлета + компот'), (N'Обед №2', 380, N'Суп-пюре + рыба + чай');
INSERT INTO ComboDishes (ComboId, DishId) VALUES (1,1),(1,3),(1,7),(2,2),(2,4),(2,8);
INSERT INTO Seats (SeatNumber, IsOccupied) VALUES (1,0),(2,0),(3,1),(4,0),(5,0),(6,1);
"@

Write-Host "CarAssemblyDB..."
Reset-Database "CarAssemblyDB"
Invoke-Db (Get-Conn "CarAssemblyDB") @"
CREATE TABLE Users (Id INT IDENTITY PRIMARY KEY, Login NVARCHAR(50) NOT NULL UNIQUE, Password NVARCHAR(100) NOT NULL, FullName NVARCHAR(100) NOT NULL);
CREATE TABLE CarBodies (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, BodyType NVARCHAR(50) NOT NULL);
CREATE TABLE Engines (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Power INT NOT NULL, CarBodyId INT NOT NULL REFERENCES CarBodies(Id));
CREATE TABLE Transmissions (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Type NVARCHAR(50) NOT NULL, CarBodyId INT NOT NULL REFERENCES CarBodies(Id));
CREATE TABLE Wheels (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Size INT NOT NULL, CarBodyId INT NOT NULL REFERENCES CarBodies(Id));
CREATE TABLE Interiors (Id INT IDENTITY PRIMARY KEY, Name NVARCHAR(100) NOT NULL, Material NVARCHAR(50) NOT NULL, CarBodyId INT NOT NULL REFERENCES CarBodies(Id));
CREATE TABLE CarConfigurations (Id INT IDENTITY PRIMARY KEY, UserId INT NOT NULL REFERENCES Users(Id), BodyId INT NOT NULL REFERENCES CarBodies(Id), EngineId INT NOT NULL REFERENCES Engines(Id), TransmissionId INT NOT NULL REFERENCES Transmissions(Id), WheelId INT NOT NULL REFERENCES Wheels(Id), InteriorId INT NOT NULL REFERENCES Interiors(Id), Name NVARCHAR(100) NOT NULL, CreatedDate DATETIME NOT NULL DEFAULT GETDATE(), IsPublic BIT NOT NULL DEFAULT 1);
INSERT INTO Users (Login, Password, FullName) VALUES (N'demo', N'1234', N'Демо Пользователь');
INSERT INTO CarBodies (Name, BodyType) VALUES (N'Sedan Sport', N'Седан'), (N'Cross SUV', N'Кроссовер'), (N'Compact City', N'Хэтчбек');
INSERT INTO Engines (Name, Power, CarBodyId) VALUES (N'1.6 Turbo', 150, 1), (N'2.0 Turbo', 200, 1), (N'2.0 Diesel', 180, 2), (N'3.0 V6', 280, 2), (N'1.4 Eco', 110, 3), (N'1.8 Hybrid', 140, 3);
INSERT INTO Transmissions (Name, Type, CarBodyId) VALUES (N'6MT Sport', N'Механика', 1), (N'8AT Premium', N'Автомат', 1), (N'7DCT', N'Робот', 2), (N'8AT AWD', N'Автомат', 2), (N'5MT', N'Механика', 3), (N'CVT Eco', N'Вариатор', 3);
INSERT INTO Wheels (Name, Size, CarBodyId) VALUES (N'17\" Alloy', 17, 1), (N'18\" Sport', 18, 1), (N'19\" Offroad', 19, 2), (N'20\" Premium', 20, 2), (N'16\" Standard', 16, 3), (N'17\" City', 17, 3);
INSERT INTO Interiors (Name, Material, CarBodyId) VALUES (N'Black Leather', N'Кожа', 1), (N'Fabric Sport', N'Ткань', 1), (N'Beige Leather', N'Кожа', 2), (N'Gray Fabric', N'Ткань', 2), (N'Black Fabric', N'Ткань', 3), (N'Red Accent', N'Комбинированный', 3);
"@

Write-Host "ConferenceDB..."
Reset-Database "ConferenceDB"
Invoke-Db (Get-Conn "ConferenceDB") @"
CREATE TABLE Users (Id INT IDENTITY PRIMARY KEY, Login NVARCHAR(50) NOT NULL UNIQUE, Password NVARCHAR(100) NOT NULL, FullName NVARCHAR(100) NOT NULL, Email NVARCHAR(100) NOT NULL, Phone NVARCHAR(20) NULL, Organization NVARCHAR(150) NULL);
CREATE TABLE Conferences (Id INT IDENTITY PRIMARY KEY, Title NVARCHAR(200) NOT NULL, Description NVARCHAR(1000) NOT NULL, StartDate DATE NOT NULL, EndDate DATE NOT NULL, Location NVARCHAR(200) NOT NULL, Speaker NVARCHAR(150) NOT NULL);
CREATE TABLE Registrations (Id INT IDENTITY PRIMARY KEY, ConferenceId INT NOT NULL REFERENCES Conferences(Id), UserId INT NOT NULL REFERENCES Users(Id), RegistrationDate DATETIME NOT NULL DEFAULT GETDATE(), UNIQUE (ConferenceId, UserId));
INSERT INTO Users (Login, Password, FullName, Email, Phone, Organization) VALUES (N'demo', N'1234', N'Иванов Иван', N'ivanov@mail.ru', N'+7-900-111-22-33', N'ООО Техно'), (N'maria', N'1234', N'Петрова Мария', N'petrova@mail.ru', N'+7-900-444-55-66', N'ИТ Академия');
INSERT INTO Conferences (Title, Description, StartDate, EndDate, Location, Speaker) VALUES (N'IT Summit 2026', N'Конференция по информационным технологиям', CAST(GETDATE() AS DATE), DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), N'Москва, Экспоцентр', N'А. Смирнов'), (N'Data Science Day', N'Машинное обучение и анализ данных', DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), N'Санкт-Петербург, Лофт', N'Еслимова Е.'), (N'Web Dev Forum', N'Современная веб-разработка', DATEADD(DAY, 10, CAST(GETDATE() AS DATE)), DATEADD(DAY, 11, CAST(GETDATE() AS DATE)), N'Казань, IT Park', N'К. Волков'), (N'Cyber Security', N'Безопасность информационных систем', CAST(GETDATE() AS DATE), CAST(GETDATE() AS DATE), N'Новосибирск, Tech Hub', N'Д. Орлов');
INSERT INTO Registrations (ConferenceId, UserId) VALUES (1, 1);
"@

Write-Host "Done. All databases seeded with Unicode text."
