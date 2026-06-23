using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class ProducerImage : AuditableEntity
{
    public int ProducerId { get; set; }

    public Producer Producer { get; set; } = null!;

    public int AssetId { get; set; }

    public Asset Asset { get; set; } = null!;

    public string? AltText { get; set; }

    public string? Caption { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsPrimary { get; set; }
}