using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum PMOperateModeEnum
    {
        [Description("离线")]
        离线 = -1,
        [Description("正常回抽模式")]
        正常模式 = 0,
        [Description("正压冲洗模式")]
        正压冲洗模式 = 1,
        [Description("负压冲洗模式")]
        负压冲洗模式 = 2,
    }
}
