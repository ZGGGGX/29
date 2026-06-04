using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Business.Infrastructure.Helper
{
    public class MachineConfigMapping
    {
        public string BasePath {  get; set; }
        public string MainConfigFile { get; set; } = "MainConfig_Info.json";
        public string HardwareModulesFile { get; set; } = "HardwareModule_Info.json";
        public List<string> WorkstationsFile { get; set; } = new List<string>()
        {
            "Workstation/workstation_1.json",
            "Workstation/workstation_2.json",
            "Workstation/workstation_3.json",
            "Workstation/workstation_4.json",
            "Workstation/workstation_5.json",
            "Workstation/workstation_6.json"
        };
        public string CameraInfosFile { get; set; } = "CameraInfo_Info.json";
        public string HeatControllersFile { get; set; } = "HeatController_Info.json";
        public string AdsorbControllersFile { get; set; } = "AdsorbController_Info.json";
        public string LedLightsFile { get; set; } = "LedLight_Info.json";
        public string SensorsFile { get; set; } = "SensorInfo_Info.json";
        public string CleanDevicesFile { get; set; } = "CleanDeviceInfo_Info.json";
        public string DoorsFile { get; set; } = "DoorInfo_Info.json";
        //
        public string AllErrorMsgAddrsFile { get; set; } = "AllErrorMsgAddrs_Info.json";

        public string PlcErrorMsgInfosFile { get; set; } = "ErrorMessage/PlcAddrMsg_Info.json";
        public string AerosolGasFluidDatasFile { get; set; } = "AerosolGasFluidData_Info.json";
        //public string CNCErrorMsgInfosFile { get; set; } = "ErrorMessage/CNCAddrMsg_Info.json";
        public string AxisMachineConfigsFile { get; set; } = "AxisMachineConfig_Info.json";

        public string CoordinateOffsetSysyemsConfigsFile { get; set; } = "CoordinateOffsetSysyemsConfig_Info.json";


    }
}
