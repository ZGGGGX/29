using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum CuringOperateModeEnum
    {
        [Description("离线")]
        离线 = -1,
        [Description("正常启动模式")]
        正常模式 = 0,
        [Description("手动测试模式")]
        正压冲洗模式 = 1,
        [Description("自动关闭模式")]
        负压冲洗模式 = 2,
    }
}
