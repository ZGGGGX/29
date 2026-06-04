using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class ModuleLoadedEventArgs : EventArgs
    {
        public string ModuleName { get; set; }
        public bool IsSuccessful { get; set; }
        public Exception Error { get; set; }
    }

    public class ModuleLoadedEvent : PubSubEvent<ModuleLoadedEventArgs>
    {
    }
}
