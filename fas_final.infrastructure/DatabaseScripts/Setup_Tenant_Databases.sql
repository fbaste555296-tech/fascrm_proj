-- ==============================================================================
-- Setup Tenant Databases on LocalDB: TenantA, TenantB, TenantC
-- Creates Customers, Technicians, Branches, ServiceAppointments, Invoices,
-- LoyaltyRewards, ManagerPermissions, CustomerInquiries, CustomerNotifications,
-- CustomerFeedback, Subscriptions, and sample seed data.
-- ==============================================================================

-- ------------------------------------------------------------------------------
-- 1. TenantA (Basic Tier)
-- ------------------------------------------------------------------------------
USE TenantA;
GO

IF OBJECT_ID('Customers', 'U') IS NULL
CREATE TABLE Customers (
    CustomerId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_Customers PRIMARY KEY,
    CustomerCode nvarchar(50) NOT NULL,
    CustomerName nvarchar(200) NOT NULL,
    ContactNumber nvarchar(50) NULL,
    EmailAddress nvarchar(200) NULL,
    Address nvarchar(500) NULL,
    LoyaltyPoints int NOT NULL CONSTRAINT DF_TenantA_Cust_Points DEFAULT 0,
    IsActive bit NOT NULL CONSTRAINT DF_TenantA_Cust_Active DEFAULT 1,
    CreatedAt datetime2 NOT NULL CONSTRAINT DF_TenantA_Cust_CreatedAt DEFAULT GETDATE(),
    SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Cust_SyncStatus DEFAULT 'Synced',
    ClientGeneratedId uniqueidentifier NULL
);

IF OBJECT_ID('Technicians', 'U') IS NULL
CREATE TABLE Technicians (
    TechnicianId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_Technicians PRIMARY KEY,
    FullName nvarchar(200) NOT NULL,
    Specialization nvarchar(200) NOT NULL,
    ContactNumber nvarchar(50) NOT NULL,
    Email nvarchar(200) NOT NULL,
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Tech_Status DEFAULT 'Active'
);

IF OBJECT_ID('Branches', 'U') IS NULL
CREATE TABLE Branches (
    BranchId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_Branches PRIMARY KEY,
    BranchName nvarchar(200) NOT NULL,
    Address nvarchar(500) NOT NULL,
    ContactNumber nvarchar(50) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantA_Branch_Active DEFAULT 1
);

IF OBJECT_ID('ServiceAppointments', 'U') IS NULL
CREATE TABLE ServiceAppointments (
    AppointmentId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_ServiceAppointments PRIMARY KEY,
    AppointmentCode nvarchar(50) NOT NULL,
    CustomerId int NOT NULL,
    BranchId int NULL,
    TechnicianId int NULL,
    AppointmentDate datetime2 NOT NULL,
    ServiceType nvarchar(100) NOT NULL,
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Appt_Status DEFAULT 'Pending',
    AirconBrand nvarchar(100) NOT NULL CONSTRAINT DF_TenantA_Appt_Brand DEFAULT 'Carrier',
    AirconModel nvarchar(100) NOT NULL CONSTRAINT DF_TenantA_Appt_Model DEFAULT 'Inverter Split',
    AirconHorsePower nvarchar(20) NOT NULL CONSTRAINT DF_TenantA_Appt_HP DEFAULT '1.5 HP',
    AirconType nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Appt_Type DEFAULT 'Split',
    ServiceAddress nvarchar(500) NULL,
    Notes nvarchar(500) NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantA_Appt_Active DEFAULT 1,
    CreatedAt datetime2 NOT NULL CONSTRAINT DF_TenantA_Appt_CreatedAt DEFAULT GETDATE(),
    CancellationCutoffHours int NOT NULL CONSTRAINT DF_TenantA_Appt_Cutoff DEFAULT 24,
    CancellationPolicyTerms nvarchar(1000) NULL,
    CancellationDeadline datetime2 NULL,
    CancelledAt datetime2 NULL,
    CancellationReason nvarchar(500) NULL,
    IsLateCancellation bit NOT NULL CONSTRAINT DF_TenantA_Appt_IsLate DEFAULT 0,
    ManagerOverrideBy nvarchar(100) NULL,
    SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Appt_SyncStatus DEFAULT 'Synced',
    ClientGeneratedId uniqueidentifier NULL
);

