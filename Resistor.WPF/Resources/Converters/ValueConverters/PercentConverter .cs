using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    public class PercentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double baseValue)
            {
                double percent = 0.8; // 默认80%

                // 从parameter获取百分比
                if (parameter != null)
                {
                    if (parameter is string strParam && double.TryParse(strParam, out double parsedPercent))
                    {
                        percent
= parsedPercent;
                    }
                    else if (parameter is double dblParam)
                    {
                        percent
= dblParam;
                    }
                }

                return baseValue * percent;
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary>
    /// 一半值转换器（用于圆角半径）
    /// </summary>
    public class ToggleBtnHalfConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double val)
            {
                return val / 2.0;
            }
            return 13.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 字体大小转换器（高度的35%）
    /// </summary>
    public class FontSizeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double height && height > 0)
            {
                // 字体大小为高度的35%，最小8px，最大20px
                double fontSize = height * 0.45;
                return Math.Min(20, Math.Max(8, fontSize));
            }
            return 10.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 百分比转换器
    /// </summary>
   

    /// <summary>
    /// 动态边距转换器
    /// </summary>
    public class DynamicMarginConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 2 && values[0] is double height)
            {
                // 圆点大小为高度的80%
                double circleSize = height * 0.8;

                // 边距为圆点大小的10%
                double margin = circleSize * 0.1;

                // 确保边距至少为1px
                margin
= Math.Max(1, margin);

                // 第二个参数决定位置
                string position = values[1]?.ToString() ?? "Left";

                return position switch
                {
                    "Left" => new Thickness(margin, 0, 0, 0),
                    "Right" => new Thickness(0, 0, margin, 0),
                    _
=> new Thickness(margin, 0, 0, 0)
                };
            }

            return new Thickness(2, 0, 0, 0);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 切换文本绑定转换器 - 根据 IsChecked 状态返回相应的文本
    /// </summary>
    public class ToggleTextBindingConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 3)
            {
                bool isChecked = values[0] is bool b ? b : false;
                string uncheckedText = values[1] as string ?? "关";
                string checkedText = values[2] as string ?? "开";

                return isChecked ? checkedText : uncheckedText;
            }

            return "关";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    }
