using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class MigrationBatchConfiguration : IEntityTypeConfiguration<MigrationBatch>
{
    public void Configure(EntityTypeBuilder<MigrationBatch> builder)
    {
        builder.ToTable("MigrationBatches");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.SourceName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(entity => entity.SourceFileName)
            .HasMaxLength(260)
            .IsRequired();

        builder.Property(entity => entity.SourceChecksum)
            .HasMaxLength(128);

        builder.Property(entity => entity.Status)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(entity => entity.Notes)
            .HasMaxLength(2000);

        builder.ConfigureAuditable();
    }
}