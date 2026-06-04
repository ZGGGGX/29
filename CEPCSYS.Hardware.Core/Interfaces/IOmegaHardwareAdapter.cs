using CEPCSYS.SharedKernel.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IOmegaHardwareAdapter:IHardwareAdapter
    {
        event EventHandler<float> ContinuousPressureReceived;
        void StartStreaming();
        void StopStreaming();

        float ReadPressure();
        bool SetRate(int val);
        int GetRate();
    }
}
