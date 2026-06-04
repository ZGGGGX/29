using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Resistor.WPF.Resources.Extensions
{
    public class ToggleButtonExtensions : DependencyObject
    {
        // 附加属性：选中时显示的文本
        public static readonly DependencyProperty CheckedTextProperty =
            DependencyProperty.RegisterAttached("CheckedText",
                typeof(string),
                typeof(ToggleButtonExtensions),
                new PropertyMetadata("开"));

        public static string GetCheckedText(ToggleButton button)
            => (string)button.GetValue(CheckedTextProperty);

        public static void SetCheckedText(ToggleButton button, string value)
            => button.SetValue(CheckedTextProperty, value);

        // 附加属性：未选中时显示的文本
        public static readonly DependencyProperty UncheckedTextProperty =
            DependencyProperty.RegisterAttached("UncheckedText",
                typeof(string),
                typeof(ToggleButtonExtensions),
                new PropertyMetadata("关"));

        public static string GetUncheckedText(ToggleButton button)
            => (string)button.GetValue(UncheckedTextProperty);

        public static void SetUncheckedText(ToggleButton button, string value)
            => button.SetValue(UncheckedTextProperty, value);
    }
}
