

using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;

namespace CEPCSYS.Data.Core.Interfaces { 
    public interface IDataHelperService
    {
        MachineConfig GetMachineConfig();
        ErrorMessageConfig GetErrorMessageConfig();
        MachineConfig GetReloadMachineConfig();
        void TryParseJsonElement(Workstation curstation);
        T GetWorkHead<T>(Workstation station) where T : WorkHead;
        T ConvertTo<T>(object val) where T : struct;
    }
}
