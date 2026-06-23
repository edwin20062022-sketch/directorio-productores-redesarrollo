namespace DirectorioProductores.Domain.Common;

public abstract class AuditableEntity
{
    public int Id { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }
}