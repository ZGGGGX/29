using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services.UserMode
{
    public class UserModeChangedEvent : PubSubEvent<UserModeChangedEventArgs>
    {
    }

    public class UserModeChangedEventArgs
    {
        public UserMode OldMode { get; set; }
        public UserMode NewMode { get; set; }
    }
}
