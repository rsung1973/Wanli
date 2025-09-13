-- Campground / Site Management schema for Microsoft SQL Server
-- File: WebHome/sql/campground_schema.sql
-- Generated: 2025-09-07
-- Notes: Safe CREATE (wrapped with IF NOT EXISTS checks). Adjust datatypes / lengths as needed for your environment.
SET NOCOUNT ON;

--------------------------------------------------------------------------------
-- 1) Campgrounds
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Campgrounds') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Campgrounds (
    CampgroundId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(2000) NULL,
    TimeZone NVARCHAR(50) NULL,
    Address NVARCHAR(500) NULL,
    Location GEOGRAPHY NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL
);
END
GO

--------------------------------------------------------------------------------
-- 2) Areas
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Areas') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Areas (
    AreaId INT IDENTITY(1,1) PRIMARY KEY,
    CampgroundId INT NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    SortOrder INT DEFAULT 0,
    CONSTRAINT FK_Areas_Campgrounds FOREIGN KEY (CampgroundId) REFERENCES dbo.Campgrounds(CampgroundId)
);
END
GO

--------------------------------------------------------------------------------
-- 3) SiteTypes
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.SiteTypes') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.SiteTypes (
    SiteTypeId INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(50) NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    MaxOccupancy INT DEFAULT 4,
    Description NVARCHAR(1000) NULL
);
END
GO

--------------------------------------------------------------------------------
-- 4) Sites
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Sites') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Sites (
    SiteId INT IDENTITY(1,1) PRIMARY KEY,
    CampgroundId INT NOT NULL,
    AreaId INT NULL,
    SiteNumber NVARCHAR(50) NOT NULL,
    SiteTypeId INT NOT NULL,
    IsAccessible BIT NOT NULL DEFAULT 0,
    MaxRvLength INT NULL,
    HasElectricity BIT NOT NULL DEFAULT 0,
    HasWater BIT NOT NULL DEFAULT 0,
    Notes NVARCHAR(2000) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL
);
ALTER TABLE dbo.Sites
    ADD CONSTRAINT UQ_Sites_Campground_SiteNumber UNIQUE (CampgroundId, SiteNumber);
ALTER TABLE dbo.Sites
    ADD CONSTRAINT FK_Sites_Campgrounds FOREIGN KEY (CampgroundId) REFERENCES dbo.Campgrounds(CampgroundId);
ALTER TABLE dbo.Sites
    ADD CONSTRAINT FK_Sites_Areas FOREIGN KEY (AreaId) REFERENCES dbo.Areas(AreaId);
ALTER TABLE dbo.Sites
    ADD CONSTRAINT FK_Sites_SiteTypes FOREIGN KEY (SiteTypeId) REFERENCES dbo.SiteTypes(SiteTypeId);
END
GO

CREATE INDEX IX_Sites_Campground_SiteType ON dbo.Sites(CampgroundId, SiteTypeId);
GO

--------------------------------------------------------------------------------
-- 5) Amenities
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Amenities') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Amenities (
    AmenityId INT IDENTITY(1,1) PRIMARY KEY,
    Code NVARCHAR(50) UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL
);
END
GO

--------------------------------------------------------------------------------
-- 6) SiteAmenities
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.SiteAmenities') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.SiteAmenities (
    SiteAmenityId INT IDENTITY(1,1) PRIMARY KEY,
    SiteId INT NOT NULL,
    AmenityId INT NOT NULL
);
ALTER TABLE dbo.SiteAmenities
    ADD CONSTRAINT FK_SiteAmenities_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites(SiteId);
ALTER TABLE dbo.SiteAmenities
    ADD CONSTRAINT FK_SiteAmenities_Amenities FOREIGN KEY (AmenityId) REFERENCES dbo.Amenities(AmenityId);
ALTER TABLE dbo.SiteAmenities
    ADD CONSTRAINT UQ_SiteAmenity UNIQUE (SiteId, AmenityId);
END
GO

--------------------------------------------------------------------------------
-- 7) SitePhotos
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.SitePhotos') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.SitePhotos (
    PhotoId INT IDENTITY(1,1) PRIMARY KEY,
    SiteId INT NOT NULL,
    Url NVARCHAR(1000) NOT NULL,
    Caption NVARCHAR(500) NULL,
    SortOrder INT DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
ALTER TABLE dbo.SitePhotos
    ADD CONSTRAINT FK_SitePhotos_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites(SiteId);
END
GO

--------------------------------------------------------------------------------
-- 8) RatePlans
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.RatePlans') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.RatePlans (
    RatePlanId INT IDENTITY(1,1) PRIMARY KEY,
    CampgroundId INT NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
ALTER TABLE dbo.RatePlans
    ADD CONSTRAINT FK_RatePlans_Campgrounds FOREIGN KEY (CampgroundId) REFERENCES dbo.Campgrounds(CampgroundId);
END
GO

