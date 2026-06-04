
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.GeometryModels { 

    /// <summary>
    /// 打印工艺参数 —— 全局参数，可被各层/各区域继承或覆盖
    /// </summary>
    public class PrintSettings
    {
        // ===== 层参数 =====

        /// <summary>层高 (mm)，单层理论厚度</summary>
        public double LayerHeight { get; set; } = 0.2;

        /// <summary>总层数（2D模式用，3D模式由切片引擎计算）</summary>
        public int TotalLayers { get; set; } = 150;

        // ===== 速度参数 (mm/s) =====

        /// <summary>打印速度 (mm/s)，对应 G01 的 F 值</summary>
        public double PrintSpeed { get; set; } = 60;

        /// <summary>空走速度 (mm/s)，对应 G00 的 F 值</summary>
        public double TravelSpeed { get; set; } = 150;


        // ===== 安全参数 =====

        /// <summary>抬刀高度 (mm)，空走时 Z 轴的安全距离</summary>
        public double RetractHeight { get; set; } = 2;


        // ===== 坐标系参数 =====

        /// <summary>工件坐标系：G54 / G55 / G56 / machine</summary>
        public string CoordinateSystem { get; set; } = "G54";


        // ===== 全局默认填充参数（当区域无覆盖时使用） =====
        public RegionFillSettings DefaultFillSettings { get; set; } = new RegionFillSettings();

        // ===== 区域填充覆盖设置 =====
        /// <summary>区域Id -> 该区域的自定义填充参数（不包含则使用全局默认）</summary>
        public Dictionary<int, RegionFillSettings> RegionFillOverrides { get; set; }
            = new Dictionary<int, RegionFillSettings>();


        // ===== 辅助参数 =====

        /// <summary>工位 / 打印头编号（0 = 未指定，1 / 2 / 3 对应不同喷头）</summary>
        public int WorkStation { get; set; } = 1;

        //···································································································
        // ===== 便捷属性（只读，由其他字段计算得出） =====
        /// <summary>获取指定区域的有效填充参数（优先使用覆盖，否则返回全局默认的深拷贝）</summary>
        public RegionFillSettings GetEffectiveFillSettings(int regionId)
        {
            if (RegionFillOverrides.TryGetValue(regionId, out var custom))
                return custom;
            // 返回全局默认值的副本，避免外部修改影响全局
            return new RegionFillSettings
            {
                FillDensity = DefaultFillSettings.FillDensity,
                FillAngle = DefaultFillSettings.FillAngle,
                FillPattern = DefaultFillSettings.FillPattern,
                ContourLayers = DefaultFillSettings.ContourLayers,
                LineWidth = DefaultFillSettings.LineWidth
            };
        }

        /// <summary>全局默认填充线间距（基于全局线宽和密度）</summary>
        public double DefaultFillSpacing => DefaultFillSettings.LineWidth
            * (100.0 / System.Math.Max(DefaultFillSettings.FillDensity, 1)) * 1.8;

        /// <summary>计算指定区域的填充线间距（使用该区域的有效参数）</summary>
        public double GetFillSpacingForRegion(int regionId)
        {
            var settings = GetEffectiveFillSettings(regionId);
            return settings.LineWidth * (100.0 / System.Math.Max(settings.FillDensity, 1)) * 1.8;
        }

        /// <summary>总打印高度</summary>
        public double TotalHeight => LayerHeight * TotalLayers;
    }
}
