using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Resistor.WPF.Resources.Converters.MultiValueConverters
{
    public class WorkstationToggleConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // values[0] 是 Workstation 对象
            // values[1] 是 ToggleButton 的 IsChecked 状态

            if (values == null || values.Length < 2)
                return null;

            return new WorkstationToggleParameter
            {
                Workstation = values[0] as Workstation,
                IsChecked = values[1] as bool?
            };
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            // 通常不需要反向转换
            return (object[])Binding.DoNothing;
        }
    }

    // 辅助类：用于传递参数的 DTO
    public class WorkstationToggleParameter
    {
        public Workstation Workstation { get; set; }
        public bool? IsChecked { get; set; }
    }
}
