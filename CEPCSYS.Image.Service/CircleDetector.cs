using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Service
{
    public class CircleDetector : ICircleDetector
    {
        public CircleSegment[] HoughCircles(Mat src, double dp = 1, double minDist = 20,
                                            double param1 = 50, double param2 = 30,
                                            int minRadius = 10, int maxRadius = 50)
        {
            return Cv2.HoughCircles(src, HoughModes.Gradient, dp, minDist, param1, param2, minRadius, maxRadius);
        }
    }
}
