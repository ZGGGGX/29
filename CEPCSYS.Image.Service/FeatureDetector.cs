using CEPCSYS.Image.Core;
using OpenCvSharp;
using OpenCvSharp.Features2D;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Service
{


        public class FeatureDetector : IFeatureDetector
        {
            private Mat EnsureGrayscale(Mat src)
            {
                if (src.Channels() == 1) return src;
                Mat gray = new Mat();
                Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
                return gray;
            }

            public Point2f[] FindCorners(Mat src, int maxCorners = 100, double qualityLevel = 0.01, double minDistance = 10)
            {
                Mat gray = EnsureGrayscale(src);
                try
                {
                    return Cv2.GoodFeaturesToTrack(gray, maxCorners, qualityLevel, minDistance, null, 3, false, 0.04);
                }
                finally
                {
                    if (!ReferenceEquals(gray, src)) gray.Dispose();
                }
            }

            public KeyPoint[] ExtractSIFTFeatures(Mat src)
            {
                using var sift = SIFT.Create();
                Mat gray = EnsureGrayscale(src);
                try
                {
                    return sift.Detect(gray);
                }
                finally
                {
                    if (!ReferenceEquals(gray, src)) gray.Dispose();
                }
            }

            public KeyPoint[] ExtractORBFeatures(Mat src)
            {
                using var orb = ORB.Create();
                Mat gray = EnsureGrayscale(src);
                try
                {
                    return orb.Detect(gray);
                }
                finally
                {
                    if (!ReferenceEquals(gray, src)) gray.Dispose();
                }
            }
        }
    }

