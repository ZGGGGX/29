using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs.ElectrofluidModels;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class ElectroFluidOperationService : IElectroFluidOperationService
    {


        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public ElectroFluidOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }

        #region 信号


        public bool SetSignal(string HardwareId, ElectrofluidSignal Signal)
        {
            var adapter = _hardwareFactory.GetGenerator(HardwareId);
            if (adapter != null)
            {
                try
                {
                    //计算最大最小瞬时电压
                    double minV = -(Signal.Amplitude / 2);
                    double maxV = Signal.Amplitude / 2;

                    Signal.MinVoltage = minV + Signal.Offset;
                    Signal.MaxVoltage = maxV + Signal.Offset;

                    switch (Signal.WaveType)
                    {
                        case ElectrofluidWaveEnum.SIN:
                            //频率  幅度  偏移
                            return  adapter.SetSinWave((int)Signal.ChannelType, Signal.Frequency, Signal.Amplitude, Signal.Offset);
                            
                        case ElectrofluidWaveEnum.SQU:
                            return adapter.SetSQUWave((int)Signal.ChannelType, Signal.Frequency, Signal.Amplitude, Signal.Offset);
                        case ElectrofluidWaveEnum.DC:
                            //频率  幅度  偏移
                            return adapter.SetDC((int)Signal.ChannelType, Signal.Offset);


                    }
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool SetSignalOutput(string HardwareId, ElectrofluidSignal Signal, bool isOpen)
        {
            var adapter = _hardwareFactory.GetGenerator(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetOutput((int)Signal.ChannelType, isOpen);
                }
                catch (Exception)
                {
                    return false;
                }
            }
            return false;

        }
        #endregion


        public bool SetMagnification(string HardwareId, ElectrofluidSignal Signal)
        {
            var adapter = _hardwareFactory.GetAmplifier(HardwareId);
            if (adapter != null)
            {
                try
                { //计算
                    
                        //设置放大倍数
                        var res = adapter.MagnifyMultiple(Signal.Gain);
                        if (res)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    

                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool SetAmplierOutputOpen(string HardwareId)
        {
            var adapter = _hardwareFactory.GetAmplifier(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.OutputOpen();
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool SetAmplierOutputClose(string HardwareId)
        {
            var adapter = _hardwareFactory.GetAmplifier(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.OutputClose();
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
