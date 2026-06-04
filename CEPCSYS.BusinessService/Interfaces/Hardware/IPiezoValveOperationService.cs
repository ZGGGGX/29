using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.PiezoValveModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface IPiezoValveOperationService
    {
        bool SetCalibrate(string HardwareId,bool state);
        Tuple<bool, object> ReadCalibratePara(string HardwareId);
        bool SetWD(string HardwareId,double val);
        bool HeatSwitch(string HardwareId, /*double val,*/ bool IsStart);
        bool LoadWave(string HardwareId, PiezoValveParameterModel wave);
        Tuple<bool, PiezoValveParameterModel> QueryWave(string HardwareId);
        Tuple<object, object> ReadHeatPara(string HardwareId);
    }
}
