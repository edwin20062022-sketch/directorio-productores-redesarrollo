using DirectorioProductores.Domain.Common;

namespace DirectorioProductores.Domain.Entities;

public sealed class CategoryAlias : AuditableEntity
{
    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public string Slug { get; set; } = string.Empty;
}