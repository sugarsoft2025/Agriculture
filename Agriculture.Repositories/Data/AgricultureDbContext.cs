using Microsoft.EntityFrameworkCore;
using Agriculture.Repositories.Models;

namespace Agriculture.Repositories.Data;

public class AgricultureDbContext : DbContext
{
    public AgricultureDbContext(DbContextOptions<AgricultureDbContext> options) : base(options)
    {
    }

    public DbSet<CropType> CropTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CropType>(entity =>
        {
            entity.ToTable("CropTypes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            entity.HasIndex(e => e.Name);
        });
    }
}
