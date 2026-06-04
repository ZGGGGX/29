using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.PiezoValveModels
{
    public class APJ1500Command
    {
        public const string 喷嘴校准 = "ADJUST?\r\n";
        public const string 喷嘴校准开始 = "ADJUST:START\r\n";
        public const string 喷嘴校准结束 = "ADJUST:OVER\r\n";
        public const string 加热块关闭 = "HEATER:1:OFF\r\n";
        public const string 加热块开启 = "HEATER:1:ON\r\n";
        public const string 加热桶关闭 = "HEATER:2:OFF\r\n";
        public const string 加热桶开启 = "HEATER:2:ON\r\n";
        public const string 确认执行 = "KEY:ENTER\r\n";
        public const string 退出 = "KEY:ESCAPE\r\n";
        public const string 查询当前喷嘴加热块实际温度 = "TEMP?\r\n";
        public const string 设置加热块新的目标加热值 = "TEMP:";
        public const string 显示当前加热桶实际温度 = "TEMP2?\r\n";
        public const string 设置加热桶新的目标值 = "TEMP2:";
        public const string 查询正常模式触发点胶参数 = "TRIGGER:SET?\r\n";
        public const string 修改正常模式点胶周期参数 = "TRIGGER:SET:";
        public const string 设置隐藏模式点胶周期参数 = "TRIGGER:SET2:\r\n";
        public const string 查询错误代码 = "ERROR?\r\n";
        public const string 显示加热块温度补偿值 = "TEMP:COMPENSTE?\r\n";
        public const string 设置加热块温度补偿值 = "TEMP:COMPENSTE:";
        public const string 显示加热桶的温度补偿值 = "TEMP2:COMPENSTE?\r\n";
        public const string 设置加热桶温度补偿值温度值 = "TEMP2:COMPENSTE:";
        public const string 查询阀点数 = "VALVE:NUMBER\r\n";
        public const string 查询控制器的点数 = "CONTROLLER:NUMBER\r\n";
    }
    public class APJ1500Error
    {
        public const string Normal = "OK";
        public const string ERR1 = "压电阀未连接或阀线断";
        public const string ERR2 = "热电偶输入没有插好或者断开，请检查热电偶输入";
        public const string ERR4 = "温度报警，当前温度与设定温度的差大于±5℃，控制器会自动控制温度达到±1℃之内，请等温度稳定后再点胶。";
        public const string 触发后阀无动作 = "1．Cycle 模式时，计数大于设定次数时，触发无效，请对计数进行清零；2．进入菜单时，触发无效，请退出菜单回到主屏幕下再触发；3．若按键触发有效而信号触发无效，请检查触发输入连接并确保触发信号脉冲宽度大于 0.1ms。";
    }
}
