
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels
{
    public class AxisMachineConfig//每个物理轴的固有属性（机械坐标宏地址）
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public AxisEnum Axis { get; set; }  

        public int MachineCoordMacro { get; set; }   // 机械坐标宏地址，如 X:30128
        public double SoftLimitMin { get; set; }
        public double SoftLimitMax { get; set; }

    }
}
