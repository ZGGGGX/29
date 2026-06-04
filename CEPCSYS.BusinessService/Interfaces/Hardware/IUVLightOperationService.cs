using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface IUVLightOperationService
    {
        bool SetLightGrade(string HardwareId,CommunicateData uvLight, int lightGrade);

    }
}
