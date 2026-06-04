using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface ICameraOperationService
    {

        Task<bool> ConnectCamera(string  HardwareId);
        Task<bool> DisConnectCamera(string HardwareId);
        bool StartGrab(string HardwareId, float exposure = 10, float gain = 15);
        bool StopGrab(string HardwareId);
        Task<bool> ConnectAgain(HardwareModule hardwareModule);
        bool SetExposure(string HardwareId, float exposure);
        bool SetGain(string HardwareId, float gain);
        bool StartRecord(string HardwareId);
        bool StopRecord(string HardwareId);
    }
}
