using Microsoft.EntityFrameworkCore;

namespace TaskManagementSystem.Database.AppDbContextModels;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TblUser> Users => Set<TblUser>();
    public DbSet<TblTask> Tasks => Set<TblTask>();
    public DbSet<TblNotification> Notifications => Set<TblNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.ToTable("TblUser");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Email).IsRequired().HasMaxLength(150);
            entity.Property(x => x.DeviceToken).HasMaxLength(500);
        });

        modelBuilder.Entity<TblTask>(entity =>
        {
            entity.ToTable("TblTask");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<TblNotification>(entity =>
        {
            entity.ToTable("TblNotification");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Body).IsRequired().HasMaxLength(1000);
        });
    }
}
