using CEPCSYS.SharedKernel.DTOs.InkjetModels.SIG;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IInkjetHardwareAdapter:IHardwareAdapter
    {
        bool ModeChanged(ModeType mode);
        bool SetParaments(DataType dataType, int value);
        bool LoadWave(TrapKeyPoint keyPoints);
        bool CmdTrigger(ModeType mode, bool state);
    }
}
