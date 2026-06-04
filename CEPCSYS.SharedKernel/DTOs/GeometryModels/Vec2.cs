using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels
{ 
    /// <summary>
    /// 二维坐标点（独立定义，不依赖任何第三方库）
    /// 之后所有2D轮廓、边界、打印起点，都用 Vec2。
    /// </summary>
    public class Vec2
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Vec2() { }
        public Vec2(double x, double y) { X = x; Y = y; }
    }
}
