using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class ConnectProgressUIEvent:PubSubEvent<ProgressInfo>
    {
    }
    public class ProgressInfo
    {
        public int Current {  get; set; }
        public int Total { get; set; }
    }
}
