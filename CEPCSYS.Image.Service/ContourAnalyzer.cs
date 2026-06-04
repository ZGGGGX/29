using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Service
{
    public class ContourAnalyzer : IContourAnalyzer
    {
        public (Point[][], HierarchyIndex[]) FindAllContours(Mat binaryImage)
        {
            Cv2.FindContours(binaryImage, out Point[][] contours, out HierarchyIndex[] hierarchy,
                RetrievalModes.List, ContourApproximationModes.ApproxSimple);
            return (contours, hierarchy);
        }

        public Point[][] FindExternalContours(Mat binaryImage)
        {
            Cv2.FindContours(binaryImage, out Point[][] contours, out _,
                RetrievalModes.External, ContourApproximationModes.ApproxSimple);
            return contours;
        }

        public Point[][] FindMainContours(Mat binaryImage, double minArea = 100.0)
        {
            var allContours = FindExternalContours(binaryImage);
            var main = new List<Point[]>();
            foreach (var contour in allContours)
            {
                if (Cv2.ContourArea(contour) >= minArea)
                    main.Add(contour);
            }
            return main.ToArray();
        }

        public Point[] FindLargestContour(Mat binaryImage)
        {
            var contours = FindExternalContours(binaryImage);
            if (contours.Length == 0) return null;
            double maxArea = 0;
            Point[] largest = null;
            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > maxArea)
                {
                    maxArea = area;
                    largest = contour;
                }
            }
            return largest;
        }

        public Mat FilterByArea(Mat binaryImage, int minArea)
        {
            var result = binaryImage.Clone();
            Cv2.FindContours(result, out Point[][] contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
            Mat mask = Mat.Zeros(result.Size(), MatType.CV_8UC1);
            for (int i = 0; i < contours.Length; i++)
            {
                if (Cv2.ContourArea(contours[i]) >= minArea)
                    Cv2.DrawContours(mask, contours, i, Scalar.White, -1);
            }
            Mat filtered = new Mat();
            Cv2.BitwiseAnd(binaryImage, mask, filtered);
            mask.Dispose();
            return filtered;
        }
    }
}
