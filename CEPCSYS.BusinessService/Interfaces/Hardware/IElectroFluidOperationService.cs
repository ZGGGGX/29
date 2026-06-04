using CEPCSYS.SharedKernel.DTOs.ElectrofluidModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface IElectroFluidOperationService
    {
        bool SetSignal(string HardwareId, ElectrofluidSignal Signal);
        bool SetSignalOutput(string HardwareId, ElectrofluidSignal Signal, bool isOpen);
        bool SetMagnification(string HardwareId, ElectrofluidSignal Signal);
        bool SetAmplierOutputOpen(string HardwareId);
        bool SetAmplierOutputClose(string HardwareId);

    }
}
