using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels
{
    /// <summary>
    /// 三维坐标点（独立定义，不依赖任何第三方库或UI框架）
    /// </summary>
    public class Vec3
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Vec3() { }
        public Vec3(double x, double y, double z)
        {
            X = x; Y = y; Z = z;
        }

        // 便捷地从二维点构造（Z=0）
        public static Vec3 FromVec2(Vec2 v) => new Vec3(v.X, v.Y, 0);
    }
}
