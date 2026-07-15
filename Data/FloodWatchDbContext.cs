using FloodWatch_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace FloodWatch_Backend.Data;

public class FloodWatchDbContext : DbContext
{
    public FloodWatchDbContext(DbContextOptions<FloodWatchDbContext> options)
        : base(options)
    {
    }

    public DbSet<FloodReport> FloodReports => Set<FloodReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FloodReport>(entity =>
        {
            entity.HasKey(report => report.Id);
            entity.Property(report => report.Description).HasMaxLength(500);
            entity.Property(report => report.ImageUrl).HasMaxLength(500);
            entity.Property(report => report.Severity).HasConversion<string>();
        });

        base.OnModelCreating(modelBuilder);
    }
}
