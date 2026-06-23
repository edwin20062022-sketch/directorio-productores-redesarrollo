using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectorioProductores.Infrastructure.Persistence.Configurations;

internal sealed class MigrationIssueConfiguration : IEntityTypeConfiguration<MigrationIssue>
{
    public void Configure(EntityTypeBuilder<MigrationIssue> builder)
    {
        builder.ToTable("MigrationIssues");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Severity)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(entity => entity.EntityName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(entity => entity.LegacyId)
            .HasMaxLength(100);

        builder.Property(entity => entity.Code)
            .HasMaxLength(50);

        builder.Property(entity => entity.Message)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(entity => entity.RawData)
            .HasMaxLength(4000);

        builder.HasIndex(entity => new { entity.MigrationBatchId, entity.RowNumber });

        builder.HasOne(entity => entity.MigrationBatch)
            .WithMany(batch => batch.Issues)
            .HasForeignKey(entity => entity.MigrationBatchId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ConfigureAuditable();
    }
}