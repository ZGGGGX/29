using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public class SensorInfo
    {
        public string HardwareId { get; set; }
        public int SensorId { get; set; }
        public string SensorName { get; set; }  
        public CommunicateData HumidityAddr { get; set; }//湿度
        public CommunicateData TemperatureAddr{ get; set; }//温度

    }
}
