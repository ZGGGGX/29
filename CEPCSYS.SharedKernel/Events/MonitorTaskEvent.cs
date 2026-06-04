using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class MonitorTaskEvent:PubSubEvent<MonitorTaskEventArgs>
    {
    }
    public class MonitorTaskEventArgs
    {
        public string HardwareId { get; set; }
        public MonitorTaskEventArgs(string HardwareId)
        {
            this.HardwareId = HardwareId;
        }
    }
}
