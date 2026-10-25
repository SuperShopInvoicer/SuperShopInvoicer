 
-- Indy-3 Auto Shop Invoicing  -  SQL Server schema --                    

 

CREATE DATABASE Indy_3_ShopInvoicingDb;
GO
USE [Indy_3_ShopInvoicingDb];
GO

-------------------------------------------------------- Parent tables ------------------------------------------------

CREATE TABLE Roles (
    RoleID   INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE PaymentTypes (
    PaymentTypeID       INT IDENTITY(1,1) PRIMARY KEY,
    PaymentTypeName     NVARCHAR(50) NOT NULL UNIQUE,
    DefaultCardFeeRate  FLOAT NOT NULL,              -- 0.035 for Card
    RequiresFeeDecision BIT   NOT NULL DEFAULT 0     -- 1 for "Other" which will be prompted to user)
);

CREATE TABLE Distributors (
    DistributorID    INT IDENTITY(1,1) PRIMARY KEY,
    DistributorName  NVARCHAR(150) NOT NULL,
    Phone            NVARCHAR(30)  NULL,
    Email            NVARCHAR(255) NULL,
    Website          NVARCHAR(255) NULL,
    AccountNumber    NVARCHAR(100) NULL,
    DistributorNotes NVARCHAR(MAX) NULL
);

CREATE TABLE Technicians (
    TechnicianID   INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeNumber NVARCHAR(50)  NOT NULL UNIQUE,
    FirstName      NVARCHAR(100) NOT NULL,
    LastName       NVARCHAR(100) NOT NULL,
    IsActive       BIT NOT NULL DEFAULT 0
);

CREATE TABLE AppUsers (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    RoleID       INT NOT NULL,
    IsActive     BIT NOT NULL DEFAULT 0,
    CreatedAt    DATETIME2(0) NOT NULL,
    LastLoginAt  DATETIME2(0) NULL,
    CONSTRAINT FK_AppUsers_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);

