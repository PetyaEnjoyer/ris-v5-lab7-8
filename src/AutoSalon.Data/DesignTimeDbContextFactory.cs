using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AutoSalon.Data;

/// <summary>
/// Нужна утилите dotnet ef, чтобы создать контекст при добавлении миграций.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AutoSalonDbContext>
{
    public AutoSalonDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AutoSalonDbContext>().UseSqlite("Data Source=autosalon.db").Options);
}
