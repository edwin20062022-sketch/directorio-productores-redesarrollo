SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF (SELECT COUNT(*) FROM dbo.DirectoryOfferings) <> 86
    OR (SELECT COUNT(*) FROM dbo.DirectoryProducers) <> 82
    OR (SELECT COUNT(*) FROM dbo.DirectoryCategories) <> 12
    THROW 50001, 'La carga nueva no tiene los conteos verificados; se conserva el esquema anterior.', 1;

DROP TABLE dbo.ProducerImages;
DROP TABLE dbo.ProducerSocialLinks;
DROP TABLE dbo.ProducerExternalLinks;
DROP TABLE dbo.MigrationIssues;
DROP TABLE dbo.CategoryAliases;
DROP TABLE dbo.Producers;
DROP TABLE dbo.Assets;
DROP TABLE dbo.MigrationBatches;
DROP TABLE dbo.Categories;
DROP TABLE dbo.__EFMigrationsHistory;

COMMIT TRANSACTION;
