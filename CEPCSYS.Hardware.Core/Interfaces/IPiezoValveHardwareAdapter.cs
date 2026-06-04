using CEPCSYS.SharedKernel.DTOs.PiezoValveModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IPiezoValveHardwareAdapter:IHardwareAdapter
    {
        bool LoadWave(PiezoValveParameterModel wave);
        Tuple<bool, PiezoValveParameterModel> QueryWave();
        bool SetHeatValue(double value);
        bool HeatSwitch(bool state);
        Tuple<object, object> ReadHeatPara();
        bool Calibrat(bool state);
        Tuple<bool, object> Calibratenumerber();
        string GetErrorMessage();

    }
}