--------------------------------------------------------------------------------
-- 9) Rates
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Rates') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Rates (
    RateId INT IDENTITY(1,1) PRIMARY KEY,
    RatePlanId INT NOT NULL,
    SiteTypeId INT NULL,
    FromDate DATE NOT NULL,
    ToDate DATE NOT NULL,
    PricePerNight DECIMAL(10,2) NOT NULL,
    MinNights INT DEFAULT 1,
    MaxNights INT NULL,
    CONSTRAINT CHK_Rates_DateRange CHECK (FromDate <= ToDate)
);
ALTER TABLE dbo.Rates
    ADD CONSTRAINT FK_Rates_RatePlans FOREIGN KEY (RatePlanId) REFERENCES dbo.RatePlans(RatePlanId);
ALTER TABLE dbo.Rates
    ADD CONSTRAINT FK_Rates_SiteTypes FOREIGN KEY (SiteTypeId) REFERENCES dbo.SiteTypes(SiteTypeId);
END
GO

CREATE INDEX IX_Rates_Plan_Date ON dbo.Rates(RatePlanId, FromDate, ToDate);
GO

--------------------------------------------------------------------------------
-- 10) Customers
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Customers') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    ExternalId UNIQUEIDENTIFIER NULL,
    FirstName NVARCHAR(200) NOT NULL,
    LastName NVARCHAR(200) NULL,
    Email NVARCHAR(320) NULL,
    Phone NVARCHAR(50) NULL,
    Address NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
END
GO

CREATE INDEX IX_Customers_Email ON dbo.Customers(Email);
GO

--------------------------------------------------------------------------------
-- 11) ReservationStatuses (lookup)
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.ReservationStatuses') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.ReservationStatuses (
    ReservationStatusId TINYINT PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);
END
GO

--------------------------------------------------------------------------------
-- 12) Reservations
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Reservations') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Reservations (
    ReservationId BIGINT IDENTITY(1,1) PRIMARY KEY,
    ReservationNumber NVARCHAR(50) NOT NULL UNIQUE,
    CustomerId INT NOT NULL,
    CampgroundId INT NOT NULL,
    RatePlanId INT NULL,
    Status TINYINT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NULL,
    TotalAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
    Currency NVARCHAR(10) NOT NULL DEFAULT 'TWD',
    Notes NVARCHAR(2000) NULL
);
ALTER TABLE dbo.Reservations
    ADD CONSTRAINT FK_Reservations_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId);
ALTER TABLE dbo.Reservations
    ADD CONSTRAINT FK_Reservations_Campgrounds FOREIGN KEY (CampgroundId) REFERENCES dbo.Campgrounds(CampgroundId);
ALTER TABLE dbo.Reservations
    ADD CONSTRAINT FK_Reservations_Status FOREIGN KEY (Status) REFERENCES dbo.ReservationStatuses(ReservationStatusId);
END
GO

CREATE INDEX IX_Reservations_Customer ON dbo.Reservations(CustomerId);
GO

--------------------------------------------------------------------------------
-- 13) ReservationItems
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.ReservationItems') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.ReservationItems (
    ReservationItemId BIGINT IDENTITY(1,1) PRIMARY KEY,
    ReservationId BIGINT NOT NULL,
    SiteId INT NULL,
    SiteTypeId INT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    --Nights AS DATEDIFF(DAY, StartDate, EndDate) PERSISTED,
    PricePerNight DECIMAL(10,2) NOT NULL,
    --LineAmount AS (PricePerNight * Nights) PERSISTED,
    CONSTRAINT CHK_RI_Dates CHECK (StartDate < EndDate)
);
ALTER TABLE dbo.ReservationItems
    ADD CONSTRAINT FK_RI_Reservations FOREIGN KEY (ReservationId) REFERENCES dbo.Reservations(ReservationId);
ALTER TABLE dbo.ReservationItems
    ADD CONSTRAINT FK_RI_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites(SiteId);
ALTER TABLE dbo.ReservationItems
    ADD CONSTRAINT FK_RI_SiteTypes FOREIGN KEY (SiteTypeId) REFERENCES dbo.SiteTypes(SiteTypeId);

ALTER TABLE dbo.ReservationItems ADD Nights AS DATEDIFF(DAY, StartDate, EndDate) PERSISTED;
ALTER TABLE dbo.ReservationItems ADD LineAmount AS (PricePerNight * DATEDIFF(DAY, StartDate, EndDate)) PERSISTED;
END
GO

CREATE INDEX IX_ReservationItems_SiteId_Start_End ON dbo.ReservationItems(SiteId, StartDate, EndDate);
GO

--------------------------------------------------------------------------------
-- 14) Payments
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Payments') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Payments (
    PaymentId BIGINT IDENTITY(1,1) PRIMARY KEY,
    ReservationId BIGINT NOT NULL,
    Amount DECIMAL(12,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL DEFAULT 'TWD',
    PaymentMethod NVARCHAR(100) NULL,
    ProviderReference NVARCHAR(500) NULL,
    PaidAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Status NVARCHAR(50) NOT NULL
);
ALTER TABLE dbo.Payments
    ADD CONSTRAINT FK_Payments_Reservations FOREIGN KEY (ReservationId) REFERENCES dbo.Reservations(ReservationId);
