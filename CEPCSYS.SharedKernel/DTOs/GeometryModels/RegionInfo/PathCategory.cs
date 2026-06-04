using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{
    /// <summary>
    /// 路径类别（用于颜色/速度区分）
    /// </summary>
    public enum PathCategory
    {
        Shell,      // 外壳
        Fill,       // 填充
        Support,    // 支撑（预留）
        RapidMove   // 空行程（通常单独处理）
    }
}
