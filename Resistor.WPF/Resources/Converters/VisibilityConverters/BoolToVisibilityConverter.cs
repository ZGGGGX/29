using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.VisibilityConverters
{


    /// <summary>
    /// 布尔值与Visibility的转换器
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// 将布尔值转换为Visibility
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                // 处理参数
                var param = parameter?.ToString()?.ToLower();

                // 反转逻辑
                if (param == "inverse" || param == "inverted")
                {
                    return boolValue ? Visibility.Collapsed : Visibility.Visible;
                }

                // 使用Hidden代替Collapsed
                if (param == "hidden")
                {
                    return boolValue ? Visibility.Visible : Visibility.Hidden;
                }

                // 反转并使用Hidden
                if (param == "inversehidden" || param == "invertedhidden")
                {
                    return boolValue ? Visibility.Hidden : Visibility.Visible;
                }

                // 默认行为
                return boolValue ? Visibility.Visible : Visibility.Collapsed;
            }

            // 非布尔值处理
            return parameter?.ToString()?.ToLower() == "hidden"
                ? Visibility.
Hidden
                : Visibility.Collapsed;
        }

        /// <summary>
        /// 将Visibility转换回布尔值
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                // 处理参数
                var param = parameter?.ToString()?.ToLower();

                // 反转逻辑
                if (param == "inverse" || param == "inverted")
                {
                    return visibility != Visibility.Visible;
                }

                // 默认行为
                return visibility == Visibility.Visible;
            }

            return false;
        }
    }
}
