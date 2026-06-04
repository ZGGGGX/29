
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels
{
    /// <summary>
    /// 单层切片实体
    /// </summary>
    /// <summary>
    /// 单一切片层实体，存储该层Z坐标、所有区域的路径及辅助信息。
    /// </summary>
    public class SliceLayerEntity
    {
        /// <summary>层序号 (从0开始，对应第一层)</summary>
        public int LayerIndex { get; set; }

        /// <summary>当前层在机床坐标系下的Z基准高度</summary>
        public double ZHeight { get; set; }

        /// <summary>该层的理论厚度（与全局工艺参数的层高一致）</summary>
        public double LayerThickness { get; set; }

        /// <summary>该层内所有填充区域的路径（核心数据）</summary>
        public List<RegionPaths> Regions { get; set; } = new();

        /// <summary>额外的轮廓偏置路径（外壳），用于增强零件表面强度</summary>
        public List<PathSegment> ShellPaths { get; set; } = new();

        /// <summary>打印头在该层的起始位置</summary>
        public Vec2 StartPoint { get; set; } = new();

        /// <summary>该层采用的工艺参数（通常复制自全局参数）</summary>
        public PrintSettings Parameters { get; set; } = new();
    }



   


  
    



}
