IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216210421_DBE01B_ConnectionProfiles'
)
BEGIN
    IF SCHEMA_ID(N'control') IS NULL EXEC(N'CREATE SCHEMA [control];');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216210421_DBE01B_ConnectionProfiles'
)
BEGIN
    CREATE TABLE [control].[Connections] (
        [Id] bigint NOT NULL IDENTITY,
        [WorkspaceId] bigint NOT NULL,
        [Name] nvarchar(80) NOT NULL,
        [NormalizedName] nvarchar(80) COLLATE Latin1_General_100_BIN2 NOT NULL,
        [OwnerIssuer] nvarchar(256) NOT NULL,
        [OwnerSubject] nvarchar(256) NOT NULL,
        [Provider] nvarchar(16) NOT NULL,
        [Host] nvarchar(253) NOT NULL,
        [Port] int NOT NULL,
        [Database] nvarchar(128) NOT NULL,
        [Authentication] nvarchar(16) NOT NULL,
        [SecretRef] nvarchar(128) NULL,
        [Version] rowversion NOT NULL,
        CONSTRAINT [PK_Connections] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Connections_Authentication] CHECK ([Authentication] IN ('SqlPassword','Windows','Entra')),
        CONSTRAINT [CK_Connections_Port] CHECK ([Port] BETWEEN 1 AND 65535),
        CONSTRAINT [CK_Connections_Provider] CHECK ([Provider] IN ('SqlServer','AzureSql')),
        CONSTRAINT [CK_Connections_SecretRef] CHECK ([Authentication] <> 'SqlPassword' OR ([SecretRef] IS NOT NULL AND LEN([SecretRef]) > 0)),
        CONSTRAINT [CK_Connections_Workspace] CHECK ([WorkspaceId] > 0)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216210421_DBE01B_ConnectionProfiles'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Connections_WorkspaceId_NormalizedName] ON [control].[Connections] ([WorkspaceId], [NormalizedName]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216210421_DBE01B_ConnectionProfiles'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216210421_DBE01B_ConnectionProfiles', N'10.0.9');
END;

COMMIT;
GO

