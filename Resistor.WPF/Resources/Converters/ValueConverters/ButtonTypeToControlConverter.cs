using Resistor.WPF.Resources.Extensions;
using Resistor.WPF.ViewModels.Visions.Cameras.Help;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    public class ButtonTypeToControlConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CameraCommandViewModel command)
            {
                FrameworkElement control = command.ButtonType switch
                {
                    ButtonType.RadioButton => CreateRadioButton(command),
                    ButtonType.ToggleButton => CreateToggleButton(command),

                    ButtonType.PushButton => CreateButton(command),
                    _ => CreateButton(command) // 默认按钮
                };

                return control;
            }

            return new Button();
        }

        private FrameworkElement CreateToggleButton(CameraCommandViewModel command)
        {
            var toggleButton = new ToggleButton
            {
                Content = command.Name,
                Style = command.ButtonStyle,
                Width = command.Width,
                Height = command.Height,
                IsChecked = command.IsChecked,
                ToolTip = command.ToolTip
            };

            // 通用绑定
            toggleButton.SetBinding(UIElement.VisibilityProperty, new Binding("IsVisible")
            {
                Source = command,
                Converter = new BooleanToVisibilityConverter()
            });
            toggleButton.SetBinding(UIElement.IsEnabledProperty,
                new Binding("IsEnabled") { Source = command });

            // 命令绑定
            if (command.Command != null)
            {
                toggleButton.SetBinding(ToggleButton.CommandProperty,
                    new Binding("Command") { Source = command });
            }

            // 双向绑定 IsChecked
            toggleButton.SetBinding(ToggleButton.IsCheckedProperty,
                new Binding("IsChecked")
                {
                    Source = command,
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                });

            // 🔥 使用 Tag 传递状态文本（附加属性方式）
            if (command.Tag is Tuple<string, string> texts)
            {
                // 确保 ToggleButtonExtensions 类存在
                ToggleButtonExtensions.SetCheckedText(toggleButton, texts.Item2);
                ToggleButtonExtensions.SetUncheckedText(toggleButton, texts.Item1);
            }
            // 🔥 或者使用字符串格式的 Tag
            else if (command.Tag is string tagText && tagText.Contains(","))
            {
                var parts = tagText.Split(',');
                if (parts.Length >= 2)
                {
                    ToggleButtonExtensions.SetUncheckedText(toggleButton, parts[0]);
                    ToggleButtonExtensions.SetCheckedText(toggleButton, parts[1]);
                }
            }


            return toggleButton;
        }

        private FrameworkElement CreateRadioButton(CameraCommandViewModel command)
        {
            var radioButton = new RadioButton
            {
                Content = command.Name,
                Style = command.ButtonStyle,
                Width = command.Width,
                Height = command.Height,
                IsChecked = command.IsChecked,
                GroupName = command.GroupName,
                ToolTip = command.ToolTip
            };

            // 通用绑定
            radioButton.SetBinding(UIElement.VisibilityProperty, new Binding("IsVisible")
            {
                Source = command,
                Converter = new BooleanToVisibilityConverter()
            });
            radioButton.SetBinding(UIElement.IsEnabledProperty,
                new Binding("IsEnabled") { Source = command });

            // 命令绑定
            if (command.Command != null)
            {
                radioButton.SetBinding(RadioButton.CommandProperty,
                    new Binding("Command") { Source = command });
            }

            // 双向绑定 IsChecked
            radioButton.SetBinding(RadioButton.IsCheckedProperty,
                new Binding("IsChecked")
                {
                    Source = command,
                    Mode = BindingMode.TwoWay
                });

            // 绑定 GroupName
            radioButton.SetBinding(RadioButton.GroupNameProperty,
                new Binding("GroupName") { Source = command });

            return radioButton;
        }

        private FrameworkElement CreateButton(CameraCommandViewModel command)
        {
            var button = new Button
            {
                Content = command.Name,
                Style = command.ButtonStyle,
                Width = command.Width,
                Height = command.Height,
                ToolTip = command.ToolTip
            };

            // 通用绑定
            button
.SetBinding(ContentControl.ContentProperty,
     new Binding("Name")
     {
         Source
= command,
         Mode
= BindingMode.TwoWay  // 单向绑定就够了
     });
            button.SetBinding(UIElement.VisibilityProperty, new Binding("IsVisible")
            {
                Source = command,
                Converter = new BooleanToVisibilityConverter()
            });
            button.SetBinding(UIElement.IsEnabledProperty,
                new Binding("IsEnabled") { Source = command });

            // 命令绑定
            if (command.Command != null)
            {
                button.SetBinding(Button.CommandProperty,
                    new Binding("Command") { Source = command });
            }

            return button;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