END
GO

CREATE INDEX IX_Payments_Reservation_PaidAt ON dbo.Payments(ReservationId, PaidAt);
GO

--------------------------------------------------------------------------------
-- 15) SiteBlocks
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.SiteBlocks') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.SiteBlocks (
    SiteBlockId BIGINT IDENTITY(1,1) PRIMARY KEY,
    SiteId INT NOT NULL,
    BlockType NVARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    Reason NVARCHAR(1000) NULL,
    CreatedBy INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CHK_SiteBlocks_Dates CHECK (StartDate < EndDate)
);
ALTER TABLE dbo.SiteBlocks
    ADD CONSTRAINT FK_SiteBlocks_Sites FOREIGN KEY (SiteId) REFERENCES dbo.Sites(SiteId);
END
GO

CREATE INDEX IX_SiteBlocks_Site_Start_End ON dbo.SiteBlocks(SiteId, StartDate, EndDate);
GO

--------------------------------------------------------------------------------
-- 16) MaintenanceRequests
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.MaintenanceRequests') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.MaintenanceRequests (
    RequestId BIGINT IDENTITY(1,1) PRIMARY KEY,
    SiteId INT NULL,
    CampgroundId INT NOT NULL,
    ReportedBy INT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(2000) NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Open',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
END
GO

--------------------------------------------------------------------------------
-- 17) Reviews
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.Reviews') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.Reviews (
    ReviewId BIGINT IDENTITY(1,1) PRIMARY KEY,
    ReservationId BIGINT NULL,
    SiteId INT NULL,
    CustomerId INT NULL,
    Rating TINYINT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Title NVARCHAR(200) NULL,
    Body NVARCHAR(2000) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
END
GO

--------------------------------------------------------------------------------
-- 18) AuditLog
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'dbo.AuditLog') AND type in (N'U'))
BEGIN
CREATE TABLE dbo.AuditLog (
    AuditId BIGINT IDENTITY(1,1) PRIMARY KEY,
    EntityName NVARCHAR(200) NOT NULL,
    EntityId NVARCHAR(100) NULL,
    Action NVARCHAR(50) NOT NULL,
    Payload NVARCHAR(MAX) NULL,
    CreatedBy INT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
END
GO

--------------------------------------------------------------------------------
-- Seed ReservationStatuses
--------------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.ReservationStatuses)
BEGIN
    INSERT INTO dbo.ReservationStatuses (ReservationStatusId, Name)
    VALUES (1,'Pending'), (2,'Confirmed'), (3,'CheckedIn'), (4,'CheckedOut'), (5,'Cancelled'), (6,'NoShow'), (7,'Blocked');
END
GO

--------------------------------------------------------------------------------
-- Transaction-safe reservation template (example)
-- Usage: adapt parameters and call within your application / stored proc.
--------------------------------------------------------------------------------
/*
BEGIN TRAN;
DECLARE @siteId INT = 123;
DECLARE @customerId INT = 456;
DECLARE @campgroundId INT = 1;
DECLARE @start DATE = '2025-09-20';
DECLARE @end DATE = '2025-09-22';

-- Lock candidate site rows to avoid race conditions
IF EXISTS (
    SELECT 1 FROM dbo.ReservationItems ri
    JOIN dbo.Reservations r ON ri.ReservationId = r.ReservationId
    WITH (UPDLOCK, HOLDLOCK)
    WHERE ri.SiteId = @siteId
      AND r.Status IN (1,2) -- Pending or Confirmed (adjust per business)
      AND NOT (ri.EndDate <= @start OR ri.StartDate >= @end)
) OR EXISTS (
    SELECT 1 FROM dbo.SiteBlocks b WITH (UPDLOCK, HOLDLOCK)
    WHERE b.SiteId = @siteId
      AND NOT (b.EndDate <= @start OR b.StartDate >= @end)
)
BEGIN
    ROLLBACK TRAN;
    RAISERROR('Site not available for the selected dates',16,1);
    RETURN;
END

-- Create reservation and item
INSERT INTO dbo.Reservations (ReservationNumber, CustomerId, CampgroundId, Status, TotalAmount, Currency)
VALUES ('R-20250907-0001', @customerId, @campgroundId, 1, 1200.00, 'TWD');
DECLARE @resId BIGINT = SCOPE_IDENTITY();

INSERT INTO dbo.ReservationItems (ReservationId, SiteId, StartDate, EndDate, PricePerNight)
VALUES (@resId, @siteId, @start, @end, 600.00);

COMMIT TRAN;
*/

GO

--------------------------------------------------------------------------------
-- Index recommendations (already created some above). Add additional as needed.
--------------------------------------------------------------------------------
-- Example: useful composite indexes for availability searches
CREATE INDEX IX_RI_Site_Start_End ON dbo.ReservationItems(SiteId, StartDate, EndDate);
GO

-- End of file
PRINT 'campground_schema.sql executed/loaded';
GO
