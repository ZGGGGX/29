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
    public class HeatOperationService : IHeatOperationService
    {
        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public HeatOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }
        public async Task<float> GetRealTimeWD(string HardwareId,CommunicateData heat)
        {

            
            var adapter = _hardwareFactory.GetHeat(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return UshortsToFloat(await adapter.ReadAsync(ushort.Parse(heat.HardwareAddrCode), 4));
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1f;
           
        }

        public async Task<float> GetSetWD(string HardwareId, CommunicateData heat)
        {
           
            var adapter = _hardwareFactory.GetHeat(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return UshortsToFloat(await adapter.ReadAsync(ushort.Parse(heat.HardwareAddrCode), 3));
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1f;
            
        }

        public async Task<bool> SetWDToHeatChannel(string HardwareId, CommunicateData heat)
        {
            var adapter = _hardwareFactory.GetHeat(HardwareId);
            if (adapter != null)
            {
                try
                {
                    //1、float转化为ushort[]  value 扩大10倍
                    var value = Convert.ToSingle(heat.CurrentValue) * 10;
                    ushort[] result = new ushort[1];
                    result[0] = (ushort)value;
                    return await adapter.WriteAsync(ushort.Parse(heat.HardwareAddrCode), result, 6);
                }
                catch (Exception)
                {

                    return false;
                }
            }

            return false;
        }

        public static float UshortsToFloat(ushort[] values, bool isBigEndian = true)
        {
            short tmp = (short)values[0];
            return (float)(tmp * 0.1);
        }
    }
}
