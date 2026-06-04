using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.AerosolModels
{
    public enum AerosolGasEnum
    {
        [Description("空气")]
        Air = 0,
        [Description("氧气")]
        O2 = 9,
        [Description("氦气")]
        He = 7
    }
}
