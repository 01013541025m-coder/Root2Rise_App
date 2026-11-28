using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Root2Rise.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Garden> Gardens => Set<Garden>();
    public DbSet<CatalogPlant> CatalogPlants => Set<CatalogPlant>();
    public DbSet<Plant> Plants => Set<Plant>();
    public DbSet<CareRecord> CareRecords => Set<CareRecord>();
    public DbSet<HealthRecord> HealthRecords => Set<HealthRecord>();
    public DbSet<HarvestRecord> Harvests => Set<HarvestRecord>();
    public DbSet<DiagnosisRecord> Diagnoses => Set<DiagnosisRecord>();
    public DbSet<AppNotification> Notifications => Set<AppNotification>();
    public DbSet<PushSubscription> PushSubscriptions => Set<PushSubscription>();
    public DbSet<KnowledgeEntry> KnowledgeEntries => Set<KnowledgeEntry>();
    public DbSet<CalendarEntry> CalendarEntries => Set<CalendarEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<CatalogPlant>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<PushSubscription>().HasIndex(x => x.Endpoint).IsUnique();
        builder.Entity<Plant>().HasOne(x => x.Catalog).WithMany().HasForeignKey(x => x.CatalogPlantId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Plant>().HasMany(x => x.CareRecords).WithOne().HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Plant>().HasMany(x => x.HealthRecords).WithOne().HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Plant>().HasMany(x => x.Harvests).WithOne().HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Plant>().HasMany(x => x.Diagnoses).WithOne().HasForeignKey(x => x.PlantId).OnDelete(DeleteBehavior.Cascade);
    }
}