IF OBJECT_ID('Invoices', 'U') IS NULL
CREATE TABLE Invoices (
    InvoiceId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_Invoices PRIMARY KEY,
    AppointmentId int NOT NULL,
    CustomerId int NOT NULL,
    ServiceAmount decimal(18,2) NOT NULL,
    Tax decimal(18,2) NOT NULL CONSTRAINT DF_TenantA_Inv_Tax DEFAULT 0,
    TotalAmount decimal(18,2) NOT NULL,
    PaymentMethod nvarchar(50) NOT NULL,
    PaymentStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Inv_Status DEFAULT 'Pending',
    IssuedDate datetime2 NOT NULL CONSTRAINT DF_TenantA_Inv_Date DEFAULT GETDATE()
);

IF OBJECT_ID('LoyaltyRewards', 'U') IS NULL
CREATE TABLE LoyaltyRewards (
    RewardId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_LoyaltyRewards PRIMARY KEY,
    RewardName nvarchar(200) NOT NULL,
    PointsRequired int NOT NULL,
    DiscountDescription nvarchar(500) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantA_Rew_Active DEFAULT 1
);

IF OBJECT_ID('ManagerPermissions', 'U') IS NULL
CREATE TABLE ManagerPermissions (
    PermissionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_ManagerPermissions PRIMARY KEY,
    ModuleName nvarchar(100) NOT NULL CONSTRAINT UQ_TenantA_Perm_Module UNIQUE,
    CanView bit NOT NULL,
    CanCreate bit NOT NULL,
    CanEdit bit NOT NULL,
    CanDelete bit NOT NULL
);

IF OBJECT_ID('CustomerInquiries', 'U') IS NULL
CREATE TABLE CustomerInquiries (
    InquiryId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_CustomerInquiries PRIMARY KEY,
    CustomerName nvarchar(200) NOT NULL,
    ContactInfo nvarchar(200) NOT NULL,
    ServiceConcern nvarchar(1000) NOT NULL,
    InquiryDate datetime2 NOT NULL CONSTRAINT DF_TenantA_Inq_Date DEFAULT GETDATE(),
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Inq_Status DEFAULT 'New'
);

IF OBJECT_ID('CustomerNotifications', 'U') IS NULL
CREATE TABLE CustomerNotifications (
    NotificationId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_CustomerNotifications PRIMARY KEY,
    AppointmentId int NOT NULL,
    CustomerId int NOT NULL,
    Channel nvarchar(20) NOT NULL CONSTRAINT DF_TenantA_Notif_Channel DEFAULT 'Email',
    Message nvarchar(2000) NOT NULL,
    SentAt datetime2 NOT NULL CONSTRAINT DF_TenantA_Notif_Date DEFAULT GETDATE(),
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantA_Notif_Status DEFAULT 'Queued'
);

IF OBJECT_ID('CustomerFeedback', 'U') IS NULL
CREATE TABLE CustomerFeedback (
    FeedbackId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_CustomerFeedback PRIMARY KEY,
    CustomerId int NOT NULL,
    AppointmentId int NOT NULL,
    Rating int NOT NULL,
    Comments nvarchar(2000) NOT NULL,
    RecordedDate datetime2 NOT NULL CONSTRAINT DF_TenantA_Feed_Date DEFAULT GETDATE()
);

IF OBJECT_ID('Subscriptions', 'U') IS NULL
CREATE TABLE Subscriptions (
    SubscriptionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantA_Subscriptions PRIMARY KEY,
    TenantName nvarchar(100) NOT NULL,
    Tier nvarchar(50) NOT NULL,
    Status nvarchar(50) NOT NULL,
    BillingDate datetime2 NULL,
    ExpiryDate datetime2 NULL
);

IF NOT EXISTS (SELECT 1 FROM Subscriptions)
    INSERT INTO Subscriptions (TenantName, Tier, Status, BillingDate) VALUES ('TenantA', 'Basic', 'Active', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Customers)
BEGIN
    INSERT INTO Customers (CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive)
    VALUES 
    ('C-001', 'Juan Dela Cruz', '09171234567', 'juan@example.com', '123 Main St, Manila', 100, 1),
    ('C-002', 'Maria Santos', '09187654321', 'maria@example.com', '456 Rizal Ave, Quezon City', 50, 1),
    ('C-003', 'Pedro Penduko', '09201122334', 'pedro@example.com', '789 Bonifacio Rd, Makati', 20, 1);
END;

