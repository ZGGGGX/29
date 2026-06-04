using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Service
{
    public class Preprocessor : IPreprocessor
    {
        public Mat ConvertToGray(Mat src)
        {
            if (src.Channels() == 1) return src.Clone();
            Mat gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            return gray;
        }

        public Mat GaussianBlur(Mat src, double sigma = 1.0)
        {
            Mat result = new Mat();
            int kernelSize = (int)(sigma * 3) * 2 + 1;
            Cv2.GaussianBlur(src, result, new Size(kernelSize, kernelSize), sigma);
            return result;
        }

        public Mat MedianBlur(Mat src, int kernelSize = 3)
        {
            Mat result = new Mat();
            Cv2.MedianBlur(src, result, kernelSize);
            return result;
        }

        public Mat BilateralFilter(Mat src, int d = 9, double sigmaColor = 75, double sigmaSpace = 75)
        {
            Mat result = new Mat();
            Cv2.BilateralFilter(src, result, d, sigmaColor, sigmaSpace);
            return result;
        }

        public Mat ContrastEnhancement(Mat src, double contrast)
        {
            Mat result = new Mat();
            src.ConvertTo(result, -1, contrast, 0);
            return result;
        }

        public Mat HistogramEqualization(Mat src)
        {
            Mat result = new Mat();
            if (src.Channels() == 1)
                Cv2.EqualizeHist(src, result);
            else
            {
                Mat yuv = new Mat();
                Cv2.CvtColor(src, yuv, ColorConversionCodes.BGR2YUV);
                Mat[] channels = yuv.Split();
                Cv2.EqualizeHist(channels[0], channels[0]);
                Cv2.Merge(channels, yuv);
                Cv2.CvtColor(yuv, result, ColorConversionCodes.YUV2BGR);
                foreach (var ch in channels) ch.Dispose();
                yuv.Dispose();
            }
            return result;
        }

        public Mat AdjustBrightness(Mat src, int brightness)
        {
            Mat result = new Mat();
            src.ConvertTo(result, -1, 1, brightness);
            return result;
        }

        public Mat GammaCorrection(Mat src, double gamma)
        {
            Mat result = new Mat();
            Mat lookupTable = new Mat(1, 256, MatType.CV_8U);
            for (int i = 0; i < 256; i++)
                lookupTable.At<byte>(0, i) = (byte)(Math.Pow(i / 255.0, gamma) * 255.0);
            Cv2.LUT(src, lookupTable, result);
            lookupTable.Dispose();
            return result;
        }

        public Mat RotateImage(Mat src, double angle)
        {
            Point2f center = new Point2f(src.Width / 2f, src.Height / 2f);
            Mat rotationMatrix = Cv2.GetRotationMatrix2D(center, angle, 1.0);
            Mat result = new Mat();
            Cv2.WarpAffine(src, result, rotationMatrix, src.Size());
            rotationMatrix.Dispose();
            return result;
        }

        public Mat ScaleImage(Mat src, double scaleX, double scaleY)
        {
            Mat result = new Mat();
            Size newSize = new Size(src.Width * scaleX, src.Height * scaleY);
            Cv2.Resize(src, result, newSize, 0, 0, InterpolationFlags.Linear);
            return result;
        }
    }
}
