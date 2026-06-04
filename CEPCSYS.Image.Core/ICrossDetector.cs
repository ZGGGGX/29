using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{
    //// 十字检测（模板匹配/轮廓重心）
    public interface ICrossDetector
    {
        /// <summary>
        /// 检测十字形中心（基于轮廓分析）
        /// </summary>
        Point2f? DetectCrossCenter(Mat binaryImage, double minArea = 100, double maxArea = 5000);
    }
}
