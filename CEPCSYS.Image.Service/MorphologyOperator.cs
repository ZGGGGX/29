using CEPCSYS.Image.Core;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Service
{
    public class MorphologyOperator : IMorphologyOperator
    {
        public Mat Erode(Mat src, int kernelSize = 3, int iterations = 1)
        {
            Mat result = new Mat();
            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(kernelSize, kernelSize));
            Cv2.Erode(src, result, kernel, iterations: iterations);
            kernel.Dispose();
            return result;
        }

        public Mat Dilate(Mat src, int kernelSize = 3, int iterations = 1)
        {
            Mat result = new Mat();
            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(kernelSize, kernelSize));
            Cv2.Dilate(src, result, kernel, iterations: iterations);
            kernel.Dispose();
            return result;
        }

        public Mat Open(Mat src, int kernelSize = 3)
        {
            Mat result = new Mat();
            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(kernelSize, kernelSize));
            Cv2.MorphologyEx(src, result, MorphTypes.Open, kernel);
            kernel.Dispose();
            return result;
        }

        public Mat Close(Mat src, int kernelSize = 3)
        {
            Mat result = new Mat();
            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(kernelSize, kernelSize));
            Cv2.MorphologyEx(src, result, MorphTypes.Close, kernel);
            kernel.Dispose();
            return result;
        }

        public Mat ConnectBrokenEdges(Mat binaryImage, int kernelSize = 3, int iterations = 2)
        {
            Mat result = binaryImage.Clone();
            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(kernelSize, kernelSize));
            Cv2.MorphologyEx(result, result, MorphTypes.Close, kernel, iterations: iterations);
            kernel.Dispose();
            return result;
        }
    }
}
