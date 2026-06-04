
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.AerosolModels;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.Machine
{
    public class MachineConfig  
    {

        public string Name { get; set; }//小型机
        public string Type { get; set; }//5X-s  -m  -l
        //硬件信息

        public List<HardwareModule> HardwareModules { get; set; } = new List<HardwareModule>();//plc  camera 传感器

        public List<Workstation> Workstations { get; set; } = new List<Workstation>();////工位信息：工位1 2 3 4 5

        public List<CameraInfo> CameraInfos { get; set; } = new List<CameraInfo>(); //相机信息
        public List<HeatController> HeatChannelDatas { get; set; } = new List<HeatController>();//HeatController ：某个温度控制器的一个加热通道的信息
        public List<AdsorbController> AdsorbChannelDatas { get; set; } = new List<AdsorbController>();
        public List<LedLightController> LedLightDatas { get; set; } = new List<LedLightController>();//光源信息--当前值、最大最小值
        public List<SensorInfo> SensorInfos { get; set; }= new List<SensorInfo>();

        public List<AerosolGasFluidData> AerosolGasFluidDatas = new List<AerosolGasFluidData>();
        public List<清洗装置参数> CleanDeviceInfos { get; set; }
       
        public List<DoorInfo> DoorDatas { get; set; } = new List<DoorInfo>();//DoorInfo：某个门的所有信息


        public List<AxisMachineConfig> AxisMachineConfigs { get; set; } = new List<AxisMachineConfig>(); // 五个轴的机械地址
        public List<CoordinateSystemOffsetConfig> CoordinateOffsetSysyemsConfigs { get; set; } = new List<CoordinateSystemOffsetConfig>();// G54,G55...偏移地址
        #region CNC相关宏地址

        public CommunicateData CNCModeAddr { get; set; }
        public CommunicateData 急停 { get; set; }
        public CommunicateData ZXYDFModeAddr { get; set; }
        public CommunicateData UVNIRModeAddr { get; set; }
        public CommunicateData StationSwitchAddr { get; set; }
        public CommunicateData WorkHeadStartAddr { get; set; }
        public CommunicateData ZXPumpBackModeAddr { get; set; }
        public CommunicateData YDFPumpBackModeAddr { get; set; }
        public CommunicateData NIRPowerAddr { get; set; }
        public CommunicateData AerosolizationAddr { get; set; }
        public CommunicateData HeatBoxAddr { get; set; }

        
        #endregion

        #region 硬件错误信息地址

        //public List<CommunicateData> PlcErrAddrDatas { get; set; } = new List<CommunicateData>();
        //public List<CommunicateData> PiezoErrAddrDatas { get; set; } = new List<CommunicateData>();
        //public string CNCErrAddrDatas { get; set; }
        public ErrorMsgAddr AllErrorMsgAddrDatas {  get; set; }=new ErrorMsgAddr();
        #endregion
    }
    public class ErrorMsgAddr
    {
        public List<CommunicateData> PlcAlarmErrAddrDatas { get; set; } = new List<CommunicateData>();
        public List<CommunicateData> PlcWarningErrAddrDatas { get; set; } = new List<CommunicateData>();
        public List<CommunicateData> PiezoErrAddrDatas { get; set; } = new List<CommunicateData>();
        public string CNCErrAddrDatas { get; set; }
    }
   
}
