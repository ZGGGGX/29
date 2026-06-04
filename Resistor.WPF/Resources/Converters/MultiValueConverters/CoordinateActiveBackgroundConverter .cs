using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Resistor.WPF.Resources.Converters.MultiValueConverters
{
    public class CoordinateActiveBackgroundConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is CoordinateType current && values[1] is CoordinateType active)
            {
                return current == active ? (SolidColorBrush)new BrushConverter().ConvertFrom("#FFE2F2FE") : (SolidColorBrush)new BrushConverter().ConvertFrom("#FFFFFFDD");
            }
            return (SolidColorBrush)new BrushConverter().ConvertFrom("#FFFFFFDD");
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => null;
    }

    public class CoordinateActiveBorderConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is CoordinateType current && values[1] is CoordinateType active)
            {
                return current == active ? (SolidColorBrush)new BrushConverter().ConvertFrom("#FF267AA2") : (SolidColorBrush)new BrushConverter().ConvertFrom("#FFCAE2F2");
            }
            return (SolidColorBrush)new BrushConverter().ConvertFrom("#FFCAE2F2");
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => null;
    }

    public class CoordinateActiveVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is CoordinateType current && values[1] is CoordinateType active)
                return current == active ? Visibility.Visible : Visibility.Collapsed;
            return Visibility.Collapsed;
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => null;
    }
}
