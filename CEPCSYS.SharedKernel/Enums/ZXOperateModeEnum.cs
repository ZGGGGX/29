using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum ZXOperateModeEnum
    {
        [Description("离线")]
        离线 = -1,
        [Description("正常模式")]
        正常模式 = 0,
        [Description("回抽模式")]
        回抽模式 = 1,


    }
}