IF NOT EXISTS (SELECT 1 FROM Technicians)
BEGIN
    INSERT INTO Technicians (FullName, Specialization, ContactNumber, Email, Status)
    VALUES
    ('Mario Bros', 'Installation', '09170001111', 'mario@fas.local', 'Active'),
    ('Luigi Bros', 'Maintenance', '09170002222', 'luigi@fas.local', 'Active'),
    ('Sonic Fox', 'Repair', '09170003333', 'sonic@fas.local', 'Active');
END;
GO

-- ------------------------------------------------------------------------------
-- 2. TenantB (Standard Tier)
-- ------------------------------------------------------------------------------
USE TenantB;
GO

IF OBJECT_ID('Customers', 'U') IS NULL
CREATE TABLE Customers (
    CustomerId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_Customers PRIMARY KEY,
    CustomerCode nvarchar(50) NOT NULL,
    CustomerName nvarchar(200) NOT NULL,
    ContactNumber nvarchar(50) NULL,
    EmailAddress nvarchar(200) NULL,
    Address nvarchar(500) NULL,
    LoyaltyPoints int NOT NULL CONSTRAINT DF_TenantB_Cust_Points DEFAULT 0,
    IsActive bit NOT NULL CONSTRAINT DF_TenantB_Cust_Active DEFAULT 1,
    CreatedAt datetime2 NOT NULL CONSTRAINT DF_TenantB_Cust_CreatedAt DEFAULT GETDATE(),
    SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Cust_SyncStatus DEFAULT 'Synced',
    ClientGeneratedId uniqueidentifier NULL
);

IF OBJECT_ID('Technicians', 'U') IS NULL
CREATE TABLE Technicians (
    TechnicianId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_Technicians PRIMARY KEY,
    FullName nvarchar(200) NOT NULL,
    Specialization nvarchar(200) NOT NULL,
    ContactNumber nvarchar(50) NOT NULL,
    Email nvarchar(200) NOT NULL,
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Tech_Status DEFAULT 'Active'
);

IF OBJECT_ID('Branches', 'U') IS NULL
CREATE TABLE Branches (
    BranchId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_Branches PRIMARY KEY,
    BranchName nvarchar(200) NOT NULL,
    Address nvarchar(500) NOT NULL,
    ContactNumber nvarchar(50) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantB_Branch_Active DEFAULT 1
);

IF OBJECT_ID('ServiceAppointments', 'U') IS NULL
CREATE TABLE ServiceAppointments (
    AppointmentId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_ServiceAppointments PRIMARY KEY,
    AppointmentCode nvarchar(50) NOT NULL,
    CustomerId int NOT NULL,
    BranchId int NULL,
    TechnicianId int NULL,
    AppointmentDate datetime2 NOT NULL,
    ServiceType nvarchar(100) NOT NULL,
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Appt_Status DEFAULT 'Pending',
    AirconBrand nvarchar(100) NOT NULL CONSTRAINT DF_TenantB_Appt_Brand DEFAULT 'Carrier',
    AirconModel nvarchar(100) NOT NULL CONSTRAINT DF_TenantB_Appt_Model DEFAULT 'Inverter Split',
    AirconHorsePower nvarchar(20) NOT NULL CONSTRAINT DF_TenantB_Appt_HP DEFAULT '1.5 HP',
    AirconType nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Appt_Type DEFAULT 'Split',
    ServiceAddress nvarchar(500) NULL,
    Notes nvarchar(500) NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantB_Appt_Active DEFAULT 1,
    CreatedAt datetime2 NOT NULL CONSTRAINT DF_TenantB_Appt_CreatedAt DEFAULT GETDATE(),
    CancellationCutoffHours int NOT NULL CONSTRAINT DF_TenantB_Appt_Cutoff DEFAULT 24,
    CancellationPolicyTerms nvarchar(1000) NULL,
    CancellationDeadline datetime2 NULL,
    CancelledAt datetime2 NULL,
    CancellationReason nvarchar(500) NULL,
    IsLateCancellation bit NOT NULL CONSTRAINT DF_TenantB_Appt_IsLate DEFAULT 0,
    ManagerOverrideBy nvarchar(100) NULL,
    SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Appt_SyncStatus DEFAULT 'Synced',
    ClientGeneratedId uniqueidentifier NULL
);

