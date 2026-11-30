-- ==============================================================================
-- Setup LocalDB Databases: MasterCRM, TenantA, TenantB, TenantC
-- Supports both Cloud and Local SQL Server ((localdb)\MSSQLLocalDB)
-- ==============================================================================

USE MasterCRM;
GO

IF COL_LENGTH('Companies', 'CancellationCutoffHours') IS NULL
    ALTER TABLE Companies ADD CancellationCutoffHours int NOT NULL CONSTRAINT DF_Local_Companies_CancellationCutoffHours DEFAULT 24;
IF COL_LENGTH('Companies', 'AllowLateCancellationWithOverride') IS NULL
    ALTER TABLE Companies ADD AllowLateCancellationWithOverride bit NOT NULL CONSTRAINT DF_Local_Companies_AllowLateCancellation DEFAULT 1;
IF COL_LENGTH('Companies', 'CancellationPolicyTerms') IS NULL
    ALTER TABLE Companies ADD CancellationPolicyTerms nvarchar(1000) NULL;
GO

UPDATE Companies 
SET CancellationPolicyTerms = 'Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.' 
WHERE CancellationPolicyTerms IS NULL;
GO

IF NOT EXISTS (SELECT 1 FROM Companies WHERE CompanyCode = 'COMP001')
    INSERT INTO Companies (CompanyCode, CompanyName, IsActive, CreatedAt, CancellationCutoffHours, AllowLateCancellationWithOverride, CancellationPolicyTerms)
    VALUES ('COMP001', 'Tenant A Aircon Services', 1, GETDATE(), 24, 1, 'Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.');

IF NOT EXISTS (SELECT 1 FROM Companies WHERE CompanyCode = 'COMP002')
    INSERT INTO Companies (CompanyCode, CompanyName, IsActive, CreatedAt, CancellationCutoffHours, AllowLateCancellationWithOverride, CancellationPolicyTerms)
    VALUES ('COMP002', 'Tenant B Aircon Services', 1, GETDATE(), 24, 1, 'Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.');

IF NOT EXISTS (SELECT 1 FROM Companies WHERE CompanyCode = 'COMP003')
    INSERT INTO Companies (CompanyCode, CompanyName, IsActive, CreatedAt, CancellationCutoffHours, AllowLateCancellationWithOverride, CancellationPolicyTerms)
    VALUES ('COMP003', 'Tenant C Aircon Services', 1, GETDATE(), 24, 1, 'Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.');
GO

IF OBJECT_ID('SubscriptionPlans', 'U') IS NULL
CREATE TABLE SubscriptionPlans (
    SubscriptionPlanId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SubscriptionPlans PRIMARY KEY,
    PlanName nvarchar(50) NOT NULL,
    Description nvarchar(500) NOT NULL,
    MonthlyPrice decimal(18,2) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_SubscriptionPlans_IsActive DEFAULT 1
);
GO

IF NOT EXISTS (SELECT 1 FROM SubscriptionPlans WHERE PlanName = 'Basic')
    INSERT INTO SubscriptionPlans (PlanName, Description, MonthlyPrice, IsActive) VALUES ('Basic', 'Receptionist and Admin modules only', 0.00, 1);
IF NOT EXISTS (SELECT 1 FROM SubscriptionPlans WHERE PlanName = 'Standard')
    INSERT INTO SubscriptionPlans (PlanName, Description, MonthlyPrice, IsActive) VALUES ('Standard', 'Receptionist, Technician, and Manager modules', 0.00, 1);
IF NOT EXISTS (SELECT 1 FROM SubscriptionPlans WHERE PlanName = 'Enterprise')
    INSERT INTO SubscriptionPlans (PlanName, Description, MonthlyPrice, IsActive) VALUES ('Enterprise', 'Full enterprise access to all modules', 0.00, 1);
GO

