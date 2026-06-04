using CEPCSYS.Image.Core;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace CEPCSYS.Image.Service
{
    public class ImageConverter : IImageConverter
    {
        public Mat BitmapSourceToMat(BitmapSource bitmapSource)
        {
            if (bitmapSource == null) return null;
            using var outStream = new MemoryStream();
            BitmapEncoder enc = new BmpBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bitmapSource));
            enc.Save(outStream);
            using var bitmap = new System.Drawing.Bitmap(outStream);
            return BitmapConverter.ToMat(bitmap);
        }

        public BitmapSource MatToBitmapSource(Mat mat)
        {
            if (mat.Type() != MatType.CV_8UC3 && mat.Type() != MatType.CV_8UC1)
                throw new Exception($"不支持的图像格式: {mat.Type()}");

            System.Windows.Media.PixelFormat pixelFormat = mat.Type() == MatType.CV_8UC3 ? System.Windows.Media.PixelFormats.Bgr24 : System.Windows.Media.PixelFormats.Gray8;
            int stride = mat.Cols * mat.ElemSize();
            byte[] data = new byte[mat.Rows * stride];
            Marshal.Copy(mat.Data, data, 0, data.Length);
            return BitmapSource.Create(mat.Width, mat.Height, 96, 96, pixelFormat, null, data, stride);
        }
    }
}
