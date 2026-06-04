using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IHeatHardwareAdapter:IHardwareAdapter
    {
        Task<ushort[]> ReadAsync(ushort Channel, byte functionCode);
        Task<bool> WriteAsync(ushort Channel, ushort[] value, byte functionCode);
    }
}
