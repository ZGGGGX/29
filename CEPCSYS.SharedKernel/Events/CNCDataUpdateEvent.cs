using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class CNCDataUpdateEvent : PubSubEvent
    {
    }
    public class CNCModeUpdateEvent : PubSubEvent<string>
    {
    }
}
