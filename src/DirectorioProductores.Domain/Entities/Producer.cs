using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class Producer : AuditableEntity
{
    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public string LegacyId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<ProducerImage> Images { get; set; } = [];

    public ICollection<ProducerSocialLink> SocialLinks { get; set; } = [];

    public ICollection<ProducerExternalLink> ExternalLinks { get; set; } = [];
}