CREATE TABLE Customers (
    CustomerID    INT IDENTITY(1,1) PRIMARY KEY,
    FirstName     NVARCHAR(100) NOT NULL,
    LastName      NVARCHAR(100) NOT NULL,
    Phone         NVARCHAR(30)  NULL,
    Email         NVARCHAR(255) NULL,
    AddressLine1  NVARCHAR(255) NULL,
    AddressLine2  NVARCHAR(255) NULL,
    City          NVARCHAR(100) NULL,
    [State]       NVARCHAR(50)  NULL,
    PostalCode    NVARCHAR(20)  NULL,
    CustomerNotes NVARCHAR(MAX) NULL,
    CreatedAt     DATETIME2(0) NOT NULL
);
CREATE TABLE Vehicles (
    VehicleID    INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID   INT NOT NULL,
    VIN          NVARCHAR(17) NULL UNIQUE,      
    ModelYear    INT NULL,
    Make         NVARCHAR(100) NULL,
    Model        NVARCHAR(100) NULL,
    TrimLevel    NVARCHAR(100) NULL,
    LicensePlate NVARCHAR(20)  NULL,
    LicenseState NVARCHAR(50)  NULL,
    CreatedAt    DATETIME2(0) NOT NULL,
    CONSTRAINT FK_Vehicles_Customers FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

----------------------------------------- Work orders and their child tables ---------------------------------------------

CREATE TABLE WorkOrders (
    WorkOrderID     INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID      INT NOT NULL,
    VehicleID       INT NOT NULL,
    CreatedByUserID INT NOT NULL,
    Status          NVARCHAR(20) NOT NULL,
    StatusPin       NVARCHAR(20) NULL,
    StartedAt       DATETIME2(0) NOT NULL,
    CompletedAt     DATETIME2(0) NULL,
    CustomerNotes   NVARCHAR(MAX) NULL,
    EmployeeNotes   NVARCHAR(MAX) NULL,
    Subtotal        MONEY NOT NULL,
    CardFees        MONEY NOT NULL,
    TotalDue        MONEY NOT NULL,
    CreatedAt       DATETIME2(0) NOT NULL,
    UpdatedAt       DATETIME2(0) NOT NULL,
    CONSTRAINT FK_WorkOrders_Customers FOREIGN KEY (CustomerID)      REFERENCES Customers(CustomerID),
    CONSTRAINT FK_WorkOrders_Vehicles  FOREIGN KEY (VehicleID)       REFERENCES Vehicles(VehicleID),
    CONSTRAINT FK_WorkOrders_AppUsers  FOREIGN KEY (CreatedByUserID) REFERENCES AppUsers(UserID)
);

CREATE TABLE WorkOrderTechnicians (
    WorkOrderTechnicianID INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderID  INT NOT NULL,
    TechnicianID INT NOT NULL,
    CONSTRAINT FK_WOTech_WorkOrders  FOREIGN KEY (WorkOrderID)  REFERENCES WorkOrders(WorkOrderID),
    CONSTRAINT FK_WOTech_Technicians FOREIGN KEY (TechnicianID) REFERENCES Technicians(TechnicianID)
);

CREATE TABLE WorkOrderParts (
    WorkOrderPartID INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderID     INT NOT NULL,
    DistributorID   INT NULL,
    PartName        NVARCHAR(255) NOT NULL,
    PartNumber      NVARCHAR(100) NULL,
    Quantity        FLOAT NOT NULL,
    UnitPrice       MONEY NOT NULL,
    CreatedAt       DATETIME2(0) NOT NULL,
    CONSTRAINT FK_WOParts_WorkOrders   FOREIGN KEY (WorkOrderID)   REFERENCES WorkOrders(WorkOrderID),
    CONSTRAINT FK_WOParts_Distributors FOREIGN KEY (DistributorID) REFERENCES Distributors(DistributorID)
);

CREATE TABLE WorkOrderLabor (
    LaborID      INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderID  INT NOT NULL,
    TechnicianID INT NULL,
    LaborTitle   NVARCHAR(255) NOT NULL,
    LaborHours   FLOAT NOT NULL,
    HourlyRate   MONEY NOT NULL,
    CreatedAt    DATETIME2(0) NOT NULL,
    CONSTRAINT FK_WOLabor_WorkOrders  FOREIGN KEY (WorkOrderID)  REFERENCES WorkOrders(WorkOrderID),
    CONSTRAINT FK_WOLabor_Technicians FOREIGN KEY (TechnicianID) REFERENCES Technicians(TechnicianID)
);
CREATE TABLE WorkOrderWaste (
    WasteID     INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderID INT NOT NULL,
    WasteTitle  NVARCHAR(255) NOT NULL,
    Quantity    FLOAT NOT NULL,
    UnitPrice   MONEY NOT NULL,
    CreatedAt   DATETIME2(0) NOT NULL,
    CONSTRAINT FK_WOWaste_WorkOrders FOREIGN KEY (WorkOrderID) REFERENCES WorkOrders(WorkOrderID)
);

CREATE TABLE WorkOrderNotes (
    NoteID      INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderID INT NOT NULL,
    UserID      INT NOT NULL,
    NoteType    NVARCHAR(20) NOT NULL,
    NoteText    NVARCHAR(MAX) NOT NULL,
    CreatedAt   DATETIME2(0) NOT NULL,
    UpdatedAt   DATETIME2(0) NULL,
    CONSTRAINT FK_WONotes_WorkOrders FOREIGN KEY (WorkOrderID) REFERENCES WorkOrders(WorkOrderID),
    CONSTRAINT FK_WONotes_AppUsers   FOREIGN KEY (UserID)      REFERENCES AppUsers(UserID)
);

------------------------------- Payments and invoices -----------------------------------------------------------------

CREATE TABLE Payments (
    PaymentID        INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderID      INT NOT NULL,
    PaymentTypeID    INT NOT NULL,
    RecordedByUserID INT NOT NULL,
    PaymentDate      DATETIME2(0) NOT NULL,
    PaymentAmount    MONEY NOT NULL,
    CardFeeRate      FLOAT NOT NULL,
    CardFeeAmount    MONEY NOT NULL,
    TotalCharged     MONEY NOT NULL,
    Remarks          NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Payments_WorkOrders   FOREIGN KEY (WorkOrderID)      REFERENCES WorkOrders(WorkOrderID),
    CONSTRAINT FK_Payments_PaymentTypes FOREIGN KEY (PaymentTypeID)    REFERENCES PaymentTypes(PaymentTypeID),
    CONSTRAINT FK_Payments_AppUsers     FOREIGN KEY (RecordedByUserID) REFERENCES AppUsers(UserID)
);

CREATE TABLE Invoices (
    InvoiceID                  INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNumber              NVARCHAR(50) NOT NULL UNIQUE,
    WorkOrderID                INT NOT NULL UNIQUE,     -- one invoice per work order
    CreatedByUserID            INT NOT NULL,
    InvoiceDate                DATETIME2(0) NOT NULL,
    IsFinalized                BIT NOT NULL DEFAULT 0,
    CustomerNameSnapshot       NVARCHAR(201) NULL,
    CustomerPhoneSnapshot      NVARCHAR(30)  NULL,
    VehicleDescriptionSnapshot NVARCHAR(255) NULL,
    VINSnapshot                NVARCHAR(17)  NULL,
    Subtotal                   MONEY NOT NULL,
    CardFees                   MONEY NOT NULL,
    TotalDue                   MONEY NOT NULL,
    AmountPaid                 MONEY NOT NULL,
    RemainingBalance           MONEY NOT NULL,
    InvoiceNotes               NVARCHAR(MAX) NULL,
    CONSTRAINT FK_Invoices_WorkOrders FOREIGN KEY (WorkOrderID)     REFERENCES WorkOrders(WorkOrderID),
    CONSTRAINT FK_Invoices_AppUsers   FOREIGN KEY (CreatedByUserID) REFERENCES AppUsers(UserID)
);
CREATE TABLE InvoiceLineItems (
    InvoiceLineItemID INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceID   INT NOT NULL,
    LineType    NVARCHAR(30)  NOT NULL,
    Description NVARCHAR(255) NOT NULL,
    PartNumber  NVARCHAR(100) NULL,
    Quantity    FLOAT NOT NULL,
    UnitPrice   MONEY NOT NULL,
    LineTotal   MONEY NOT NULL,
    CONSTRAINT FK_InvoiceLines_Invoices FOREIGN KEY (InvoiceID) REFERENCES Invoices(InvoiceID)
);

CREATE TABLE RegistrationAccessCodes (
    AccessCodeID    INT IDENTITY(1,1) PRIMARY KEY,
    AccessCodeHash  NVARCHAR(255) NOT NULL UNIQUE,
    IsUsed          BIT NOT NULL DEFAULT 0,
    ExpiresAt       DATETIME2(0) NULL,
    CreatedByUserID INT NULL,
    CreatedAt       DATETIME2(0) NOT NULL,
    UsedAt          DATETIME2(0) NULL,
    CONSTRAINT FK_AccessCodes_AppUsers FOREIGN KEY (CreatedByUserID) REFERENCES AppUsers(UserID)
);
GO

----------------- Performance indexes --------------------------------
CREATE INDEX IX_Customers_Name    ON Customers(LastName, FirstName);
CREATE INDEX IX_Customers_Phone   ON Customers(Phone);
CREATE INDEX IX_WorkOrders_Customer ON WorkOrders(CustomerID);
CREATE INDEX IX_WorkOrders_Vehicle  ON WorkOrders(VehicleID);
CREATE INDEX IX_WorkOrders_Status   ON WorkOrders(Status);
CREATE INDEX IX_Payments_WorkOrder  ON Payments(WorkOrderID);
CREATE INDEX IX_Notes_WorkOrder     ON WorkOrderNotes(WorkOrderID);
GO

---------------------------------- Seed lookup tables ----------------------------------------------------
SET IDENTITY_INSERT Roles ON;
INSERT INTO Roles (RoleID, RoleName) VALUES (1,'Admin'), (2,'Employee');
SET IDENTITY_INSERT Roles OFF;

SET IDENTITY_INSERT PaymentTypes ON;
INSERT INTO PaymentTypes (PaymentTypeID, PaymentTypeName, DefaultCardFeeRate, RequiresFeeDecision) VALUES
    (1,'Cash',  0.0,   0),
    (2,'Zelle', 0.0,   0),
    (3,'Card',  0.035, 0),
    (4,'Other', 0.0,   1);
SET IDENTITY_INSERT PaymentTypes OFF;
GO