using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class SensorOperationService : ISensorOperationService
    {


        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public SensorOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }

        public async Task<float> GetRealTimeSD(string HardwareId, CommunicateData sensor)
        {
            var adapter = _hardwareFactory.GetSensor(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return UshortsToFloat(await adapter.ReadAsync(ushort.Parse(sensor.HardwareAddrCode), 3));
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1;
        }

        public async Task<float> GetRealTimeWD(string HardwareId, CommunicateData sensor)
        {
            var adapter = _hardwareFactory.GetSensor(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return UshortsToFloat(await adapter.ReadAsync(ushort.Parse(sensor.HardwareAddrCode), 3));
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1;
            
        }
        public static float UshortsToFloat(ushort[] values, bool isBigEndian = true)
        {

            short tmp = (short)values[0];
            return (float)(tmp * 0.1);
        }

    }
}
