using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class MigrationBatch : AuditableEntity
{
    public string SourceName { get; set; } = string.Empty;

    public string SourceFileName { get; set; } = string.Empty;

    public string? SourceChecksum { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTimeOffset StartedAtUtc { get; set; }

    public DateTimeOffset? CompletedAtUtc { get; set; }

    public int TotalRecords { get; set; }

    public int ImportedRecords { get; set; }

    public int FailedRecords { get; set; }

    public string? Notes { get; set; }

    public ICollection<MigrationIssue> Issues { get; set; } = [];
}