using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{
    /// <summary>
    /// 填充模式枚举
    /// </summary>
    public enum FillPattern
    {
        /// <summary>平行线填充（默认）</summary>
         [Description("Z字填充")]
        ZigZag = 0,

        /// <summary>轮廓偏置填充（同心环）</summary>
         [Description("回字填充")]

        Concentric = 1

        ///// <summary>网格填充（两个方向交叉）</summary>
        //[Description("网格填充")]

        //Grid = 2,
        ///// <summary>螺旋填充</summary>
        //[Description("螺旋填充")]

        //Spiral = 3
    }
}
