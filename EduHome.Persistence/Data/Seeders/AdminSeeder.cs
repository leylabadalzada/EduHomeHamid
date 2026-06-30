using EduHome.Enums;
using EduHome.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EduHome.Data.Seeders
{
    public static class AdminSeeder
    {
        public static void SeedAdmin(this ModelBuilder builder)
        {
            var role = new IdentityRole { Name = Role.admin.ToString() };
            builder.Entity<IdentityRole>().HasData(role);

            var admin = new Admin
            {
                Id = Guid.NewGuid().ToString(),
                Description = "Full Access!",
                Email = "admin@gmail.com",
                Firstname = "Admin",
                Lastname = "Admin",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                NormalizedUserName = "ADMIN123",
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow,
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                UserName = "admin123"
            };
            var result = new PasswordHasher<Admin>();
            admin.PasswordHash = result.HashPassword(admin, "Admin123@");
            builder.Entity<Admin>().HasData(admin);
        }
    }
}
