using CEPCSYS.SharedKernel.DTOs.AerosolModels;
using CEPCSYS.SharedKernel.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo
{

    /// <summary>
    /// 单个区域的填充工艺参数（可覆盖全局默认值）
    /// </summary>
    public class RegionFillSettings
    {
        public FillPattern FillPattern { get; set; } = FillPattern.ZigZag;//填充方式
        //private static readonly List<KeyValuePair<FillPattern, string>> _fillPatterns =
        //    EnumHelper.GetEnumItems<FillPattern>();
        //public static List<KeyValuePair<FillPattern, string>> FillPatterns => _fillPatterns;
        public double FillAngle { get; set; } = 45.0;//填充角度
        public int FillDensity { get; set; } = 40;//填充密度
        public double LineWidth { get; set; } = 0.8;//线宽
        public int ContourLayers { get; set; } = 0;//轮廓层数 即外壳圈数--该区域的外壳要打印多少圈
    }
}
