-- ==========================================================================================
-- FAS CRM: Aircon Service Booking System
-- Database Seeding & Verification Script: 200 Inquiries & 200 Appointments/Transactions per Tenant
-- Applied to:
--   - Cloud Databases: db80282 (TenantA), db80281 (TenantB), db80290 (TenantC)
--   - Local Databases: TenantA, TenantB, TenantC on (localdb)\MSSQLLocalDB
-- ==========================================================================================

-- Verification Queries:
-- 1. Check Table Record Counts per Tenant
SELECT 
    'CustomerInquiries' AS TableName, 
    COUNT(*) AS TotalCount,
    SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS PendingCount,
    SUM(CASE WHEN Status = 'In Progress' THEN 1 ELSE 0 END) AS InProgressCount,
    SUM(CASE WHEN Status = 'Resolved' THEN 1 ELSE 0 END) AS ResolvedCount,
    SUM(CASE WHEN Status = 'Closed' THEN 1 ELSE 0 END) AS ClosedCount
FROM CustomerInquiries;

SELECT 
    'ServiceAppointments' AS TableName, 
    COUNT(*) AS TotalCount,
    SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END) AS PendingCount,
    SUM(CASE WHEN Status = 'Confirmed' THEN 1 ELSE 0 END) AS ConfirmedCount,
    SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END) AS CompletedCount,
    SUM(CASE WHEN Status = 'Cancelled' THEN 1 ELSE 0 END) AS CancelledCount,
    SUM(CASE WHEN Status = 'LateCancelled' THEN 1 ELSE 0 END) AS LateCancelledCount
FROM ServiceAppointments;

SELECT 
    'Invoices' AS TableName, 
    COUNT(*) AS TotalCount,
    SUM(ServiceAmount) AS TotalServiceRevenue,
    SUM(Tax) AS TotalTaxWithheld,
    SUM(TotalAmount) AS TotalCollected
FROM Invoices;

-- 2. Verify Zero Double Bookings (Technician overlap < 60 mins)
SELECT COUNT(*) AS TechDoubleBookings
FROM ServiceAppointments a1
JOIN ServiceAppointments a2 
    ON a1.TechnicianId = a2.TechnicianId 
   AND a1.AppointmentId < a2.AppointmentId 
   AND a1.Status NOT IN ('Cancelled', 'LateCancelled') 
   AND a2.Status NOT IN ('Cancelled', 'LateCancelled') 
   AND ABS(DATEDIFF(minute, a1.AppointmentDate, a2.AppointmentDate)) < 60;

-- 3. Verify Zero Customer Double Bookings (Customer overlap < 60 mins)
SELECT COUNT(*) AS CustDoubleBookings
FROM ServiceAppointments a1
JOIN ServiceAppointments a2 
    ON a1.CustomerId = a2.CustomerId 
   AND a1.AppointmentId < a2.AppointmentId 
   AND a1.Status NOT IN ('Cancelled', 'LateCancelled') 
   AND a2.Status NOT IN ('Cancelled', 'LateCancelled') 
   AND ABS(DATEDIFF(minute, a1.AppointmentDate, a2.AppointmentDate)) < 60;
