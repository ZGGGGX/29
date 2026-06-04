using CEPCSYS.SharedKernel.DTOs.AerosolModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface IAerosolOperationService
    {
        bool SetFlowRate(string HardwareId, AerosolGasFluidData data);
        bool SelectGas(string HardwareId, AerosolGasFluidData data);
        AerosolGasFluidData ReadGasData(string HardwareId, AerosolGasFluidData data);


        float ReadPressure(string HardwareId);
        bool StartStream(string HardwareId);
        bool StopStream(string HardwareId);
        bool SetRate(string HardwareId, AerosolSensorPressureData data);
        int GetRate(string HardwareId);
    }
}
