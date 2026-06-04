using CEPCSYS.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services.DeviceConfig
{
    // 设备特性服务实现
    public class DeviceFeatureService : IDeviceFeatureService
    {
        private readonly string _machineType;
        private readonly Dictionary<string, FeatureState> _featureStates;

        public string CurrentMachineType => _machineType;

        public DeviceFeatureService(MachineCoreService coreService)
        {
            _machineType = coreService.GetMachineConfig().Type;

            // 集中定义所有特性在不同设备类型下的状态
            _featureStates = new Dictionary<string, FeatureState>
            {
                // 直写回抽开关、压电阀开关、 
                ["小曲面"] = new FeatureState 
                {
                    VisibleOn = new[] { "5X_S" },
                    EnabledOn = new[] { "5X_S" }
                },

                ["中曲面"] = new FeatureState
                {
                    VisibleOn = new[] { "5X_M" },
                    EnabledOn = new[] { "5X_M" }
                },

                // 压电阀模式特性
                ["压电阀模式"] = new FeatureState
                {
                    VisibleOn = new[] { "5X_S" },
                    EnabledOn = new[] { "5X_S" }
                },

                // CNC模式特性
                ["CNC模式"] = new FeatureState
                {
                    VisibleOn = new[] { "5X_S", "5X_原理机" },
                    EnabledOn = new[] { "5X_S", "5X_原理机" }
                },

                // 模式控制面板特性
                ["模式控制"] = new FeatureState
                {
                    VisibleOn = new[] { "5X_S", "5X_原理机" },
                    EnabledOn = new[] { "5X_S", "5X_原理机" } // 可见即可用
                },

                // 可以继续添加其他特性...
                ["高级参数"] = new FeatureState
                {
                    VisibleOn = new[] { "5X_S", "5X_M" },
                    EnabledOn = new[] { "5X_S" }
                },

                ["调试工具"] = new FeatureState
                {
                    VisibleOn = new[] { "5X_原理机" },
                    EnabledOn = new[] { "5X_原理机" }
                }
            };
        }

        public bool IsVisible(string featureName)
        {
            if (_featureStates.TryGetValue(featureName, out var state))
            {
                return state.VisibleOn.Contains(_machineType);
            }
            return true; // 默认可见
        }

        public bool IsEnabled(string featureName)
        {
            if (_featureStates.TryGetValue(featureName, out var state))
            {
                return state.EnabledOn.Contains(_machineType);
            }
            return true; // 默认启用
        }
    }

    // 特性状态定义
    public class FeatureState
    {
        public string[] VisibleOn { get; set; }
        public string[] EnabledOn { get; set; }
    }
}
