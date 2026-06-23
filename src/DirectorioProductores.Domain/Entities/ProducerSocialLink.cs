using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class ProducerSocialLink : AuditableEntity
{
    public int ProducerId { get; set; }

    public Producer Producer { get; set; } = null!;

    public string Platform { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string? Handle { get; set; }

    public int DisplayOrder { get; set; }
}