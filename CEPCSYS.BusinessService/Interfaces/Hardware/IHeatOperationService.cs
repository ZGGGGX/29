using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface IHeatOperationService
    {
        Task<float> GetRealTimeWD(string HardwareId, CommunicateData heat);
        Task<float> GetSetWD(string HardwareId, CommunicateData heat);
      
        Task<bool> SetWDToHeatChannel(string HardwareId, CommunicateData heat);
    }
}
