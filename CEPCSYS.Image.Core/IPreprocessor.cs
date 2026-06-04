using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{
    // 预处理：灰度化、滤波、增强
    public interface IPreprocessor
    {

        Mat ConvertToGray(Mat src);
        Mat GaussianBlur(Mat src, double sigma = 1.0);
        Mat MedianBlur(Mat src, int kernelSize = 3);
        Mat BilateralFilter(Mat src, int d = 9, double sigmaColor = 75, double sigmaSpace = 75);
        Mat ContrastEnhancement(Mat src, double contrast);
        Mat HistogramEqualization(Mat src);
        Mat AdjustBrightness(Mat src, int brightness);
        Mat GammaCorrection(Mat src, double gamma);
        Mat RotateImage(Mat src, double angle);
        Mat ScaleImage(Mat src, double scaleX, double scaleY);
    }
}