IF OBJECT_ID('TenantSubscriptions', 'U') IS NULL
CREATE TABLE TenantSubscriptions (
    TenantSubscriptionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TenantSubscriptions PRIMARY KEY,
    TenantName nvarchar(100) NOT NULL,
    SubscriptionPlanId int NOT NULL,
    Status nvarchar(50) NOT NULL,
    AssignedAt datetime2 NOT NULL,
    ExpiresAt datetime2 NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM TenantSubscriptions WHERE TenantName = 'TenantA')
    INSERT INTO TenantSubscriptions (TenantName, SubscriptionPlanId, Status, AssignedAt) VALUES ('TenantA', 1, 'Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM TenantSubscriptions WHERE TenantName = 'TenantB')
    INSERT INTO TenantSubscriptions (TenantName, SubscriptionPlanId, Status, AssignedAt) VALUES ('TenantB', 2, 'Active', GETDATE());
IF NOT EXISTS (SELECT 1 FROM TenantSubscriptions WHERE TenantName = 'TenantC')
    INSERT INTO TenantSubscriptions (TenantName, SubscriptionPlanId, Status, AssignedAt) VALUES ('TenantC', 3, 'Active', GETDATE());
GO

IF OBJECT_ID('AdminAccounts', 'U') IS NULL
CREATE TABLE AdminAccounts (
    AdminAccountId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AdminAccounts PRIMARY KEY,
    Username nvarchar(100) NOT NULL,
    TenantName nvarchar(100) NOT NULL,
    Role nvarchar(50) NOT NULL,
    IsActive bit NOT NULL CONSTRAINT DF_AdminAccounts_IsActive DEFAULT 1,
    CreatedAt datetime2 NOT NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM AdminAccounts WHERE Username = 'adminA')
    INSERT INTO AdminAccounts (Username, TenantName, Role, IsActive, CreatedAt) VALUES ('adminA', 'TenantA', 'Admin', 1, GETDATE());
IF NOT EXISTS (SELECT 1 FROM AdminAccounts WHERE Username = 'adminB')
    INSERT INTO AdminAccounts (Username, TenantName, Role, IsActive, CreatedAt) VALUES ('adminB', 'TenantB', 'Admin', 1, GETDATE());
IF NOT EXISTS (SELECT 1 FROM AdminAccounts WHERE Username = 'adminC')
    INSERT INTO AdminAccounts (Username, TenantName, Role, IsActive, CreatedAt) VALUES ('adminC', 'TenantC', 'Admin', 1, GETDATE());
GO

IF OBJECT_ID('SystemLogs', 'U') IS NULL
CREATE TABLE SystemLogs (
    SystemLogId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SystemLogs PRIMARY KEY,
    ActorUsername nvarchar(100) NOT NULL,
    TenantName nvarchar(100) NOT NULL,
    Action nvarchar(200) NOT NULL,
    Details nvarchar(2000) NOT NULL,
    OccurredAt datetime2 NOT NULL
);
GO

IF COL_LENGTH('CompanyDatabases', 'CredentialKey') IS NULL
    ALTER TABLE CompanyDatabases ADD CredentialKey nvarchar(50) NOT NULL CONSTRAINT DF_CompanyDatabases_CredentialKey DEFAULT '';
IF COL_LENGTH('CompanyDatabases', 'SubscriptionTier') IS NULL
    ALTER TABLE CompanyDatabases ADD SubscriptionTier nvarchar(50) NOT NULL CONSTRAINT DF_CompanyDatabases_SubscriptionTier DEFAULT 'Basic';
GO

IF NOT EXISTS (SELECT 1 FROM CompanyDatabases WHERE CredentialKey = 'TenantA')
    INSERT INTO CompanyDatabases (CompanyId, ServerName, DatabaseName, IsActive, CredentialKey, SubscriptionTier)
    VALUES (1, '(localdb)\MSSQLLocalDB', 'TenantA', 1, 'TenantA', 'Basic');
IF NOT EXISTS (SELECT 1 FROM CompanyDatabases WHERE CredentialKey = 'TenantB')
    INSERT INTO CompanyDatabases (CompanyId, ServerName, DatabaseName, IsActive, CredentialKey, SubscriptionTier)
    VALUES (2, '(localdb)\MSSQLLocalDB', 'TenantB', 1, 'TenantB', 'Standard');
IF NOT EXISTS (SELECT 1 FROM CompanyDatabases WHERE CredentialKey = 'TenantC')
    INSERT INTO CompanyDatabases (CompanyId, ServerName, DatabaseName, IsActive, CredentialKey, SubscriptionTier)
    VALUES (3, '(localdb)\MSSQLLocalDB', 'TenantC', 1, 'TenantC', 'Enterprise');
GO
