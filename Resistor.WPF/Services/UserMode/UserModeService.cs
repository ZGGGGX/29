using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services.UserMode
{
    public class UserModeService : IUserModeService
    {
        private readonly IEventAggregator _eventAggregator;
        private UserMode _currentMode = UserMode.Normal;

        public UserModeService(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
        }

        public UserMode CurrentMode => _currentMode;

        public bool IsFunctionVisible(string functionName)
        {
            // 从配置获取可见性
            return GetConfig(functionName).IsVisible;
        }

        public bool IsFunctionEnabled(string functionName)
        {
            // 从配置获取启用状态
            return GetConfig(functionName).IsEnabled;
        }

        public void SwitchToNormal()
        {
            if (_currentMode != UserMode.Normal)
            {
                var oldMode = _currentMode;
                _currentMode = UserMode.Normal;

                // 发布事件，不需要自己维护事件列表
                _eventAggregator.GetEvent<UserModeChangedEvent>().Publish(
                    new UserModeChangedEventArgs
                    {
                        OldMode = oldMode,
                        NewMode = _currentMode
                    });
            }
        }

        public void SwitchToMaster()
        {
            if (_currentMode != UserMode.Master)
            {
                var oldMode = _currentMode;
                _currentMode = UserMode.Master;

                _eventAggregator.GetEvent<UserModeChangedEvent>().Publish(
                    new UserModeChangedEventArgs
                    {
                        OldMode = oldMode,
                        NewMode = _currentMode
                    });
            }
        }

        private FunctionState GetConfig(string functionName)
        {
            // 你的配置逻辑
            var configs = new Dictionary<string, FunctionModeConfig>
            {
                ["上升沿时间"] = new FunctionModeConfig
                {
                    Normal = new FunctionState { IsVisible = true, IsEnabled = true },
                    Master = new FunctionState { IsVisible = false, IsEnabled = true }
                },
                ["上持续时间"] = new FunctionModeConfig
                {
                    Normal = new FunctionState { IsVisible = true, IsEnabled = false },
                    Master = new FunctionState { IsVisible = true, IsEnabled = true }
                }
            };

            if (configs.TryGetValue(functionName, out var config))
            {
                return _currentMode == UserMode.Master ? config.Master : config.Normal;
            }
            return new FunctionState { IsVisible = true, IsEnabled = true };
        }
        

    }

    // 用户模式枚举
    public enum UserMode
    {
        Normal,  // 普通模式
        Master   // 大师模式
    }

    // 功能状态定义
    public class FunctionState
    {
        public bool IsVisible { get; set; }
        public bool IsEnabled { get; set; }
    }

    // 单个功能的模式配置
    public class FunctionModeConfig
    {
        public FunctionState Normal { get; set; }
        public FunctionState Master { get; set; }
    }

}
