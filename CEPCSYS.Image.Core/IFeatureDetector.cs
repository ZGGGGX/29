using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{
    //// 特征点检测（角点、SIFT、ORB）
    public interface IFeatureDetector
    {
        Point2f[] FindCorners(Mat src, int maxCorners = 100, double qualityLevel = 0.01, double minDistance = 10);
        KeyPoint[] ExtractSIFTFeatures(Mat src);
        KeyPoint[] ExtractORBFeatures(Mat src);
    }
}
