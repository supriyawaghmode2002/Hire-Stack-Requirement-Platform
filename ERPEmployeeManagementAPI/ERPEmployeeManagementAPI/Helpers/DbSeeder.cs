using ERPEmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ERPEmployeeAPI.Data
{
    public class DbSeeder
    {
        public static async Task SeedHRAsync(ErpEmployeeDbContext context)
        {

            if (await context.Users.AnyAsync(u => u.Role == "HR"))
                return;

            var hrUser = new User
            {
                FullName = "HR Manager",
                Email = "moncreasthr12@gmail.com",
                PasswordHash = HashPassword("123456"),
                MobileNumber = "9999999999",
                Address = "Company Office",
                Role = "HR",
                IsEmployee = true,
                JoinedOn = DateTime.Now
            };

            context.Users.Add(hrUser);
            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}

