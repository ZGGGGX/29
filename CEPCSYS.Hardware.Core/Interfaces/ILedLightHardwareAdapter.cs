using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface ILedLightHardwareAdapter:IHardwareAdapter
    {

        bool CloseLight(byte channelNum);
        bool SetChannelBrightness(byte channelNum, byte lightGrade);
    }
}
