-- Run via sqlcmd against the intended pharmacy database, never master.
:ON ERROR EXIT
SET NOCOUNT ON;
DECLARE @Database sysname = DB_NAME();
IF DB_ID() <= 4 OR DATABASEPROPERTYEX(@Database, 'Status') <> N'ONLINE'
    THROW 51010, 'Choose an online pharmacy database (not a system database).', 1;
IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
   OR OBJECT_ID(N'dbo.InventoryStocks', N'U') IS NULL
   OR OBJECT_ID(N'dbo.SalesInvoices', N'U') IS NULL
    THROW 51011, 'This database does not look like the pharmacy database.', 1;

DECLARE @Folder nvarchar(4000) = CONVERT(nvarchar(4000), SERVERPROPERTY('InstanceDefaultBackupPath'));
IF NULLIF(@Folder, N'') IS NULL
    THROW 51012, 'Set the SQL Server instance default backup directory first.', 1;
IF RIGHT(@Folder, 1) NOT IN (N'\', N'/')
    SET @Folder += CASE WHEN CHARINDEX(N'/', @Folder) > 0 THEN N'/' ELSE N'\' END;
DECLARE @Utc datetime2(3) = SYSUTCDATETIME();
DECLARE @File nvarchar(4000) = CONCAT(@Folder, N'Pharmacy-', DB_ID(), N'-',
    CONVERT(char(8), @Utc, 112), N'-', REPLACE(CONVERT(char(12), @Utc, 114), ':', ''),
    N'-', CONVERT(char(36), NEWID()), N'.bak');

-- COPY_ONLY does not reset another backup job's differential base. No INIT or REPLACE.
BACKUP DATABASE @Database TO DISK = @File WITH COPY_ONLY, CHECKSUM, STATS = 10;
RESTORE VERIFYONLY FROM DISK = @File WITH CHECKSUM;
SELECT @Database AS DatabaseName, @File AS BackupFile, SYSUTCDATETIME() AS VerifiedAtUtc;
