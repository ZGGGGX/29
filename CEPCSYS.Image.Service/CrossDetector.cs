using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Service
{
    public class CrossDetector : ICrossDetector
    {
        public Point2f? DetectCrossCenter(Mat binaryImage, double minArea = 100, double maxArea = 5000)
        {
            Cv2.FindContours(binaryImage, out Point[][] contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area < minArea || area > maxArea) continue;
                var rect = Cv2.BoundingRect(contour);
                // 粗略判断形状：接近正方形且面积适中，可进一步用凸包或轮廓点数量分析
                if (rect.Width > 0 && rect.Height > 0)
                {
                    double whRatio = (double)rect.Width / rect.Height;
                    if (whRatio > 0.6 && whRatio < 1.6)
                    {
                        var moments = Cv2.Moments(contour);
                        if (moments.M00 != 0)
                        {
                            float cx = (float)(moments.M10 / moments.M00);
                            float cy = (float)(moments.M01 / moments.M00);
                            return new Point2f(cx, cy);
                        }
                    }
                }
            }
            return null;
        }
    }
}
