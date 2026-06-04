using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    /// <summary>
    /// Slider 值转换器
    /// 处理 ViewModel 的泛型值与 Slider 的 double 值之间的转换
    /// </summary>
    public class SliderValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // ViewModel -> View (Slider): T 转 double
            if (value == null)
                return 0.0;

            try
            {
                return System.Convert.ToDouble(value);
            }
            catch
            {
                return 0.0;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // View (Slider) -> ViewModel: double 转 T
            if (value == null)
                return GetDefaultValue(targetType);

            try
            {
                double doubleValue = System.Convert.ToDouble(value);

                // 根据目标类型进行转换
                if (targetType == typeof(int))
                {
                    // 对整数类型进行四舍五入，确保是整数
                    return (int)Math.Round(doubleValue);
                }
                else if (targetType == typeof(float))
                {
                    return (float)doubleValue;
                }
                else if (targetType == typeof(double))
                {
                    return doubleValue;
                }
                else if (targetType == typeof(decimal))
                {
                    return (decimal)doubleValue;
                }
                else
                {
                    return doubleValue;
                }
            }
            catch
            {
                return GetDefaultValue(targetType);
            }
        }

        private object GetDefaultValue(Type targetType)
        {
            if (targetType == typeof(int))
                return 0;
            else if (targetType == typeof(double))
                return 0.0;
            else if (targetType == typeof(float))
                return 0f;
            else if (targetType == typeof(decimal))
                return 0m;
            else
                return 0.0;
        }
    }

    /// <summary>
    /// 显示格式化转换器（ViewModel -> View）
    /// 用于在界面上显示格式化的值
    /// </summary>
    public class DisplayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            if (value == null) return string.Empty;

            // 现在 value 肯定是正确的类型，因为 ViewModel 是具体类型
            return value switch
            {
                int intValue => intValue.ToString("0", culture),
                float floatValue => floatValue.ToString("F1", culture),
                double doubleValue => doubleValue.ToString("F2", culture),
                _
    => value.ToString()
            };
            if (value == null)
                return string.Empty;

            Type actualType = value.GetType();

            // 使用 Type 的比较，而不是 is 操作符（is 可能有问题）
            if (actualType == typeof(int) || actualType == typeof(Int32))
            {
                Console.WriteLine("处理为 int 类型");
                int intValue = System.Convert.ToInt32(value);
                return intValue.ToString("0", culture);
            }
            else if (actualType == typeof(double) || actualType == typeof(Double))
            {
                Console.WriteLine("处理为 double 类型");
                double doubleValue = System.Convert.ToDouble(value);
                return doubleValue.ToString("F2", culture);
            }
            else if (actualType == typeof(float) || actualType == typeof(Single))
            {
                Console.WriteLine("处理为 float 类型");
                float floatValue = System.Convert.ToSingle(value);
                return floatValue.ToString("F1", culture);
            }
            else if (actualType == typeof(decimal) || actualType == typeof(Decimal))
            {
                Console.WriteLine("处理为 decimal 类型");
                decimal decimalValue = System.Convert.ToDecimal(value);
                return decimalValue.ToString("F2", culture);
            }
            else
            {
                Console.WriteLine("处理为默认类型");
                return value.ToString();
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string stringValue = value as string;
            if (string.IsNullOrEmpty(stringValue))
            {
                return GetDefaultValue(targetType);
            }

            try
            {
                // 移除千位分隔符
                stringValue = stringValue.Replace(",", "");

                if (targetType == typeof(int))
                {
                    return int.Parse(stringValue, culture);
                }
                else if (targetType == typeof(double))
                {
                    return double.Parse(stringValue, culture);
                }
                else if (targetType == typeof(float))
                {
                    return float.Parse(stringValue, culture);
                }
                else if (targetType == typeof(decimal))
                {
                    return decimal.Parse(stringValue, culture);
                }
                else
                {
                    return value;
                }
            }
            catch
            {
                return GetDefaultValue(targetType);
            }
        }

        private object GetDefaultValue(Type targetType)
        {
            if (targetType == typeof(int))
                return 0;
            else if (targetType == typeof(double))
                return 0.0;
            else if (targetType == typeof(float))
                return 0f;
            else if (targetType == typeof(decimal))
                return 0m;
            else
                return null;
        }
    }
}
