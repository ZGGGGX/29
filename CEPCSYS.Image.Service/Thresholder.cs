using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Service
{
    public class Thresholder:IThresholder
    {

        private Mat EnsureGrayscale(Mat src)
        {
            if (src.Channels() == 1) return src;
            Mat gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            return gray;
        }

        public Mat GlobalThreshold(Mat src, int threshold)
        {
            Mat gray = EnsureGrayscale(src);
            Mat result = new Mat();
            Cv2.Threshold(gray, result, threshold, 255, ThresholdTypes.Binary);
            if (!ReferenceEquals(gray, src)) gray.Dispose();
            return result;
        }

        public Mat OtsuThreshold(Mat src, bool invert = false)
        {
            Mat gray = EnsureGrayscale(src);
            Mat result = new Mat();
            var type = ThresholdTypes.Binary | ThresholdTypes.Otsu;
            if (invert) type = ThresholdTypes.BinaryInv | ThresholdTypes.Otsu;
            Cv2.Threshold(gray, result, 0, 255, type);
            if (!ReferenceEquals(gray, src)) gray.Dispose();
            return result;
        }

        public Mat AdaptiveThreshold(Mat src, AdaptiveThresholdTypes method = AdaptiveThresholdTypes.MeanC,
                                     ThresholdTypes thresholdType = ThresholdTypes.Binary,
                                     int blockSize = 15, double c = 10)
        {
            Mat gray = EnsureGrayscale(src);
            Mat result = new Mat();
            if (blockSize % 2 == 0) blockSize++;
            Cv2.AdaptiveThreshold(gray, result, 255, method, thresholdType, blockSize, c);
            if (!ReferenceEquals(gray, src)) gray.Dispose();
            return result;
        }

        public Mat CannyEdgeDetection(Mat src, double threshold1 = 50, double threshold2 = 150, int apertureSize = 3)
        {
            Mat gray = EnsureGrayscale(src);
            Mat result = new Mat();
            Cv2.Canny(gray, result, threshold1, threshold2, apertureSize, true);
            if (!ReferenceEquals(gray, src)) gray.Dispose();
            return result;
        }
    }
}

