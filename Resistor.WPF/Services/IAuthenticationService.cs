using Resistor.WPF.Evnets;
using Resistor.WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services
{
    public interface IAuthenticationService
    {
        // 当前登录状态
        bool IsLoggedIn { get; }

        // 当前用户角色
        UserRole CurrentRole { get; }

        // 角色变化事件（用于通知UI更新）
        event EventHandler<UserRoleChangedEventArgs> RoleChanged;

        // 登录方法
        Task<LoginResult> LoginAsync(string username, string password);

        // 登出方法
        void Logout();

        // 切换到普通用户模式
        void SwitchToUserMode();

        // 检查是否可以访问管理员功能（新增方法）
        bool CanAccessAdmin();


        Task<RegisterResult> RegisterAdminAsync(string username, string password, string confirmPassword);
        Task<bool> HasAdminAccount();
    }
}
