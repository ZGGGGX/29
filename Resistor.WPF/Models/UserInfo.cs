using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Models
{
    public class UserInfo
    {
        // 添加主键属性
        public int Id { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public bool IsActive { get; set; } = true;
    }
    // 用户角色枚举
    public enum UserRole
    {
        User,       // 普通用户
        Admin       // 管理员
    }
    public class RegisterResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
    // 新增的结果类和事件参数
    public class LoginResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public UserInfo User { get; set; }
    }
}
