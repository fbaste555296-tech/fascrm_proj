-- ==============================================================================
-- DDL Migration: Cancellation Policy & Hybrid Persistence Offline Sync
-- Applied to:
--   - Cloud MasterDB (db80283) & Local MasterCRM
--   - Cloud Tenant DBs (db80282, db80281, db80290) & Local Tenant DBs (TenantA, TenantB, TenantC)
-- ==============================================================================

-- 1. Master Database Schema Extensions (Companies table)
IF COL_LENGTH('Companies', 'CancellationCutoffHours') IS NULL
    ALTER TABLE Companies ADD CancellationCutoffHours int NOT NULL CONSTRAINT DF_Companies_CancellationCutoffHours DEFAULT 24;

IF COL_LENGTH('Companies', 'AllowLateCancellationWithOverride') IS NULL
    ALTER TABLE Companies ADD AllowLateCancellationWithOverride bit NOT NULL CONSTRAINT DF_Companies_AllowLateCancellation DEFAULT 1;

IF COL_LENGTH('Companies', 'CancellationPolicyTerms') IS NULL
    ALTER TABLE Companies ADD CancellationPolicyTerms nvarchar(1000) NULL CONSTRAINT DF_Companies_CancellationTerms DEFAULT 'Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.';
GO

-- 2. Tenant Database Schema Extensions (ServiceAppointments and Customers)
IF COL_LENGTH('ServiceAppointments', 'CancellationCutoffHours') IS NULL
    ALTER TABLE ServiceAppointments ADD CancellationCutoffHours int NOT NULL CONSTRAINT DF_ServiceAppointments_Cutoff DEFAULT 24;

IF COL_LENGTH('ServiceAppointments', 'CancellationPolicyTerms') IS NULL
    ALTER TABLE ServiceAppointments ADD CancellationPolicyTerms nvarchar(1000) NULL;

IF COL_LENGTH('ServiceAppointments', 'CancellationDeadline') IS NULL
    ALTER TABLE ServiceAppointments ADD CancellationDeadline datetime2 NULL;

IF COL_LENGTH('ServiceAppointments', 'CancelledAt') IS NULL
    ALTER TABLE ServiceAppointments ADD CancelledAt datetime2 NULL;

IF COL_LENGTH('ServiceAppointments', 'CancellationReason') IS NULL
    ALTER TABLE ServiceAppointments ADD CancellationReason nvarchar(500) NULL;

IF COL_LENGTH('ServiceAppointments', 'IsLateCancellation') IS NULL
    ALTER TABLE ServiceAppointments ADD IsLateCancellation bit NOT NULL CONSTRAINT DF_ServiceAppointments_IsLate DEFAULT 0;

IF COL_LENGTH('ServiceAppointments', 'ManagerOverrideBy') IS NULL
    ALTER TABLE ServiceAppointments ADD ManagerOverrideBy nvarchar(100) NULL;

IF COL_LENGTH('ServiceAppointments', 'SyncStatus') IS NULL
    ALTER TABLE ServiceAppointments ADD SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_ServiceAppointments_SyncStatus DEFAULT 'Synced';

IF COL_LENGTH('ServiceAppointments', 'ClientGeneratedId') IS NULL
    ALTER TABLE ServiceAppointments ADD ClientGeneratedId uniqueidentifier NULL;

IF COL_LENGTH('Customers', 'SyncStatus') IS NULL
    ALTER TABLE Customers ADD SyncStatus nvarchar(50) NOT NULL CONSTRAINT DF_Customers_SyncStatus DEFAULT 'Synced';

IF COL_LENGTH('Customers', 'ClientGeneratedId') IS NULL
    ALTER TABLE Customers ADD ClientGeneratedId uniqueidentifier NULL;
GO
