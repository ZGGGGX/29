
using CEPCSYS.SharedKernel.DTOs.Machine;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class HardwareStateUpdateEvent : PubSubEvent<ConnectStatusChangedEventArgs>
    {
    }
    public class ConnectStatusChangedEventArgs : EventArgs
        {
        public string HardwareId {  get; set; }
        public bool IsConnected {  get; set; }

       
        public ConnectStatusChangedEventArgs(string id,bool isConnected)
        {
            HardwareId= id;
            IsConnected = isConnected;
         
        }
    }
}
