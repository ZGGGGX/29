using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
  
namespace CEPCSYS.Data.Core.Interfaces
{
    public interface IJsonDataService
    {
        MachineConfig GetMachineConfig();
        //解析工位打印头枚举类型
        void TryParseJsonElement(Workstation curstation);

        //JsonElement的转换
        T ConvertTo<T>(object val) where T : struct;
    }
}
