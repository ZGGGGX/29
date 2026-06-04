using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
 
namespace CEPCSYS.SharedKernel.DTOs.Machine
{
    public class HardwareModule
    {
        public string Name { get; set; }//西门子PLC   来纳科CNC  xx相机  湿度传感器  温度传感器    

        public string  HardwareId { get; set; }//标记适配器是否创建过，避免重复创建
        public string AttributeType { get; set; }

        public string ConnectionString { get; set; } // 连接信息，如IP、端口等

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public HardwareTypeEnum Type { get; set; }// PLC, Camera,Sensor,
        //[JsonConverter(typeof(JsonStringEnumConverter))]
        //public CommunicationProtocolEnum Protocol { get; set; }//S7 Modbus-tcp  Modbus-usb
        
        //public IHardwareAdapter adapter { get; set; }
        public bool IsConnected { get; set; }
        public void UpdateState(bool state)
        {
            IsConnected = state;
        }
    }
}
