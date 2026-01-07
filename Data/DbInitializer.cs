using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovie.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(CMSDbContext db)
        {
            await db.Database.MigrateAsync();

            if (await db.Users.AnyAsync()) return;

            db.Users.AddRange(
                new User
                {
                    FullName = "Alice Customer",
                    Email = "customer@test.com",
                    Password = "pass",
                    Role = "Customer",
                    Tenant = "natwest"
                },
                new User
                {
                    FullName = "Harry HelpDesk",
                    Email = "agent@test.com",
                    Password = "pass",
                    Role = "HelpDeskAgent",
                    Tenant = "natwest"
                },
                new User
                {
                    FullName = "Sam Support",
                    Email = "support@test.com",
                    Password = "pass",
                    Role = "Support",
                    Tenant = "natwest"
                }
            );

            await db.SaveChangesAsync();
        }
    }
}