IF OBJECT_ID('Invoices', 'U') IS NULL
CREATE TABLE Invoices (
    InvoiceId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_Invoices PRIMARY KEY,
    AppointmentId int NOT NULL,
    CustomerId int NOT NULL,
    ServiceAmount decimal(18,2) NOT NULL,
    Tax decimal(18,2) NOT NULL CONSTRAINT DF_TenantB_Inv_Tax DEFAULT 0,
    TotalAmount decimal(18,2) NOT NULL,
    PaymentMethod nvarchar(50) NOT NULL,
    PaymentStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Inv_Status DEFAULT 'Pending',
    IssuedDate datetime2 NOT NULL CONSTRAINT DF_TenantB_Inv_Date DEFAULT GETDATE()
);

IF OBJECT_ID('LoyaltyRewards', 'U') IS NULL
CREATE TABLE LoyaltyRewards (
    RewardId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_LoyaltyRewards PRIMARY KEY,
    RewardName nvarchar(200) NOT NULL,
    PointsRequired int NOT NULL,
    DiscountDescription nvarchar(500) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantB_Rew_Active DEFAULT 1
);

IF OBJECT_ID('ManagerPermissions', 'U') IS NULL
CREATE TABLE ManagerPermissions (
    PermissionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_ManagerPermissions PRIMARY KEY,
    ModuleName nvarchar(100) NOT NULL CONSTRAINT UQ_TenantB_Perm_Module UNIQUE,
    CanView bit NOT NULL,
    CanCreate bit NOT NULL,
    CanEdit bit NOT NULL,
    CanDelete bit NOT NULL
);

IF OBJECT_ID('CustomerInquiries', 'U') IS NULL
CREATE TABLE CustomerInquiries (
    InquiryId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_CustomerInquiries PRIMARY KEY,
    CustomerName nvarchar(200) NOT NULL,
    ContactInfo nvarchar(200) NOT NULL,
    ServiceConcern nvarchar(1000) NOT NULL,
    InquiryDate datetime2 NOT NULL CONSTRAINT DF_TenantB_Inq_Date DEFAULT GETDATE(),
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Inq_Status DEFAULT 'New'
);

IF OBJECT_ID('CustomerNotifications', 'U') IS NULL
CREATE TABLE CustomerNotifications (
    NotificationId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_CustomerNotifications PRIMARY KEY,
    AppointmentId int NOT NULL,
    CustomerId int NOT NULL,
    Channel nvarchar(20) NOT NULL CONSTRAINT DF_TenantB_Notif_Channel DEFAULT 'Email',
    Message nvarchar(2000) NOT NULL,
    SentAt datetime2 NOT NULL CONSTRAINT DF_TenantB_Notif_Date DEFAULT GETDATE(),
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantB_Notif_Status DEFAULT 'Queued'
);

IF OBJECT_ID('CustomerFeedback', 'U') IS NULL
CREATE TABLE CustomerFeedback (
    FeedbackId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_CustomerFeedback PRIMARY KEY,
    CustomerId int NOT NULL,
    AppointmentId int NOT NULL,
    Rating int NOT NULL,
    Comments nvarchar(2000) NOT NULL,
    RecordedDate datetime2 NOT NULL CONSTRAINT DF_TenantB_Feed_Date DEFAULT GETDATE()
);

IF OBJECT_ID('Subscriptions', 'U') IS NULL
CREATE TABLE Subscriptions (
    SubscriptionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantB_Subscriptions PRIMARY KEY,
    TenantName nvarchar(100) NOT NULL,
    Tier nvarchar(50) NOT NULL,
    Status nvarchar(50) NOT NULL,
    BillingDate datetime2 NULL,
    ExpiryDate datetime2 NULL
);

IF NOT EXISTS (SELECT 1 FROM Subscriptions)
    INSERT INTO Subscriptions (TenantName, Tier, Status, BillingDate) VALUES ('TenantB', 'Standard', 'Active', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Customers)
BEGIN
    INSERT INTO Customers (CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive)
    VALUES 
    ('C-B01', 'Alice Guo', '09172223344', 'alice@example.com', 'Valenzuela City', 150, 1),
    ('C-B02', 'Bob Ong', '09183334455', 'bob@example.com', 'Pasig City', 80, 1);
END;

IF NOT EXISTS (SELECT 1 FROM Technicians)
BEGIN
    INSERT INTO Technicians (FullName, Specialization, ContactNumber, Email, Status)
    VALUES
    ('Dexter Morgan', 'Installation', '09171112233', 'dexter@fas.local', 'Active'),
    ('Debra Morgan', 'Maintenance', '09173334455', 'debra@fas.local', 'Active'),
    ('Arthur Mitchell', 'Repair', '09172223344', 'arthur@fas.local', 'Active');
