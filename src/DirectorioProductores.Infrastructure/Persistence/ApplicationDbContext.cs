using DirectorioProductores.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DirectorioProductores.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<CategoryAlias> CategoryAliases => Set<CategoryAlias>();

    public DbSet<Producer> Producers => Set<Producer>();

    public DbSet<ProducerImage> ProducerImages => Set<ProducerImage>();

    public DbSet<ProducerSocialLink> ProducerSocialLinks => Set<ProducerSocialLink>();

    public DbSet<ProducerExternalLink> ProducerExternalLinks => Set<ProducerExternalLink>();

    public DbSet<Asset> Assets => Set<Asset>();

    public DbSet<MigrationBatch> MigrationBatches => Set<MigrationBatch>();

    public DbSet<MigrationIssue> MigrationIssues => Set<MigrationIssue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
