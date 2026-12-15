-- Run only in a dedicated, empty demo database.
SET XACT_ABORT ON;
IF DB_NAME() <> N'DataBridgeDemo' THROW 50001, 'Incorrect demo database', 1;
BEGIN TRANSACTION;
IF SCHEMA_ID('demo') IS NULL EXEC('CREATE SCHEMA demo');
IF OBJECT_ID('demo.Runs', 'U') IS NULL
    CREATE TABLE demo.Runs (Id bigint IDENTITY PRIMARY KEY, Status nvarchar(120) NOT NULL);
IF NOT EXISTS (SELECT 1 FROM demo.Runs)
    INSERT demo.Runs (Status) VALUES (N'Pending');
COMMIT;
