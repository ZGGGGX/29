using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    [ValueConversion(typeof(object), typeof(object))]
    public class SmartTypeConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {


            // 第一个绑定值是主数据
            var value = values.Length > 0 ? values[0] : null;

            // 第二个绑定值可指定转换模式（可选）
            var mode = values.Length > 1 ? values[1]?.ToString() : null;

            return ConvertValue(value, mode);
        }

        private object ConvertValue(object value, string mode)
        {
            if (value == null) return DependencyProperty.UnsetValue;

            // 模式强制指定
            switch (mode?.ToLower())
            {
                case "color": return ConvertToColor((bool)value);
                case "text": return value.ToString();
                case "enum": return GetEnumDescription(value);
            }

            // 自动类型判断
            return value switch
            {
                bool b => ConvertToColor(b),
                Enum e => GetEnumDescription(e),
                int or float or double or string => value, // 基本类型直接显示
                _ => value.ToString() // 默认转为字符串
            };
        }

        // bool → 颜色转换
        private Brush ConvertToColor(bool value) => value ? Brushes.Green : Brushes.Red;

        // 枚举 → 描述文本
        private string GetEnumDescription(object enumValue)
        {
            if (enumValue is not Enum e) return enumValue?.ToString();

            var field = e.GetType().GetField(e.ToString());
            return field?.GetCustomAttribute<DescriptionAttribute>()?.Description
                   ?? e.ToString();
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
