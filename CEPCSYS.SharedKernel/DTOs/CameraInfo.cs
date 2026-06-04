using CEPCSYS.SharedKernel.Converters;
using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public class CameraInfo
    {
        public string HardwareId { get; set; }
        public string CameraId { get; set; }//序列号/IP
        public string CameraName { get; set; }//用户自定义名字
        public string CameraBrand { get; set; }
        public string LedLightHardwareId { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public CommunicationProtocolEnum Protocol {  get; set; }

        [JsonConverter(typeof(CameraFunctionConverter))]
        public CameraFunction Functions { get; set; }

        public bool IsConnected {  get; set; }
        //曝光、增益值
        public float Exposure { get; set; }
        public float Gain { get; set; }
    }

    [Flags]
    public enum CameraFunction
    {
        None = 0,
        CanTakePhoto = 1 << 0,           // 能拍照
        CanRecord = 1 << 1,//录像
        CanSetLight = 1 << 2,//光源
        CanSetCrossLine = 1 << 3,//十字线

        CanSetExposure = 1 << 4,       // 能调曝光
        CanSetGain = 1 << 5,          // 能调增益

        //特殊功能
        CanDealImage = 1 << 6,              // 支持ROI
        CanZoom = 1 << 7                            //放大、缩小、重置大小


    }

    // 扩展方法（方便使用）
    public static class CameraFunctionExtensions
    {
        public static bool HasFunction(this CameraFunction functions, CameraFunction function)
        {
            return (functions & function) == function;
        }
    }
}
