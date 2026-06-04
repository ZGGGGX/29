
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels
{
    public class CoordinateSystemOffsetConfig
    //每个坐标系（G54、G55...）下各个轴的偏移宏地址
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public CoordinateType CoordType { get; set; }   // G54, G55, ...
        public CommunicateData[] OffsetMacros { get; set; }  // 长度为5，顺序与AxisEnum一致
    }
}
