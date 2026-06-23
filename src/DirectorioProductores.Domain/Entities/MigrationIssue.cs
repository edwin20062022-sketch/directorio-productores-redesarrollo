using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class MigrationIssue : AuditableEntity
{
    public int MigrationBatchId { get; set; }

    public MigrationBatch MigrationBatch { get; set; } = null!;

    public int? RowNumber { get; set; }

    public string Severity { get; set; } = string.Empty;

    public string EntityName { get; set; } = string.Empty;

    public string? LegacyId { get; set; }

    public string? Code { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? RawData { get; set; }
}