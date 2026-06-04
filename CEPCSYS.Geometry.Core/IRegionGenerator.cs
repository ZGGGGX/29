using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Geometry.Core
{
    /// <summary>从闭合轮廓生成嵌套区域（外边界+孔洞）</summary>
    public interface IRegionGenerator
    {
        List<Region> GenerateRegions(Model2DEntity model);
    }
}
