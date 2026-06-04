using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    public class CoordinateTypeToDisplayNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CoordinateType type)
            {
                return type == CoordinateType.Machine ? "机械坐标" : type.ToString();
            }
            return "";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null;
    }

    public class CoordinateTypeToDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CoordinateType type)
            {
                return type == CoordinateType.Machine ? "机械坐标 (偏移归零)" : $"工件坐标系 {type} (基准偏移)";
            }
            return "";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null;
    }

    public class CoordinateTypeToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 使用 Segoe MDL2 Assets 字体图标，也可以使用 FontAwesome 等
            if (value is CoordinateType type)
            {
                return type == CoordinateType.Machine ? "\uE72B" : "\uE0A3"; // 分别为 "齿轮" 和 "六边形"
            }
            return "\uE0A3";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => null;
    }
}
