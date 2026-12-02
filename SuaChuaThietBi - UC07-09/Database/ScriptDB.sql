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


CREATE TABLE Diagnostics (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IntakeId INT NOT NULL,
    TechnicianId INT NULL,
    FaultDescription NVARCHAR(500) NOT NULL,
    Cause NVARCHAR(500) NULL,
    ProposedSolution NVARCHAR(500) NULL,
    DiagnosticDate DATE NOT NULL,
    FOREIGN KEY (IntakeId) REFERENCES Intakes(Id)
);

CREATE TABLE Repairs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IntakeId INT NOT NULL,
    TechnicianId INT NULL,
    RepairDescription NVARCHAR(500) NOT NULL,
    LaborCost DECIMAL(18,2) NOT NULL DEFAULT 0,
    PartCost DECIMAL(18,2) NOT NULL DEFAULT 0,
    Status NVARCHAR(50) NOT NULL DEFAULT N'Đang sửa',
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    FOREIGN KEY (IntakeId) REFERENCES Intakes(Id)
);

CREATE TABLE Parts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PartName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NULL,
    Quantity INT NOT NULL DEFAULT 0,
    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0
);


CREATE TABLE Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(200) NULL,
    Position NVARCHAR(50) NOT NULL,
    Username NVARCHAR(50) NULL
);

CREATE TABLE Payments (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RepairId INT NOT NULL,
    LaborCost DECIMAL(18,2) NOT NULL DEFAULT 0,
    PartCost DECIMAL(18,2) NOT NULL DEFAULT 0,
    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaidAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaymentDate DATE NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    FOREIGN KEY (RepairId) REFERENCES Repairs(Id)
);

INSERT INTO Customers (FullName, Phone, Address, Email)
VALUES (N'Nguyễn Văn An', '0900000001', N'Hà Nội', 'an@example.com');

INSERT INTO Devices (CustomerId, DeviceName, Category, Brand, Model, SerialNumber)
VALUES (1, N'Laptop', N'Máy tính', N'ASUS', N'TUF Gaming', 'ASUS-001');

INSERT INTO Intakes (CustomerId, DeviceId, ReceivedDate, InitialCondition, Status)
VALUES (1, 1, CAST(GETDATE() AS DATE), N'Máy không lên nguồn', N'Mới tiếp nhận');

INSERT INTO Employees (FullName, Phone, Address, Position, Username)
VALUES (N'Trần Minh Kỹ', '0900000002', N'Hà Nội', N'Kỹ thuật viên', 'kythuat');