END;
GO

-- ------------------------------------------------------------------------------
-- 3. TenantC (Enterprise Tier)
-- ------------------------------------------------------------------------------
USE TenantC;
GO

IF OBJECT_ID('Customers', 'U') IS NULL
CREATE TABLE Customers (
    CustomerId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_Customers PRIMARY KEY,
    CustomerCode nvarchar(50) NOT NULL,
    CustomerName nvarchar(200) NOT NULL,
    ContactNumber nvarchar(50) NULL,
    EmailAddress nvarchar(200) NULL,
    Address nvarchar(500) NULL,
    LoyaltyPoints int NOT NULL CONSTRAINT DF_TenantC_Cust_Points DEFAULT 0,
    IsActive bit NOT NULL CONSTRAINT DF_TenantC_Cust_Active DEFAULT 1,
    CreatedAt datetime2 NOT NULL CONSTRAINT DF_TenantC_Cust_CreatedAt DEFAULT GETDATE(),
    SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Cust_SyncStatus DEFAULT 'Synced',
    ClientGeneratedId uniqueidentifier NULL
);

IF OBJECT_ID('Technicians', 'U') IS NULL
CREATE TABLE Technicians (
    TechnicianId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_Technicians PRIMARY KEY,
    FullName nvarchar(200) NOT NULL,
    Specialization nvarchar(200) NOT NULL,
    ContactNumber nvarchar(50) NOT NULL,
    Email nvarchar(200) NOT NULL,
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Tech_Status DEFAULT 'Active'
);

IF OBJECT_ID('Branches', 'U') IS NULL
CREATE TABLE Branches (
    BranchId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_Branches PRIMARY KEY,
    BranchName nvarchar(200) NOT NULL,
    Address nvarchar(500) NOT NULL,
    ContactNumber nvarchar(50) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantC_Branch_Active DEFAULT 1
);

IF OBJECT_ID('ServiceAppointments', 'U') IS NULL
CREATE TABLE ServiceAppointments (
    AppointmentId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_ServiceAppointments PRIMARY KEY,
    AppointmentCode nvarchar(50) NOT NULL,
    CustomerId int NOT NULL,
    BranchId int NULL,
    TechnicianId int NULL,
    AppointmentDate datetime2 NOT NULL,
    ServiceType nvarchar(100) NOT NULL,
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Appt_Status DEFAULT 'Pending',
    AirconBrand nvarchar(100) NOT NULL CONSTRAINT DF_TenantC_Appt_Brand DEFAULT 'Carrier',
    AirconModel nvarchar(100) NOT NULL CONSTRAINT DF_TenantC_Appt_Model DEFAULT 'VRF System',
    AirconHorsePower nvarchar(20) NOT NULL CONSTRAINT DF_TenantC_Appt_HP DEFAULT '3.0 HP',
    AirconType nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Appt_Type DEFAULT 'Cassette',
    ServiceAddress nvarchar(500) NULL,
    Notes nvarchar(500) NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantC_Appt_Active DEFAULT 1,
    CreatedAt datetime2 NOT NULL CONSTRAINT DF_TenantC_Appt_CreatedAt DEFAULT GETDATE(),
    CancellationCutoffHours int NOT NULL CONSTRAINT DF_TenantC_Appt_Cutoff DEFAULT 24,
    CancellationPolicyTerms nvarchar(1000) NULL,
    CancellationDeadline datetime2 NULL,
    CancelledAt datetime2 NULL,
    CancellationReason nvarchar(500) NULL,
    IsLateCancellation bit NOT NULL CONSTRAINT DF_TenantC_Appt_IsLate DEFAULT 0,
    ManagerOverrideBy nvarchar(100) NULL,
    SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Appt_SyncStatus DEFAULT 'Synced',
    ClientGeneratedId uniqueidentifier NULL
);

IF OBJECT_ID('Invoices', 'U') IS NULL
CREATE TABLE Invoices (
    InvoiceId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_Invoices PRIMARY KEY,
    AppointmentId int NOT NULL,
    CustomerId int NOT NULL,
    ServiceAmount decimal(18,2) NOT NULL,
    Tax decimal(18,2) NOT NULL CONSTRAINT DF_TenantC_Inv_Tax DEFAULT 0,
    TotalAmount decimal(18,2) NOT NULL,
    PaymentMethod nvarchar(50) NOT NULL,
    PaymentStatus nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Inv_Status DEFAULT 'Pending',
    IssuedDate datetime2 NOT NULL CONSTRAINT DF_TenantC_Inv_Date DEFAULT GETDATE()
);

