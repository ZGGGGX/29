using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels
{
    /// <summary>
    /// 模型包围盒 —— 专用于 Model2DEntity / Model3DEntity
    /// </summary>
    public class ModelBoundingBox
    {
        public double MinX { get; set; }
        public double MinY { get; set; }
        public double MinZ { get; set; }
        public double MaxX { get; set; }
        public double MaxY { get; set; }
        public double MaxZ { get; set; }

        // 2D 常用属性
        public double Width => MaxX - MinX;
        public double Height => MaxY - MinY;
        public double DiagonalXY => Math.Sqrt(Width * Width + Height * Height);

        // 3D 常用属性
        public double Depth => MaxZ - MinZ;
    }
}
