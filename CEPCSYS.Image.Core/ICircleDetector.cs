using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Image.Core
{
    // 圆形检测（霍夫圆）
    public interface ICircleDetector
    {

        /// <summary>
        /// 霍夫圆检测
        /// </summary>
        /// <param name="src">灰度图或二值图</param>
        /// <param name="dp">累加器分辨率反比</param>
        /// <param name="minDist">圆心最小距离</param>
        /// <param name="param1">Canny边缘高阈值</param>
        /// <param name="param2">圆心检测阈值</param>
        /// <param name="minRadius">最小半径</param>
        /// <param name="maxRadius">最大半径</param>
        /// <returns>检测到的圆 (CenterX, CenterY, Radius)</returns>
        CircleSegment[] HoughCircles(Mat src, double dp = 1, double minDist = 20,
                                     double param1 = 50, double param2 = 30,
                                     int minRadius = 10, int maxRadius = 50);
    }
}
