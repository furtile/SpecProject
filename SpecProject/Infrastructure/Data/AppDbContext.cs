using Microsoft.EntityFrameworkCore;
using SpecProject.Domain;

namespace SpecProject.Infrastructure.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ReleaseCall> ReleaseCalls => Set<ReleaseCall>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var releaseCall = modelBuilder.Entity<ReleaseCall>();
        releaseCall.ToTable("ReleaseCalls");
        releaseCall.HasKey(x => x.Id);
        releaseCall.Property(x => x.Id).ValueGeneratedNever();
        releaseCall.Property(x => x.CreateDate).IsRequired();
        releaseCall.Property(x => x.ModifiedDate);
        releaseCall.Property(x => x.ProviderName).HasMaxLength(200).IsRequired();
        releaseCall.Property(x => x.LifeQty).IsRequired();
    }
}
