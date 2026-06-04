using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services
{
    using Resistor.WPF.ViewModels.Visions.Cameras;
    using Prism.Commands;
    using Prism.Services.Dialogs;
    using System.ComponentModel;
    using System.Windows.Input;

    public class SettingDialogService
    {
        private readonly IDialogService _dialogService;

        

        public SettingDialogService(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        // 通用的设置命令创建方法
        public ICommand CreateIntergerSettingCommand(
            string title,
            string description,
            Func<int> getCurrentValue,
            int minValue,
            int maxValue,
            string unit,
            Action<int> onConfirm)
        {
            return new DelegateCommand(() =>
            {
                // 根据类型选择对话框名称
                string dialogName = GetDialogName(typeof(int));

                var currentValue = getCurrentValue?.Invoke() ?? 0;
                // 使用强类型数据对象
                var data = new IntSettingDialogData
                {
                    Title= title,
                    Description= description,
                    Value= currentValue,
                    MinValue= minValue,
                    MaxValue= maxValue,
                    Unit=unit
                };

                var parameters = new DialogParameters();
                parameters.Add("Data", data);
                // 显示对话框
                _dialogService.ShowDialog("IntSettingDialog", parameters, result =>
                {
                    if (result.Result == ButtonResult.OK)
                    {
                        var newValue = result.Parameters.GetValue<int>("ResultValue");
                        onConfirm?.Invoke(newValue);

                    }
                });
            });
        }


        public ICommand CreateFloatSettingCommand(
                 string title,
                 string description,
                 Func<float> getCurrentValue,
                 float minValue,
                 float maxValue,
                 string unit,
                 Action<float> onConfirm)
        {
            return new DelegateCommand(() =>
            {

                // 根据类型选择对话框名称
                string dialogName = GetDialogName(typeof(float));

                // 在执行时获取最新值
                var currentValue = getCurrentValue?.Invoke() ?? 0f;
                // Prism 对话框参数
                var data = new FloatSettingDialogData
                {
                    Title = title,
                    Description = description,
                    Value = currentValue,
                    MinValue = minValue,
                    MaxValue = maxValue,
                    Unit = unit
                };

                var parameters = new DialogParameters();
                parameters.Add("Data", data);


                // 显示对话框
                _dialogService.ShowDialog(dialogName, parameters, result =>
                {
                    if (result.Result == ButtonResult.OK)
                    {
                        var newValue = result.Parameters.GetValue<float>("ResultValue");
                        onConfirm?.Invoke(newValue);

                    }
                });
            });
        }


        private string GetDialogName(Type type)
        {
            return type.Name switch
            {
                "Int32" => "IntSettingDialog",
                "Int16" => "IntSettingDialog",
                "Double" => "DoubleSettingDialog",
                "Single" => "FloatSettingDialog",  // 如果你注册了 float 类型
                
                _ => throw new NotSupportedException($"不支持的类型: {type.Name}")
            };
        }

        //光源
        public ICommand CreateLightSettingCommand(Func<int> currentVal, Action<int> onConfirm)
        {
            return CreateIntergerSettingCommand(
                "设置光强",
                "调整光源光强 ",
                currentVal,
                0,
                100,
                "",
                onConfirm
                );
        }

        #region 曝光增益
        public ICommand CreateGainSettingCommand(Func<float> currentGain, Action<float> onConfirm)
        {
            return CreateFloatSettingCommand(
                "设置增益",
                "调整相机增益值 (dB)",
                currentGain,
                0,
                23.9f,
                "dB",
                onConfirm);
        }

        public ICommand CreateExposureSettingCommand(Func<float> currentExposure, Action<float> onConfirm)
        {
            return CreateFloatSettingCommand(
                "设置曝光",
                "调整相机曝光时间",
                currentExposure,
                0,
                100000,
                "ms",
                onConfirm);
        }
        #endregion
    }


}
