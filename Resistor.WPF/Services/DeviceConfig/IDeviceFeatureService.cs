using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services.DeviceConfig
{
    // 设备特性服务接口
    public interface IDeviceFeatureService
    {
        // 查询控件状态
        bool IsVisible(string featureName);
        bool IsEnabled(string featureName);

        // 当前设备类型
        string CurrentMachineType { get; }
    }

}
