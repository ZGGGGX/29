using CEPCSYS.SharedKernel.DTOs.InkjetModels.SIG;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel;
using CEPCSYS.SharedKernel.DTOs.Machine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface IInkjetOperationService
    {
        //往喷墨盒下发数据
        bool SendWaveToInkjet(string HardwareId, TrapKeyPoint point);
        bool SetInkjetMode(string HardwareId, ModeType mode);
        bool StartInkjetHead(string HardwareId, ModeType mode, bool state);

        //设置（喷墨）频率
        bool SetFrequencyToInkjet(string HardwareId, int value);
        //设置同频灯频率
        bool SetLedhighToInkjet(string HardwareId, int value);
        
    }
}
