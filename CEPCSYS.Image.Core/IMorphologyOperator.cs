using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{
    //// 形态学操作（腐蚀、膨胀、开闭）
    public interface IMorphologyOperator
    {

        Mat Erode(Mat src, int kernelSize = 3, int iterations = 1);
        Mat Dilate(Mat src, int kernelSize = 3, int iterations = 1);
        Mat Open(Mat src, int kernelSize = 3);
        Mat Close(Mat src, int kernelSize = 3);
        Mat ConnectBrokenEdges(Mat binaryImage, int kernelSize = 3, int iterations = 2);
    }
}
