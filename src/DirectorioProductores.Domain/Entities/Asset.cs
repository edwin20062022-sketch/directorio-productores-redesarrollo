using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class Asset : AuditableEntity
{
    public string RelativePath { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string AssetKind { get; set; } = string.Empty;

    public string? ContentType { get; set; }

    public string? AltText { get; set; }

    public string? Title { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public long? SizeInBytes { get; set; }
}