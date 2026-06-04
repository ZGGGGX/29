using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface ISensorHardwareAdapter:IHardwareAdapter
    {
        Task<ushort[]> ReadAsync(ushort registerAddrCode, byte functionCode);
        Task<bool> WriteAsync(ushort Channel, ushort[] value, byte functionCode);
    }
}