IF OBJECT_ID('LoyaltyRewards', 'U') IS NULL
CREATE TABLE LoyaltyRewards (
    RewardId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_LoyaltyRewards PRIMARY KEY,
    RewardName nvarchar(200) NOT NULL,
    PointsRequired int NOT NULL,
    DiscountDescription nvarchar(500) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_TenantC_Rew_Active DEFAULT 1
);

IF OBJECT_ID('ManagerPermissions', 'U') IS NULL
CREATE TABLE ManagerPermissions (
    PermissionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_ManagerPermissions PRIMARY KEY,
    ModuleName nvarchar(100) NOT NULL CONSTRAINT UQ_TenantC_Perm_Module UNIQUE,
    CanView bit NOT NULL,
    CanCreate bit NOT NULL,
    CanEdit bit NOT NULL,
    CanDelete bit NOT NULL
);

IF OBJECT_ID('CustomerInquiries', 'U') IS NULL
CREATE TABLE CustomerInquiries (
    InquiryId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_CustomerInquiries PRIMARY KEY,
    CustomerName nvarchar(200) NOT NULL,
    ContactInfo nvarchar(200) NOT NULL,
    ServiceConcern nvarchar(1000) NOT NULL,
    InquiryDate datetime2 NOT NULL CONSTRAINT DF_TenantC_Inq_Date DEFAULT GETDATE(),
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Inq_Status DEFAULT 'New'
);

IF OBJECT_ID('CustomerNotifications', 'U') IS NULL
CREATE TABLE CustomerNotifications (
    NotificationId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_CustomerNotifications PRIMARY KEY,
    AppointmentId int NOT NULL,
    CustomerId int NOT NULL,
    Channel nvarchar(20) NOT NULL CONSTRAINT DF_TenantC_Notif_Channel DEFAULT 'Email',
    Message nvarchar(2000) NOT NULL,
    SentAt datetime2 NOT NULL CONSTRAINT DF_TenantC_Notif_Date DEFAULT GETDATE(),
    Status nvarchar(50) NOT NULL CONSTRAINT DF_TenantC_Notif_Status DEFAULT 'Queued'
);

IF OBJECT_ID('CustomerFeedback', 'U') IS NULL
CREATE TABLE CustomerFeedback (
    FeedbackId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_CustomerFeedback PRIMARY KEY,
    CustomerId int NOT NULL,
    AppointmentId int NOT NULL,
    Rating int NOT NULL,
    Comments nvarchar(2000) NOT NULL,
    RecordedDate datetime2 NOT NULL CONSTRAINT DF_TenantC_Feed_Date DEFAULT GETDATE()
);

IF OBJECT_ID('Subscriptions', 'U') IS NULL
CREATE TABLE Subscriptions (
    SubscriptionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantC_Subscriptions PRIMARY KEY,
    TenantName nvarchar(100) NOT NULL,
    Tier nvarchar(50) NOT NULL,
    Status nvarchar(50) NOT NULL,
    BillingDate datetime2 NULL,
    ExpiryDate datetime2 NULL
);

IF NOT EXISTS (SELECT 1 FROM Subscriptions)
    INSERT INTO Subscriptions (TenantName, Tier, Status, BillingDate) VALUES ('TenantC', 'Enterprise', 'Active', GETDATE());

IF NOT EXISTS (SELECT 1 FROM Customers)
BEGIN
    INSERT INTO Customers (CustomerCode, CustomerName, ContactNumber, EmailAddress, Address, LoyaltyPoints, IsActive)
    VALUES 
    ('C-C01', 'Megaworld Corp', '09178889900', 'facilities@megaworld.com', 'BGC Taguig', 500, 1),
    ('C-C02', 'Ayala Land Inc', '09179990011', 'maintenance@ayala.com', 'Makati Ave, Makati', 800, 1);
END;

IF NOT EXISTS (SELECT 1 FROM Technicians)
BEGIN
    INSERT INTO Technicians (FullName, Specialization, ContactNumber, Email, Status)
    VALUES
    ('Bruce Wayne', 'Installation', '09170009999', 'bruce@fas.local', 'Active'),
    ('Clark Kent', 'Maintenance', '09170008888', 'clark@fas.local', 'Active'),
    ('Barry Allen', 'Repair', '09170007777', 'barry@fas.local', 'Active');
END;
GO
