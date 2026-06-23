using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class ProducerExternalLink : AuditableEntity
{
    public int ProducerId { get; set; }

    public Producer Producer { get; set; } = null!;

    public string Label { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }
}