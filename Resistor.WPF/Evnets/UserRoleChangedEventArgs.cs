using Resistor.WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Evnets
{
    // 角色变化事件参数
    public class UserRoleChangedEventArgs : EventArgs
    {
        public UserRole NewRole { get; }

        public UserRoleChangedEventArgs(UserRole newRole)
        {
            NewRole = newRole;
        }
    }
}
