using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class Producer : AuditableEntity
{
    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public string LegacyId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Brand { get; set; }

    public string? Products { get; set; }

    public string? ShortDescription { get; set; }

    public string? LongDescription { get; set; }

    public string? Municipality { get; set; }

    public string? PhonePublic { get; set; }

    public string? EmailPublic { get; set; }

    public string? WebsiteUrl { get; set; }

    public string? Whatsapp { get; set; }

    public int DisplayOrder { get; set; }

    public string? Description { get; set; }

    public ICollection<ProducerImage> Images { get; set; } = [];

    public ICollection<ProducerSocialLink> SocialLinks { get; set; } = [];

    public ICollection<ProducerExternalLink> ExternalLinks { get; set; } = [];
}