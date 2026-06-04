using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Events
{
    public class StationHaedChangedEvent : PubSubEvent<List<int>>
    {
    }
}
