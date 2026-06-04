using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IAmplifierHardwareAdapter:IHardwareAdapter
    {
        bool MagnifyMultiple(int num);
        bool OutputOpen();
        bool OutputClose();
        bool Save();
    }
}
