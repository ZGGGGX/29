using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface IPLCOperationService
    {
         Task<object> ReadDB(string HardwareId, string hardwareAddrCode, DataTypeEnum dataType, CancellationToken cancellationToken);
        bool SendDB(string HardwareId, string hardwareAddrCode, object value, DataTypeEnum dataTypeEnum);
    }
}
