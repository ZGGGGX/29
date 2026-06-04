
using System.Globalization;
using System.Windows.Data;



namespace Resistor.WPF.Resources.Converters.ValueConverters
{
    public class HardwareNameToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string name)
            {
                return name switch
                {
                    "PLC" => "\ue64c",  
                    "数控系统" => "\ue6dd",
                    "定位相机" => "\ue624",
                    "加热控制盒" => "\uee2b",
                    "喷墨盒" => "\ue614",
                    "压电阀" => "\ue728",
                    "观墨相机1" => "\ue605",
                    "UV灯"=>"\ue66a",
                    "5V光源--定位" => "\uea49",
                    "24V光源--旁轴" => "\ue7eb",
                    "激光测距" =>"\ue602",
                    "温湿度传感器"=>"\ueb5b",
                    "信号发生器"=>"\uec4a",
                    "高压放大器"=>"\ue65e",
                    "气体流量控制器"=>"\ue8d0",
                    "压力传感器"=>"\ue8b5",
                    _ => "\ue6dd" // 默认图标
                };
            }
            return "\ue6dd";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
