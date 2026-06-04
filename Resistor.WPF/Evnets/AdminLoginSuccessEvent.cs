using Resistor.WPF.Models;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Evnets
{
    public class AdminLoginSuccessEvent : PubSubEvent<UserInfo>
    {
    }
}
