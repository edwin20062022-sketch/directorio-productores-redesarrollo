SET XACT_ABORT ON;
GO
CREATE TABLE dbo.DirectoryCategories (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name nvarchar(200) NOT NULL,
    Slug nvarchar(120) NOT NULL UNIQUE
);
GO
CREATE TABLE dbo.DirectoryProducers (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    GivenName nvarchar(200) NOT NULL,
    PaternalSurname nvarchar(200) NOT NULL,
    MaternalSurname nvarchar(200) NOT NULL,
    FullName nvarchar(450) NOT NULL,
    NameKey nvarchar(450) NOT NULL,
    CONSTRAINT UQ_DirectoryProducers_NameKey UNIQUE (NameKey)
);
GO
CREATE TABLE dbo.DirectoryOfferings (
    Id int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ProducerId int NOT NULL REFERENCES dbo.DirectoryProducers(Id),
    CategoryId int NOT NULL REFERENCES dbo.DirectoryCategories(Id),
    SourceRow int NOT NULL UNIQUE,
    Products nvarchar(max) NOT NULL,
    Brand nvarchar(300) NULL,
    ProductDescription nvarchar(max) NOT NULL,
    ContactNumber nvarchar(100) NULL,
    Email nvarchar(254) NULL,
    SocialPage nvarchar(max) NULL
);
GO
CREATE INDEX IX_DirectoryOfferings_CategoryId ON dbo.DirectoryOfferings(CategoryId);
CREATE INDEX IX_DirectoryOfferings_ProducerId ON dbo.DirectoryOfferings(ProducerId);
GO
