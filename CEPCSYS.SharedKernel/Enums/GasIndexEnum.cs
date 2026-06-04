using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum GasIndexEnum
    {
        [Description("离线")]
        Gas0 = 0,
        [Description("气路1")]
        Gas1 = 1,
        [Description("气路2")]
        Gas2 = 2,
        [Description("气路3")]
        Gas3 = 3,
        [Description("气路4")]
        Gas4 = 4,
    }
}
