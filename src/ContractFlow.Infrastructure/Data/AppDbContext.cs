using ContractFlow.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContractFlow.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Document> Documents => Set<Document>();
    public DbSet<AuditLogEntry> AuditLogs => Set<AuditLogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Document>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(500);
            e.Property(x => x.FileName).HasMaxLength(500);
            e.Property(x => x.BlobPath).HasMaxLength(1000);
            e.Property(x => x.ContentType).HasMaxLength(200);
            e.Property(x => x.RiskLevel).HasMaxLength(50);
            e.HasOne(x => x.ParentDocument)
                .WithMany(x => x.Versions)
                .HasForeignKey(x => x.ParentDocumentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditLogEntry>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Action).HasMaxLength(100);
            e.Property(x => x.UserId).HasMaxLength(450);
            e.HasOne(x => x.Document)
                .WithMany(x => x.AuditLogs)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
