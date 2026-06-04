using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class ExceptionMessageEvent : PubSubEvent<ExMsgEventArgs>
    {
    }
    public class ExMsgEventArgs
    {
        public string Source { get; set; }
        public string ExMessage { get; set; }
        //public Exception ex { get; set; }
        public ExMsgEventArgs(string source, string msg/* Exception exp*/)
        {
            Source = source;
            ExMessage = msg;
            //ex = exp;
        }

    }
}
