using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    public class DoorIntToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(System.Convert.ToInt32(value) == 0)
            {
                return System.Windows.Media.Brushes.Red;
            }
            else if (System.Convert.ToInt32(value)==3)
            {
                return System.Windows.Media.Brushes.Green;//门锁上显示绿色
            }
            else if (System.Convert.ToInt32(value) == 2)
            {
                return System.Windows.Media.Brushes.Green;//门关显示绿色
            }
            else
            {
                return System.Windows.Media.Brushes.Red;
            }

        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
