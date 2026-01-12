-- Manual Database Setup Script
-- Use this if you need to create the database manually
-- The application will create the database automatically using Entity Framework
-- This script is provided as reference or for manual setup scenarios

-- Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ComplaintManagementDB')
BEGIN
    CREATE DATABASE ComplaintManagementDB;
END
GO

USE ComplaintManagementDB;
GO

-- Note: Entity Framework will create all tables automatically
-- This script is just for reference of the expected schema

/*
Expected Tables (created automatically by EF):

1. Teams
   - TeamId (int, PK, Identity)
   - TeamName (nvarchar(100))
   - TeamType (int) -- 1=Validation, 2=Legal, 3=Administrative
   - Description (nvarchar(500))
   - IsActive (bit)

2. Users
   - UserId (int, PK, Identity)
   - Username (nvarchar(100))
   - FullName (nvarchar(100))
   - Email (nvarchar(200))
   - PasswordHash (nvarchar(256))
   - Role (int) -- 1=Admin, 2=ValidationTeamMember, 3=LegalTeamMember, 4=LegalManager, 5=AdministrativeTeamMember
   - TeamId (int, FK to Teams, nullable)
   - IsActive (bit)
   - CreatedDate (datetime)

3. SupervisedEntities
   - SupervisedEntityId (int, PK, Identity)
   - EntityName (nvarchar(200))
   - EntityCode (nvarchar(50))
   - EntityType (nvarchar(20))
   - IsActive (bit)

4. Complaints
   - ComplaintId (int, PK, Identity)
   - ComplaintNumber (nvarchar(50), unique)
   - CustomerName (nvarchar(200))
   - CustomerIdDocument (nvarchar(50))
   - CustomerEmail (nvarchar(200))
   - CustomerPhone (nvarchar(50))
   - SupervisedEntityId (int, FK to SupervisedEntities)
   - Description (nvarchar(2000))
   - Category (nvarchar(500))
   - Status (int) -- 1=Imported, 2=UnderValidation, etc.
   - ReceivedDate (datetime)
   - ValidationStartDate (datetime, nullable)
   - ValidationCompletedDate (datetime, nullable)
   - ValidationUserId (int, nullable)
   - ValidationNotes (nvarchar(1000))
   - LegalAnalysisStartDate (datetime, nullable)
   - LegalAnalysisCompletedDate (datetime, nullable)
   - LegalAnalystUserId (int, nullable)
   - LegalAnalysisNotes (nvarchar(2000))
   - ManagerReviewDate (datetime, nullable)
   - ManagerUserId (int, nullable)
   - ManagerApproved (bit, nullable)
   - ManagerNotes (nvarchar(1000))
   - AdministrativeReviewStartDate (datetime, nullable)
   - AdministrativeCompletedDate (datetime, nullable)
   - AdministrativeUserId (int, nullable)
   - ResponseToCustomer (nvarchar(2000))
   - ResponseSentDate (datetime, nullable)
   - CreatedDate (datetime)
   - ModifiedDate (datetime)
   - ExternalReferenceId (nvarchar(500))

5. ComplaintHistories
   - ComplaintHistoryId (int, PK, Identity)
   - ComplaintId (int, FK to Complaints)
   - UserId (int, FK to Users)
   - OldStatus (int)
   - NewStatus (int)
   - Action (nvarchar(100))
   - Notes (nvarchar(1000))
   - ActionDate (datetime)
*/

-- Check if database was created successfully
SELECT
    'Database created successfully. Run the application to create tables automatically.' AS Message,
    name AS DatabaseName,
    create_date AS CreatedDate,
    compatibility_level AS CompatibilityLevel
FROM sys.databases
WHERE name = 'ComplaintManagementDB';
GO

-- Helpful queries for after the application creates tables:

-- View all users
-- SELECT * FROM Users;

-- View all teams
-- SELECT * FROM Teams;

-- View all complaints
-- SELECT * FROM Complaints;

-- View complaint workflow history
-- SELECT
--     c.ComplaintNumber,
--     u.FullName AS UserName,
--     h.Action,
--     h.OldStatus,
--     h.NewStatus,
--     h.ActionDate
-- FROM ComplaintHistories h
-- INNER JOIN Complaints c ON h.ComplaintId = c.ComplaintId
-- INNER JOIN Users u ON h.UserId = u.UserId
-- ORDER BY h.ActionDate DESC;

-- View complaints by status
-- SELECT
--     Status,
--     COUNT(*) AS Count
-- FROM Complaints
-- GROUP BY Status;

-- View user roles distribution
-- SELECT
--     Role,
--     COUNT(*) AS Count
-- FROM Users
-- WHERE IsActive = 1
-- GROUP BY Role;
