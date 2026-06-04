using CEPCSYS.SharedKernel.DTOs.ElectrofluidModels;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel;
using CEPCSYS.SharedKernel.DTOs.PiezoValveModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.RecipeDataModel
{
    public abstract class WorkHeadRecipeBase : IRecipeData
    {
        public int ID { get; set; }
        public string RecipeName { get; set; }//配方名称
        public string Comments { get; set; }//备注
        public DateTime SaveTime { get; set; }
        public string FilePath { get; set; }

        public abstract string GetDetailInfo();
    }

    public class DirectRecipe : WorkHeadRecipeBase
    {
        public float PrintPPressure { get; set; }
        public float PumpBackNPressure { get; set; }
        public override string GetDetailInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"配方名称: {RecipeName}");
            sb.AppendLine($"打印正压: {PrintPPressure} kPa");
            sb.AppendLine($"回抽负压: {PumpBackNPressure} kPa");

           
            return sb.ToString();
        }
    }

    // 喷墨打印头配方（有波形）
    public class InkjetRecipe : WorkHeadRecipeBase
    {
        public TrapKeyPoint WaveParameters { get; set; }
        public float PumpBackNPressure { get; set; }      //负压
        public override string GetDetailInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"配方名称: {RecipeName}\n");
            sb.AppendLine($"打印负压: {PumpBackNPressure} kPa\n");

            if (WaveParameters != null)
            {
                sb.AppendLine($"上升沿: {WaveParameters.RiseTime1} μs\n");
                sb.AppendLine($"上持续时间: {WaveParameters.DwellTimeUp} μs\n");
                sb.AppendLine($"下降沿: {WaveParameters.DownTime} μs\n");
                sb.AppendLine($"下降持续时间: {WaveParameters.DwellTimeDown} μs\n");
                sb.AppendLine($"空闲电压: {WaveParameters.IdleV} V\n");
                sb.AppendLine($"波峰电压: {WaveParameters.UpV} V\n");
                sb.AppendLine($"波谷电压: {WaveParameters.DownV} V");
            }
            return sb.ToString();
        }
    }

    // 压电阀配方（有波形）
    public class PiezoRecipe : WorkHeadRecipeBase
    {
       
        public PiezoValveParameterModel WaveParameters { get; set; }
        public float PrintPPressure { get; set; }
        public float HeatTempeature { get; set; }
        public override string GetDetailInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"配方名称: {RecipeName}");
            sb.AppendLine($"打印正压: {PrintPPressure} kPa");
            sb.AppendLine($"加热温度: {HeatTempeature} °C");
            if (WaveParameters != null)
            {
                sb.AppendLine($"上升时间: {WaveParameters.RisingTime} ms");
                sb.AppendLine($"开阀时间: {WaveParameters.OpenTime} ms");
                sb.AppendLine($"下降时间: {WaveParameters.FallingTime} ms");
                sb.AppendLine($"延迟时间: {WaveParameters.DelayTime} ms");
                sb.AppendLine($"撞针行程: {WaveParameters.NeedleLift}");
               
            }
            return sb.ToString();
        }
    }

    public class UVRecipe : WorkHeadRecipeBase
    {
        public float LightGrade { get; set; }
        public override string GetDetailInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"配方名称: {RecipeName}");
            sb.AppendLine($"固化光强: {LightGrade} kPa");
            
            return sb.ToString();
        }
    }
    public class NIRRecipe : WorkHeadRecipeBase
    {
        public float LightGrade { get; set; }
        public override string GetDetailInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"配方名称: {RecipeName}");
            sb.AppendLine($"固化光强: {LightGrade} kPa");

            return sb.ToString();
        }
    }

    //// 纯气动点胶阀配方（无波形，只有压强）
    public class ElectroFluidRecipe : WorkHeadRecipeBase
    {
        public float PrintPPressure { get; set; }
        public float PumpBackNPressure { get; set; }
        public ElectrofluidSignal WaveParameters { set; get; }
        public override string GetDetailInfo()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"配方名称: {RecipeName}");
            sb.AppendLine($"打印正压: {PrintPPressure} kPa");
            sb.AppendLine($"回抽负压: {PumpBackNPressure} kPa");

            if (WaveParameters != null)
            {
                sb.AppendLine($"波形类型: {WaveParameters.WaveType} ");
                sb.AppendLine($"输出通道: {WaveParameters.ChannelType} ");
                sb.AppendLine($"频率: {WaveParameters.Frequency} hz");
                sb.AppendLine($"幅度: {WaveParameters.Amplitude} Vpp");
                sb.AppendLine($"占空比: {WaveParameters.DutyCycle} ");
                sb.AppendLine($"起始相位: {WaveParameters.Phase} °");
                sb.AppendLine($"偏移电压: {WaveParameters.Offset} Vdc");
            }

            return sb.ToString();
        }
    }
}
 