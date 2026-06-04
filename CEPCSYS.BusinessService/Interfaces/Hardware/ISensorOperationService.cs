using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface ISensorOperationService
    {
        Task<float> GetRealTimeSD( string HardwareId,CommunicateData sensor);
        Task<float> GetRealTimeWD(string HardwareId, CommunicateData sensor);
    }
}
