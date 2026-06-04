using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.ElectrofluidModels
{
    public enum SignalOutputChannelEnum
    {
        [Description ("CH1")]
        Channel1=1,
        [Description("CH2")]
        Channel2 =2,
    }
}
