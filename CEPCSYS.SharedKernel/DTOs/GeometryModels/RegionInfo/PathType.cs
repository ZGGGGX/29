using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{
    /// <summary>
    /// 打印路径类型枚举
    /// </summary>
    public enum PathType
    {
      
        Line,        //  直线
        ArcCW,       //  顺时针圆弧
        ArcCCW       //  逆时针圆弧
    }
}
