using AutoSalon.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSalon.Data;

/// <summary>
/// Контекст базы данных автосалона (Code First).
/// Часть настроек задана атрибутами в сущностях, остальное — Fluent API в OnModelCreating.
/// </summary>
public class AutoSalonDbContext(DbContextOptions<AutoSalonDbContext> options) : DbContext(options)
{
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<CarModel> CarModels => Set<CarModel>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<Warranty> Warranties => Set<Warranty>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>(b =>
        {
            b.HasIndex(x => x.Name).IsUnique();
            // Удаление марки удаляет все её модели (каскад)
            b.HasMany(x => x.Models)
             .WithOne(m => m.Brand)
             .HasForeignKey(m => m.BrandId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CarModel>(m =>
        {
            m.ToTable("CarModels");
            m.Property(x => x.BodyType).HasConversion<string>().HasMaxLength(20);
            m.HasIndex(x => new { x.BrandId, x.Name, x.Year }).IsUnique();
            m.ToTable(t => t.HasCheckConstraint("CK_CarModels_InStock", "InStock >= 0"));
            // Многие-ко-многим через автоматически создаваемую таблицу CarModelFeatures
            m.HasMany(x => x.Features)
             .WithMany(f => f.Models)
             .UsingEntity(j => j.ToTable("CarModelFeatures"));
        });

        modelBuilder.Entity<Client>(c =>
        {
            c.HasIndex(x => x.Phone).IsUnique();
        });

        modelBuilder.Entity<Sale>(s =>
        {
            s.Property(x => x.Price).HasColumnType("decimal(12,2)");
            s.Property(x => x.Payment).HasConversion<string>().HasMaxLength(10);
            s.HasIndex(x => x.Vin).IsUnique();
            // Модель и клиента с продажами удалить нельзя — история продаж должна сохраниться
            s.HasOne(x => x.CarModel).WithMany(m => m.Sales).HasForeignKey(x => x.CarModelId).OnDelete(DeleteBehavior.Restrict);
            s.HasOne(x => x.Client).WithMany(c => c.Purchases).HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
            // Один-к-одному: талон удаляется вместе с продажей
            s.HasOne(x => x.Warranty).WithOne(w => w.Sale).HasForeignKey<Warranty>(w => w.SaleId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Warranty>().HasIndex(w => w.Number).IsUnique();

        modelBuilder.Entity<User>(u =>
        {
            u.HasIndex(x => x.Email).IsUnique();
            u.Property(x => x.Role).HasConversion<string>().HasMaxLength(10);
            u.HasOne(x => x.Client).WithOne().HasForeignKey<User>(x => x.ClientId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
