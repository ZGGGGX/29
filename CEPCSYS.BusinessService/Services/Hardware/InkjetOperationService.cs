using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.SIG;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class InkjetOperationService : IInkjetOperationService
    {


        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public InkjetOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }
        public bool SendWaveToInkjet(string HardwareId,TrapKeyPoint point)
        {
            var adapter = _hardwareFactory.GetInkjet(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.LoadWave(point);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool SetFrequencyToInkjet(string HardwareId,int value)
        {
            var adapter = _hardwareFactory.GetInkjet(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetParaments(SharedKernel.DTOs.InkjetModels.SIG.DataType.FREQUENCY, value);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
            
        }

        public bool SetInkjetMode(string HardwareId,ModeType mode)
        {
            var adapter = _hardwareFactory.GetInkjet(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.ModeChanged(mode);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool SetLedhighToInkjet(string HardwareId,int value)
        {
            var adapter = _hardwareFactory.GetInkjet(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetParaments(SharedKernel.DTOs.InkjetModels.SIG.DataType.LEDDELAY, value);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool StartInkjetHead(string HardwareId,ModeType mode, bool state)
        {
            var adapter = _hardwareFactory.GetInkjet(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.CmdTrigger(mode, state);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }
    }
}
