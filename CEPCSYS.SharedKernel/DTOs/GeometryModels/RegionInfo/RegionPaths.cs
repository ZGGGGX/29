using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{
    /// <summary>
    /// 一个独立填充区域的完整路径信息，包含其封闭边界和内部填充段。
    /// </summary>
    public class RegionPaths
    {
        /// <summary>区域唯一标识，可用于UI关联或日志排查</summary>
        public int RegionId { get; set; }

        /// <summary>区域的封闭边界点集，用于在UI上显示区域轮廓</summary>
        public List<Vec2> Boundary { get; set; } = new();


        public List<PrintInstruction> Instructions { get; set; } = new(); // 替代原 Segments
        

    }
}
