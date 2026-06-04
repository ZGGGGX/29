using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{

    //阈值器 二值化（全局、自适应、Otsu）
    public interface IThresholder
    {

        Mat GlobalThreshold(Mat src, int threshold);
        Mat OtsuThreshold(Mat src, bool invert = false);
        Mat AdaptiveThreshold(Mat src, AdaptiveThresholdTypes method = AdaptiveThresholdTypes.MeanC,
                              ThresholdTypes thresholdType = ThresholdTypes.Binary,
                              int blockSize = 15, double c = 10);
        Mat CannyEdgeDetection(Mat src, double threshold1 = 50, double threshold2 = 150, int apertureSize = 3);
    }
}
