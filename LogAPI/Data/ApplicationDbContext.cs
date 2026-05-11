using LogAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogAPI.Data;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<SocietyLog> SocietyLogs => Set<SocietyLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SocietyLog>(entity =>
        {
            entity.ToTable("SocietyLogs");

            entity.HasKey(log => log.Id);

            entity.Property(log => log.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(log => log.EndPoint)
                .HasColumnType("nvarchar(2048)")
                .IsRequired();

            entity.Property(log => log.Request)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.Property(log => log.Response)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.Property(log => log.Ip)
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(log => log.IsActive)
                .HasColumnType("bit")
                .HasDefaultValue(true);

            entity.Property(log => log.IsDeleted)
                .HasColumnType("bit")
                .HasDefaultValue(false);

            entity.Property(log => log.CreatedDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(log => log.UpdateBy)
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100);

            entity.Property(log => log.UpdatedDate)
                .HasColumnName("updateddate")
                .HasColumnType("datetime");

            entity.Property(log => log.HttpBurp)
                .HasColumnType("nvarchar(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(log => log.Method)
                .HasColumnType("nvarchar(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.HasQueryFilter(log => !log.IsDeleted);
        });
    }
}
