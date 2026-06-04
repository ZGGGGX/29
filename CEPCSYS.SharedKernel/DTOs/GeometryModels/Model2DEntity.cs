
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels
{
    /// <summary>   
    /// 二维图纸实体 —— 用于 DXF 等 2D 格式
    /// </summary>
    public class Model2DEntity
    {
        public string ModelName { get; set; } = "";
        public string ModelFilePath { get; set; } = "";
        public List<List<Vec2>> OuterContours { get; set; } = new();
        public List<List<Vec2>> InnerHoles { get; set; } = new();
        public List<List<Vec2>> OpenPaths { get; set; } = new();      // 开放路径（直线、弧、开放多段线）
        public List<Vec2> SingleLines { get; set; } = new();          // 可选：单条线段（起点终点）
        // 对于 2D 模型，MinZ 和 MaxZ 默认为 0
        public ModelBoundingBox BoundingBox { get; set; } = new();
    }
}
