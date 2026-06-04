using Resistor.WPF.Models;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services
{
    public class AppDbContext : DbContext
    {
        public DbSet<UserInfo> Users { get; set; }

        // 数据库文件路径
        private string DbPath => Path.Combine(Directory.GetCurrentDirectory(), "Data", "users.db");

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 确保数据目录存在
            var dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            if (!Directory.Exists(dataDirectory))
            {
                Directory
.CreateDirectory(dataDirectory);
            }

            optionsBuilder
.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 设置唯一约束
            modelBuilder
        .Entity<UserInfo>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // 种子数据 - 必须指定明确的 Id 值
            modelBuilder
        .Entity<UserInfo>().HasData(
                new UserInfo
                {
                    Id
        = 1,  // 明确指定 Id 值
                    Username
        = "admin",
                    Password
        = HashPassword("admin123"),
                    DisplayName
        = "系统管理员",
                    Role
        = UserRole.Admin,
                    CreatedTime
        = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Local), // 使用固定时间
                    IsActive
        = true
                }
            );
        }
        private static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
