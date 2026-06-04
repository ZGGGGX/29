using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IGeneratorHardwareAdapter:IHardwareAdapter
    {

        bool SetSinWave(int channel, double freqHz, double ampVpp, double offsetV = 0);
        bool SetSQUWave(int channel, double freq_Hz, double ampVpp, double offsetV = 0);
        bool SetDC(int channel, double offsetV);
        bool SetOutput(int channel, bool on);
    }
}
