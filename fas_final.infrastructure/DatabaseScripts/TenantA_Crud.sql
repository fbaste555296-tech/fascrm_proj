/* Run against db80282 after the existing TenantCrmDb migrations. */
IF COL_LENGTH('Customers', 'LoyaltyPoints') IS NULL
	ALTER TABLE Customers ADD LoyaltyPoints int NOT NULL CONSTRAINT DF_Customers_LoyaltyPoints DEFAULT 0;
IF COL_LENGTH('ServiceAppointments', 'BranchId') IS NULL
	ALTER TABLE ServiceAppointments ADD BranchId int NULL;
IF COL_LENGTH('ServiceAppointments', 'TechnicianId') IS NULL
	ALTER TABLE ServiceAppointments ADD TechnicianId int NULL;

IF OBJECT_ID('Subscriptions', 'U') IS NULL
CREATE TABLE Subscriptions (
	SubscriptionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subscriptions PRIMARY KEY,
	TenantName nvarchar(100) NOT NULL,
	Tier nvarchar(50) NOT NULL,
	Status nvarchar(50) NOT NULL,
	BillingDate datetime2 NULL,
	ExpiryDate datetime2 NULL
);
IF NOT EXISTS (SELECT 1 FROM Subscriptions)
INSERT INTO Subscriptions (TenantName, Tier, Status) VALUES ('TenantA', 'Basic', 'Active');

IF OBJECT_ID('LoyaltyRewards', 'U') IS NULL
CREATE TABLE LoyaltyRewards (
	RewardId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_LoyaltyRewards PRIMARY KEY,
	RewardName nvarchar(200) NOT NULL,
	PointsRequired int NOT NULL,
	DiscountDescription nvarchar(500) NOT NULL,
	IsActive bit NOT NULL CONSTRAINT DF_LoyaltyRewards_IsActive DEFAULT 1
);
IF OBJECT_ID('Technicians', 'U') IS NULL
CREATE TABLE Technicians (
	TechnicianId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Technicians PRIMARY KEY,
	FullName nvarchar(200) NOT NULL,
	Specialization nvarchar(200) NOT NULL,
	ContactNumber nvarchar(50) NOT NULL,
	Email nvarchar(200) NOT NULL,
	Status nvarchar(50) NOT NULL
);
IF OBJECT_ID('Branches', 'U') IS NULL
CREATE TABLE Branches (
	BranchId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Branches PRIMARY KEY,
	BranchName nvarchar(200) NOT NULL,
	Address nvarchar(500) NOT NULL,
	ContactNumber nvarchar(50) NOT NULL,
	IsActive bit NOT NULL CONSTRAINT DF_Branches_IsActive DEFAULT 1
);
IF OBJECT_ID('ManagerPermissions', 'U') IS NULL
CREATE TABLE ManagerPermissions (
	PermissionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ManagerPermissions PRIMARY KEY,
	ModuleName nvarchar(100) NOT NULL CONSTRAINT UQ_ManagerPermissions_ModuleName UNIQUE,
	CanView bit NOT NULL, CanCreate bit NOT NULL, CanEdit bit NOT NULL, CanDelete bit NOT NULL
);
IF OBJECT_ID('CustomerInquiries', 'U') IS NULL
CREATE TABLE CustomerInquiries (
	InquiryId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CustomerInquiries PRIMARY KEY,
	CustomerName nvarchar(200) NOT NULL, ContactInfo nvarchar(200) NOT NULL,
	ServiceConcern nvarchar(1000) NOT NULL, InquiryDate datetime2 NOT NULL, Status nvarchar(50) NOT NULL
);
IF OBJECT_ID('Invoices', 'U') IS NULL
CREATE TABLE Invoices (
	InvoiceId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Invoices PRIMARY KEY,
	AppointmentId int NOT NULL, CustomerId int NOT NULL, ServiceAmount decimal(18,2) NOT NULL,
	Tax decimal(18,2) NOT NULL, TotalAmount decimal(18,2) NOT NULL, PaymentMethod nvarchar(50) NOT NULL,
	PaymentStatus nvarchar(50) NOT NULL, IssuedDate datetime2 NOT NULL
);
IF OBJECT_ID('CustomerNotifications', 'U') IS NULL
CREATE TABLE CustomerNotifications (
	NotificationId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CustomerNotifications PRIMARY KEY,
	AppointmentId int NOT NULL, CustomerId int NOT NULL, Channel nvarchar(20) NOT NULL,
	Message nvarchar(2000) NOT NULL, SentAt datetime2 NOT NULL, Status nvarchar(50) NOT NULL
);
IF OBJECT_ID('CustomerFeedback', 'U') IS NULL
CREATE TABLE CustomerFeedback (
	FeedbackId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_CustomerFeedback PRIMARY KEY,
	CustomerId int NOT NULL, AppointmentId int NOT NULL, Rating int NOT NULL,
	Comments nvarchar(2000) NOT NULL, RecordedDate datetime2 NOT NULL,
	CONSTRAINT CK_CustomerFeedback_Rating CHECK (Rating >= 1 AND Rating <= 5)
);
