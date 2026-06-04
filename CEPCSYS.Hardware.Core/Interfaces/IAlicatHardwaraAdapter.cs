using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IAlicatHardwaraAdapter:IHardwareAdapter
    {



        bool SetFlowRate(string deviceId, float sccm);
        bool SelectGas(string deviceId, int gasCode);
        string ReadData(string deviceId);
    }
}
