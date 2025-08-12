using Microsoft.EntityFrameworkCore;
using TimescaleApp.Models;

namespace TimescaleApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<ValueRecord> Values { get; set; }
    public DbSet<Result> Results { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Result>()
            .HasMany(r => r.Values)
            .WithOne(v => v.Result)
            .HasForeignKey(v => v.ResultId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
