using Resistor.WPF.Evnets;
using Resistor.WPF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private UserRole _currentRole = UserRole.User;
        private UserInfo _currentUser;
        private readonly AppDbContext _dbContext;

        public bool IsLoggedIn => CurrentRole == UserRole.Admin;
        public UserRole CurrentRole => _currentRole;
        public UserInfo CurrentUser => _currentUser;

        public event EventHandler<UserRoleChangedEventArgs> RoleChanged;

        public AuthenticationService()
        {
            _dbContext = new AppDbContext();

            // 确保数据库创建
            _dbContext.Database.EnsureCreated();
        }

        public async Task<LoginResult> LoginAsync(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    return new LoginResult { Success = false, Message = "用户名和密码不能为空" };
                }

                var hashedPassword = HashPassword(password);

                // 从数据库查询用户
                var user = await _dbContext.Users
                    .FirstOrDefaultAsync(u =>
                        u.Username == username &&
                        u.Password == hashedPassword &&
                        u.IsActive);

                if (user != null)
                {
                    // 更新最后登录时间
                    user.LastLoginTime = DateTime.Now;
                    await _dbContext.SaveChangesAsync();

                    _currentUser = user;
                    _currentRole = user.Role;

                    RoleChanged?.Invoke(this, new UserRoleChangedEventArgs(user.Role));

                    return new LoginResult { Success = true, Message = "登录成功", User = user };
                }

                return new LoginResult { Success = false, Message = "用户名或密码错误" };
            }
            catch (Exception ex)
            {
                return new LoginResult { Success = false, Message = $"登录失败: {ex.Message}" };
            }
        }

        public async Task<RegisterResult> RegisterAdminAsync(string username, string password, string confirmPassword)
        {
            try
            {
                // 验证输入
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    return new RegisterResult { Success = false, Message = "用户名和密码不能为空" };
                }

                if (password != confirmPassword)
                {
                    return new RegisterResult { Success = false, Message = "两次输入的密码不一致" };
                }

                if (username.Length < 3)
                {
                    return new RegisterResult { Success = false, Message = "用户名至少3个字符" };
                }

                if (password.Length < 6)
                {
                    return new RegisterResult { Success = false, Message = "密码至少6个字符" };
                }

                // 检查用户名是否已存在
                var existingUser = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.Username == username);

                if (existingUser != null)
                {
                    return new RegisterResult { Success = false, Message = "用户名已存在" };
                }

                // 创建管理员用户
                var adminUser = new UserInfo
                {
                    Username = username,
                    Password = HashPassword(password),
                    DisplayName = "系统管理员",
                    Role = UserRole.Admin,
                    CreatedTime = DateTime.Now,
                    IsActive = true
                };

                _dbContext.Users.Add(adminUser);
                await _dbContext.SaveChangesAsync();

                return new RegisterResult { Success = true, Message = "管理员账号注册成功" };
            }
            catch (Exception ex)
            {
                return new RegisterResult { Success = false, Message = $"注册失败: {ex.Message}" };
            }
        }

        public async Task<bool> HasAdminAccount()
        {
            return await _dbContext.Users
                .AnyAsync(u => u.Role == UserRole.Admin && u.IsActive);
        }

        public void Logout()
        {
            _currentUser = null;
            _currentRole = UserRole.User;
            RoleChanged?.Invoke(this, new UserRoleChangedEventArgs(UserRole.User));
        }

        public void SwitchToUserMode()
        {
            _currentRole = UserRole.User;
            RoleChanged?.Invoke(this, new UserRoleChangedEventArgs(UserRole.User));
        }

        public bool CanAccessAdmin()
        {
            return IsLoggedIn && _currentRole == UserRole.Admin;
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

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
