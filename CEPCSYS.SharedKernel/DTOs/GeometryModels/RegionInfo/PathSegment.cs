using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{
    /// <summary>
    /// 单条路径段（直线或圆弧的端点、圆心、半径）
    /// </summary>
    public class PathSegment
    {
        public PathType Type { get; set; } = PathType.Line;
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public string Tag { get; set; }

        /// <summary>圆心X（仅圆弧用）</summary>
        public double? CenterX { get; set; }

        /// <summary>圆心Y（仅圆弧用）</summary>
        public double? CenterY { get; set; }

        /// <summary>圆弧半径（仅圆弧用）</summary>
        public double? Radius { get; set; }
    }
}
