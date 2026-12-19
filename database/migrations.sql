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
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    CREATE TABLE [Clients] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(120) NULL,
        CONSTRAINT [PK_Clients] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    CREATE TABLE [Scooters] (
        [Id] int NOT NULL IDENTITY,
        [Model] nvarchar(100) NOT NULL,
        [Serial] nvarchar(48) NOT NULL,
        [ClientId] int NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_Scooters] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Scooters_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    CREATE TABLE [ServiceRequests] (
        [Id] int NOT NULL IDENTITY,
        [ScooterId] int NOT NULL,
        [Description] nvarchar(240) NOT NULL,
        [Price] decimal(12,2) NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_ServiceRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ServiceRequests_Price] CHECK ([Price] >= 0 AND [Price] <= 9999999.99),
        CONSTRAINT [FK_ServiceRequests_Scooters_ScooterId] FOREIGN KEY ([ScooterId]) REFERENCES [Scooters] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Email', N'Name', N'Phone') AND [object_id] = OBJECT_ID(N'[Clients]'))
        SET IDENTITY_INSERT [Clients] ON;
    EXEC(N'INSERT INTO [Clients] ([Id], [Email], [Name], [Phone])
    VALUES (1, N''olena@example.test'', N''Олена Бондар'', NULL),
    (2, N''andrii@example.test'', N''Андрій Коваль'', NULL),
    (3, N''mariia@example.test'', N''Марія Ткачук'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Email', N'Name', N'Phone') AND [object_id] = OBJECT_ID(N'[Clients]'))
        SET IDENTITY_INSERT [Clients] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClientId', N'Model', N'Serial', N'Status') AND [object_id] = OBJECT_ID(N'[Scooters]'))
        SET IDENTITY_INSERT [Scooters] ON;
    EXEC(N'INSERT INTO [Scooters] ([Id], [ClientId], [Model], [Serial], [Status])
    VALUES (1, 1, N''Segway Ninebot Max G30'', N''SC-1048'', 1),
    (2, 2, N''Xiaomi Mi Scooter 4'', N''SC-2051'', 0),
    (3, 3, N''Kugoo Kirin G2 Pro'', N''SC-3062'', 1),
    (4, 1, N''NIU KQi3 Sport'', N''SC-4084'', 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ClientId', N'Model', N'Serial', N'Status') AND [object_id] = OBJECT_ID(N'[Scooters]'))
        SET IDENTITY_INSERT [Scooters] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Price', N'ScooterId', N'Status') AND [object_id] = OBJECT_ID(N'[ServiceRequests]'))
        SET IDENTITY_INSERT [ServiceRequests] ON;
    EXEC(N'INSERT INTO [ServiceRequests] ([Id], [Description], [Price], [ScooterId], [Status])
    VALUES (1, N''Заміна гальмівних колодок'', 2450.0, 1, 1),
    (2, N''Діагностика акумулятора'', 1250.0, 2, 0),
    (3, N''Заміна покришки'', 4950.0, 4, 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Price', N'ScooterId', N'Status') AND [object_id] = OBJECT_ID(N'[ServiceRequests]'))
        SET IDENTITY_INSERT [ServiceRequests] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    CREATE INDEX [IX_Scooters_ClientId] ON [Scooters] ([ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Scooters_Serial] ON [Scooters] ([Serial]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    CREATE INDEX [IX_ServiceRequests_ScooterId] ON [ServiceRequests] ([ScooterId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219120743_Initial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261219120743_Initial', N'10.0.16');
END;

COMMIT;
GO
