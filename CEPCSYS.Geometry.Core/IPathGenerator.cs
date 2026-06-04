using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Core
{
    /// <summary>路径生成器：根据区域和打印参数生成打印指令</summary>
    public interface IPathGenerator
    {
        List<PrintInstruction> GenerateInstructionsForRegion(Region region, PrintSettings settings);
    }
}
