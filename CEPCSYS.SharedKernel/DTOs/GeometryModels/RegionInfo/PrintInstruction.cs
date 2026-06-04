using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{
    /// <summary>最终用于 G 代码生成的打印指令</summary>
    public class PrintInstruction
    {
        public PathSegment Geometry { get; set; }
        public double FeedRate { get; set; }      // mm/s
        public bool IsRapidMove { get; set; }     // true = G00
        public PathCategory Category { get; set; }
    }
}
