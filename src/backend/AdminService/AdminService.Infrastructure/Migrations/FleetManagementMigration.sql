-- This is an example of the migration that should be applied to the database.
-- Run: dotnet ef migrations add "AddFleetManagement" -p AdminService.Infrastructure -s AdminService.API
-- Then: dotnet ef database update -p AdminService.Infrastructure -s AdminService.API

-- Add ShipmentDriver Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ShipmentDrivers')
BEGIN
    CREATE TABLE [ShipmentDrivers] (
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [ShipmentId] UNIQUEIDENTIFIER NOT NULL,
        [DriverId] UNIQUEIDENTIFIER NOT NULL,
        [AssignedAtUtc] DATETIME2 NOT NULL,
        [Status] NVARCHAR(MAX) NOT NULL DEFAULT 'Active',
        CONSTRAINT [PK_ShipmentDrivers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ShipmentDrivers_Drivers_DriverId] FOREIGN KEY ([DriverId]) 
            REFERENCES [Drivers] ([DriverId]) ON DELETE RESTRICT
    );
    
    CREATE INDEX [IX_ShipmentDriver_ShipmentId_Status] 
        ON [ShipmentDrivers] ([ShipmentId], [Status]);
END
GO

-- Verify Driver table exists and has correct columns
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Drivers')
BEGIN
    CREATE TABLE [Drivers] (
        [DriverId] UNIQUEIDENTIFIER NOT NULL,
        [Name] NVARCHAR(MAX) NOT NULL,
        [PhoneNumber] NVARCHAR(MAX) NOT NULL,
        [VehicleNumber] NVARCHAR(MAX) NOT NULL,
        [VehicleType] NVARCHAR(MAX) NOT NULL,
        [Status] NVARCHAR(MAX) NOT NULL DEFAULT 'Available',
        CONSTRAINT [PK_Drivers] PRIMARY KEY ([DriverId])
    );
END
ELSE
BEGIN
    -- Add Status column if it doesn't exist
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'Drivers' AND COLUMN_NAME = 'Status')
    BEGIN
        ALTER TABLE [Drivers] ADD [Status] NVARCHAR(MAX) NOT NULL DEFAULT 'Available';
    END
END
GO

PRINT 'Migration completed successfully!';
