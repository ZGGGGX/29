using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{
    // 轮廓提取、筛选、分析
    public interface IContourAnalyzer
    {

        (Point[][], HierarchyIndex[]) FindAllContours(Mat binaryImage);
        Point[][] FindExternalContours(Mat binaryImage);
        Point[][] FindMainContours(Mat binaryImage, double minArea = 100.0);
        Point[] FindLargestContour(Mat binaryImage);
        Mat FilterByArea(Mat binaryImage, int minArea);
    }
}
