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
GO

CREATE TABLE [Assets] (
    [Id] int NOT NULL IDENTITY,
    [RelativePath] nvarchar(500) NOT NULL,
    [FileName] nvarchar(255) NOT NULL,
    [AssetKind] nvarchar(50) NOT NULL,
    [ContentType] nvarchar(100) NULL,
    [AltText] nvarchar(200) NULL,
    [Title] nvarchar(200) NULL,
    [Width] int NULL,
    [Height] int NULL,
    [SizeInBytes] bigint NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_Assets] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(200) NOT NULL,
    [Slug] nvarchar(150) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [MigrationBatches] (
    [Id] int NOT NULL IDENTITY,
    [SourceName] nvarchar(100) NOT NULL,
    [SourceFileName] nvarchar(260) NOT NULL,
    [SourceChecksum] nvarchar(128) NULL,
    [Status] nvarchar(50) NOT NULL,
    [StartedAtUtc] datetimeoffset NOT NULL,
    [CompletedAtUtc] datetimeoffset NULL,
    [TotalRecords] int NOT NULL,
    [ImportedRecords] int NOT NULL,
    [FailedRecords] int NOT NULL,
    [Notes] nvarchar(2000) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_MigrationBatches] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [CategoryAliases] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [Slug] nvarchar(150) NOT NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_CategoryAliases] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CategoryAliases_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Producers] (
    [Id] int NOT NULL IDENTITY,
    [CategoryId] int NOT NULL,
    [LegacyId] nvarchar(100) NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Description] nvarchar(4000) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_Producers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Producers_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [MigrationIssues] (
    [Id] int NOT NULL IDENTITY,
    [MigrationBatchId] int NOT NULL,
    [RowNumber] int NULL,
    [Severity] nvarchar(20) NOT NULL,
    [EntityName] nvarchar(100) NOT NULL,
    [LegacyId] nvarchar(100) NULL,
    [Code] nvarchar(50) NULL,
    [Message] nvarchar(1000) NOT NULL,
    [RawData] nvarchar(4000) NULL,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_MigrationIssues] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MigrationIssues_MigrationBatches_MigrationBatchId] FOREIGN KEY ([MigrationBatchId]) REFERENCES [MigrationBatches] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProducerExternalLinks] (
    [Id] int NOT NULL IDENTITY,
    [ProducerId] int NOT NULL,
    [Label] nvarchar(150) NOT NULL,
    [Url] nvarchar(500) NOT NULL,
    [DisplayOrder] int NOT NULL DEFAULT 0,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_ProducerExternalLinks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProducerExternalLinks_Producers_ProducerId] FOREIGN KEY ([ProducerId]) REFERENCES [Producers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProducerImages] (
    [Id] int NOT NULL IDENTITY,
    [ProducerId] int NOT NULL,
    [AssetId] int NOT NULL,
    [AltText] nvarchar(200) NULL,
    [Caption] nvarchar(500) NULL,
    [DisplayOrder] int NOT NULL DEFAULT 0,
    [IsPrimary] bit NOT NULL DEFAULT CAST(0 AS bit),
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_ProducerImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProducerImages_Assets_AssetId] FOREIGN KEY ([AssetId]) REFERENCES [Assets] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProducerImages_Producers_ProducerId] FOREIGN KEY ([ProducerId]) REFERENCES [Producers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProducerSocialLinks] (
    [Id] int NOT NULL IDENTITY,
    [ProducerId] int NOT NULL,
    [Platform] nvarchar(50) NOT NULL,
    [Url] nvarchar(500) NOT NULL,
    [Handle] nvarchar(100) NULL,
    [DisplayOrder] int NOT NULL DEFAULT 0,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    [UpdatedAtUtc] datetimeoffset(7) NOT NULL DEFAULT (CAST(SYSUTCDATETIME() AS datetimeoffset(7))),
    CONSTRAINT [PK_ProducerSocialLinks] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProducerSocialLinks_Producers_ProducerId] FOREIGN KEY ([ProducerId]) REFERENCES [Producers] ([Id]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_Assets_RelativePath] ON [Assets] ([RelativePath]);
GO

CREATE UNIQUE INDEX [IX_Categories_Slug] ON [Categories] ([Slug]);
GO

CREATE INDEX [IX_CategoryAliases_CategoryId] ON [CategoryAliases] ([CategoryId]);
GO

CREATE UNIQUE INDEX [IX_CategoryAliases_Slug] ON [CategoryAliases] ([Slug]);
GO

CREATE INDEX [IX_MigrationIssues_MigrationBatchId_RowNumber] ON [MigrationIssues] ([MigrationBatchId], [RowNumber]);
GO

CREATE INDEX [IX_ProducerExternalLinks_ProducerId_DisplayOrder] ON [ProducerExternalLinks] ([ProducerId], [DisplayOrder]);
GO

CREATE INDEX [IX_ProducerImages_AssetId] ON [ProducerImages] ([AssetId]);
GO

CREATE INDEX [IX_ProducerImages_ProducerId_DisplayOrder] ON [ProducerImages] ([ProducerId], [DisplayOrder]);
GO

CREATE INDEX [IX_Producers_CategoryId] ON [Producers] ([CategoryId]);
GO

CREATE UNIQUE INDEX [IX_Producers_LegacyId] ON [Producers] ([LegacyId]);
GO

CREATE UNIQUE INDEX [IX_ProducerSocialLinks_ProducerId_Platform] ON [ProducerSocialLinks] ([ProducerId], [Platform]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260623200203_InitialCreate', N'8.0.28');
GO

COMMIT;
GO

