using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    public class NavigationEqualsConverter : IValueConverter
    {
        //ViewModel → View 的转换

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
           
           
            // 处理空值情况
            if (value == null || parameter == null) return false;

            // 比较当前选中的路径和菜单项路径
            // 比较 ViewModel 中的 SelectedMenuItem 和 RadioButton 的 ConverterParameter
            return value.ToString() == parameter.ToString();
        }

        // // View → ViewModel 的转换 (双向绑定时需要)
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 当用户点击 RadioButton 时调用
            // 如果被选中，返回对应的导航路径
            // 当用户选择菜单项时调用
            if (value is bool isChecked && isChecked)
            {
                return parameter?.ToString();
            }
            return Binding.DoNothing; // 保持原值不变
        }
    }
}
