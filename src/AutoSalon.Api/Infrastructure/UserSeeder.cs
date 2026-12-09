using AutoSalon.Api.Security;
using AutoSalon.Data;
using AutoSalon.Data.Entities;

namespace AutoSalon.Api.Infrastructure;

/// <summary>
/// Демонстрационные учётные записи: менеджер и клиент, связанный с первой карточкой клиента.
/// </summary>
public static class UserSeeder
{
    public static void Seed(AutoSalonDbContext db, IPasswordHasher hasher)
    {
        if (db.Users.Any())
            return;
        db.Users.Add(new User { Email = "manager@autosalon.by", PasswordHash = hasher.Hash("Manager123!"), Role = UserRole.Manager });
        var client = db.Clients.OrderBy(c => c.Id).First();
        db.Users.Add(new User { Email = "alexandrov@mail.by", PasswordHash = hasher.Hash("Client123!"), Role = UserRole.Client, ClientId = client.Id });
        db.SaveChanges();
    }
}
