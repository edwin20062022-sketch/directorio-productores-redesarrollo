namespace DirectorioProductores.Tools.ImportCsv;

internal sealed class ProducerCsvRow
{
    public string? Id { get; set; }

    public string? Categoria { get; set; }

    public string? Productor { get; set; }

    public string? Marca { get; set; }

    public string? Productos { get; set; }

    public string? Descripcion_Corta { get; set; }

    public string? Descripcion_Larga { get; set; }

    public string? Municipio_Publico { get; set; }

    public string? Telefono_Publico { get; set; }

    public string? Correo_Publico { get; set; }

    public string? Enlace { get; set; }

    public string? Imagen1 { get; set; }

    public string? Imagen2 { get; set; }

    public string? Imagen3 { get; set; }

    public string? Imagen4 { get; set; }

    public string? Whatsapp { get; set; }

    public string? Activo { get; set; }

    public string? Orden { get; set; }

    public string? Facebook { get; set; }

    public string? X { get; set; }

    public string? Instagram { get; set; }
}

internal sealed class ImportSummary
{
    public string CsvPath { get; init; } = string.Empty;

    public int RowsRead { get; set; }

    public int ProducersImported { get; set; }

    public int CategoriesCreated { get; set; }

    public int ImagesRegistered { get; set; }

    public int SocialLinksRegistered { get; set; }

    public int ExternalLinksRegistered { get; set; }

    public int IssuesFound { get; set; }

    public int SkippedRecords { get; set; }
}

internal sealed class ImportRowResult
{
    public bool Imported { get; set; }

    public bool CategoryCreated { get; set; }

    public int ImagesRegistered { get; set; }

    public int SocialLinksRegistered { get; set; }

    public int ExternalLinksRegistered { get; set; }

    public int IssuesFound { get; set; }
}

internal sealed class ImageImportResult
{
    public int ImagesRegistered { get; set; }

    public int IssuesFound { get; set; }
}
