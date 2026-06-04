using Resistor.WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Evnets
{
    public class UserLoggedInEventArgs : EventArgs
    {
        public UserInfo User { get; }

        public UserLoggedInEventArgs(UserInfo user)
        {
            User = user;
        }
    }
}
