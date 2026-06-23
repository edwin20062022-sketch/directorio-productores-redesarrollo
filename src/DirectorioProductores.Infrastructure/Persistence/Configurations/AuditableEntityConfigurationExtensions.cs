using DirectorioProductores.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal static class AuditableEntityConfigurationExtensions
{
    internal static void ConfigureAuditable<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : AuditableEntity
    {
        builder.Property(entity => entity.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.Property(entity => entity.CreatedAtUtc)
            .HasPrecision(7)
            .HasDefaultValueSql("CAST(SYSUTCDATETIME() AS datetimeoffset(7))")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAtUtc)
            .HasPrecision(7)
            .HasDefaultValueSql("CAST(SYSUTCDATETIME() AS datetimeoffset(7))")
            .IsRequired();
    }
}