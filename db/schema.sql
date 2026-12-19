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
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    CREATE TABLE [Customers] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(200) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    CREATE TABLE [SavingsAccounts] (
        [Id] int NOT NULL IDENTITY,
        [CustomerId] int NOT NULL,
        [AccountNumber] nvarchar(20) NOT NULL,
        [Balance] decimal(18,2) NOT NULL,
        [OpenedOn] date NOT NULL,
        CONSTRAINT [PK_SavingsAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_SavingsAccounts_Balance] CHECK ([Balance] >= 0),
        CONSTRAINT [FK_SavingsAccounts_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    CREATE TABLE [Transactions] (
        [Id] bigint NOT NULL IDENTITY,
        [SavingsAccountId] int NOT NULL,
        [Type] nvarchar(20) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [BalanceAfter] decimal(18,2) NOT NULL,
        [Description] nvarchar(200) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Transactions_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [FK_Transactions_SavingsAccounts_SavingsAccountId] FOREIGN KEY ([SavingsAccountId]) REFERENCES [SavingsAccounts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_Email] ON [Customers] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SavingsAccounts_AccountNumber] ON [SavingsAccounts] ([AccountNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SavingsAccounts_CustomerId] ON [SavingsAccounts] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transactions_SavingsAccountId_CreatedAt] ON [Transactions] ([SavingsAccountId], [CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218085350_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218085350_InitialCreate', N'11.0.1');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218094412_AddAccountRowVersion'
)
BEGIN
    ALTER TABLE [SavingsAccounts] ADD [RowVersion] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218094412_AddAccountRowVersion'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218094412_AddAccountRowVersion', N'11.0.1');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218184349_AddFixedDeposits'
)
BEGIN
    CREATE TABLE [FixedDeposits] (
        [Id] int NOT NULL IDENTITY,
        [FdNumber] nvarchar(20) NOT NULL,
        [CustomerId] int NOT NULL,
        [SavingsAccountId] int NOT NULL,
        [Principal] decimal(18,2) NOT NULL,
        [AnnualInterestRate] decimal(5,2) NOT NULL,
        [TenureMonths] int NOT NULL,
        [StartDate] date NOT NULL,
        [MaturityDate] date NOT NULL,
        [MaturityAmount] decimal(18,2) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [ClosedOn] date NULL,
        [PayoutAmount] decimal(18,2) NULL,
        [PenaltyAmount] decimal(18,2) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_FixedDeposits] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_FixedDeposits_Dates] CHECK ([MaturityDate] > [StartDate]),
        CONSTRAINT [CK_FixedDeposits_Principal] CHECK ([Principal] > 0),
        CONSTRAINT [CK_FixedDeposits_Tenure] CHECK ([TenureMonths] > 0),
        CONSTRAINT [FK_FixedDeposits_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_FixedDeposits_SavingsAccounts_SavingsAccountId] FOREIGN KEY ([SavingsAccountId]) REFERENCES [SavingsAccounts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218184349_AddFixedDeposits'
)
BEGIN
    CREATE INDEX [IX_FixedDeposits_CustomerId] ON [FixedDeposits] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218184349_AddFixedDeposits'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FixedDeposits_FdNumber] ON [FixedDeposits] ([FdNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218184349_AddFixedDeposits'
)
BEGIN
    CREATE INDEX [IX_FixedDeposits_SavingsAccountId] ON [FixedDeposits] ([SavingsAccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218184349_AddFixedDeposits'
)
BEGIN
    CREATE INDEX [IX_FixedDeposits_Status_MaturityDate] ON [FixedDeposits] ([Status], [MaturityDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261218184349_AddFixedDeposits'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261218184349_AddFixedDeposits', N'11.0.1');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219101751_AddSavingsInterest'
)
BEGIN
    ALTER TABLE [SavingsAccounts] ADD [AccruedInterest] decimal(18,4) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219101751_AddSavingsInterest'
)
BEGIN
    ALTER TABLE [SavingsAccounts] ADD [AnnualInterestRate] decimal(5,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219101751_AddSavingsInterest'
)
BEGIN
    ALTER TABLE [SavingsAccounts] ADD [LastAccrualDate] date NOT NULL DEFAULT '0001-01-01';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219101751_AddSavingsInterest'
)
BEGIN
    ALTER TABLE [SavingsAccounts] ADD [LastInterestCreditDate] date NOT NULL DEFAULT '0001-01-01';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219101751_AddSavingsInterest'
)
BEGIN
    CREATE TABLE [InterestRunLogs] (
        [Id] int NOT NULL IDENTITY,
        [RunAt] datetime2 NOT NULL,
        [AsOfDate] date NOT NULL,
        [TriggeredBy] nvarchar(100) NOT NULL,
        [AccountsAccrued] int NOT NULL,
        [InterestAccrued] decimal(18,4) NOT NULL,
        [AccountsCredited] int NOT NULL,
        [InterestCredited] decimal(18,2) NOT NULL,
        [FdsMatured] int NOT NULL,
        [FdPayout] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_InterestRunLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219101751_AddSavingsInterest'
)
BEGIN
    EXEC(N'UPDATE SavingsAccounts SET AnnualInterestRate = 3.50, LastAccrualDate = OpenedOn, LastInterestCreditDate = OpenedOn')
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219101751_AddSavingsInterest'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261219101751_AddSavingsInterest', N'11.0.1');
END;

COMMIT;
GO

