using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace CEPCSYS.Image.Core
{
    // 格式转换（BitmapSource ↔ Mat）
    public interface IImageConverter
    {
        Mat BitmapSourceToMat(BitmapSource bitmapSource);
        BitmapSource MatToBitmapSource(Mat mat);
    }
}
