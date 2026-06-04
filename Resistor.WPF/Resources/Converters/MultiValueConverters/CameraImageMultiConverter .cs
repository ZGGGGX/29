using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Resistor.WPF.Resources.Converters.MultiValueConverters
{
    public class CameraImageMultiConverter : IMultiValueConverter
    {
        private readonly Dictionary<string, BitmapImage> _cache = new Dictionary<string, BitmapImage>();

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // 有实时图像则显示
            if (values.Length > 0 && values[0] is BitmapSource frame && frame != null)
                return frame;

            // 无实时图像，根据相机名称加载默认图片
            if (values.Length > 1 && values[1] is string cameraName && !string.IsNullOrEmpty(cameraName))
            {
                string key = $"{cameraName}";
                if (!_cache.TryGetValue(key, out BitmapImage bitmap))
                {
                    try
                    {
                        // 约定默认图片存放路径：/Images/Default_相机名称.png
                        string uri = $"pack://application:,,,/Resistor.WPF;component/Resources/Assets/Images/Cameras/{cameraName}.png";
                        bitmap = new BitmapImage(new Uri(uri));
                        _cache[key] = bitmap;
                    }
                    catch
                    {
                        // 若找不到对应相机图片，使用通用默认图
                        bitmap = new BitmapImage(new Uri("pack://application:,,,/Resistor.WPF;component/Resources/Assets/Images/Cameras/Unknown.png"));
                    }
                }
                return bitmap;
            }

            // 无相机名称或加载失败时返回null
            return null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
