CREATE DATABASE RepairShopDB;
GO
USE RepairShopDB;
GO

CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Address NVARCHAR(200) NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE Devices (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    DeviceName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NULL,
    Brand NVARCHAR(50) NULL,
    Model NVARCHAR(50) NULL,
    SerialNumber NVARCHAR(100) NULL,
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

CREATE TABLE Intakes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    DeviceId INT NOT NULL,
    ReceivedDate DATE NOT NULL,
    InitialCondition NVARCHAR(500) NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT N'Mới tiếp nhận',
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    FOREIGN KEY (DeviceId) REFERENCES Devices(Id)
);

INSERT INTO Customers (FullName, Phone, Address, Email)
VALUES (N'Nguyễn Văn An', '0900000001', N'Hà Nội', 'an@example.com');

INSERT INTO Devices (CustomerId, DeviceName, Category, Brand, Model, SerialNumber)
VALUES (1, N'Laptop', N'Máy tính', N'ASUS', N'TUF Gaming', 'ASUS-001');

INSERT INTO Intakes (CustomerId, DeviceId, ReceivedDate, InitialCondition, Status)
VALUES (1, 1, CAST(GETDATE() AS DATE), N'Máy không lên nguồn', N'Mới tiếp nhận');
