using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs.AerosolModels;
using CEPCSYS.SharedKernel.DTOs.ElectrofluidModels;
using CEPCSYS.SharedKernel.Events;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class AerosolOperationService:IAerosolOperationService
    {

        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public AerosolOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }



        #region 气体流量控制

        public bool SetFlowRate(string HardwareId, AerosolGasFluidData data)
        {
            var adapter = _hardwareFactory.GetAlicat(HardwareId);
            if (adapter != null)
            {
                try
                {
                  return  adapter.SetFlowRate(data.DeviceId,data.MassFlowSetPointSCCMSetVal);
               
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }


        public bool SelectGas(string HardwareId, AerosolGasFluidData data)
        {
            var adapter = _hardwareFactory.GetAlicat(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SelectGas(data.DeviceId, Convert.ToInt16(data.GasName));

                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }
        public AerosolGasFluidData ReadGasData(string HardwareId, AerosolGasFluidData data)
        {
            var adapter = _hardwareFactory.GetAlicat(HardwareId);
            if (adapter != null)
            {
                try
                {
                    string response = adapter.ReadData(data.DeviceId);
                    return ParseGasFluidResponse(response);
                }
                catch (Exception)
                {

                    return null;
                }
            }
            return null ;
        }



        private AerosolGasFluidData ParseGasFluidResponse(string response)
        {
            var parts = response.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 6)
                return null;
                //throw new FormatException($"无效的MFC响应: {response}");

            return new AerosolGasFluidData
            {
                DeviceId = parts[0],
                AbsolutePressurePSIA = float.Parse(parts[1]),
                TemperatureCelsius = float.Parse(parts[2]),
                VolumeFlowCCM = float.Parse(parts[3]),
                MassFlowSCCM = float.Parse(parts[4]),
                MassFlowSetPointSCCM = float.Parse(parts[5]),
                GasName = ParseGasEnum(parts[6])
              
            };
        }
        private static AerosolGasEnum ParseGasEnum(string gasString)
        {
            return gasString switch
            {
                "Air" => AerosolGasEnum.Air,
                "O2" => AerosolGasEnum.O2,
                "He" => AerosolGasEnum.He,
                _ => throw new NotSupportedException($"未知气体类型: {gasString}")
            };
        }
        #endregion

        #region 雾化压力波动

        public float ReadPressure(string HardwareId)
        {
            var adapter = _hardwareFactory.GetOmega(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.ReadPressure();

                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1;
        }


        public bool StartStream(string HardwareId)
        {
            var adapter = _hardwareFactory.GetOmega(HardwareId);
            if (adapter != null)
            {
                try
                {

                    adapter.ContinuousPressureReceived += OnContinuousPressureReceived;
                    adapter.StartStreaming();   
                    return true;
                }
                catch (Exception)
                {
                    return false;
                    
                }
            }
           return false;
        }

        private void OnContinuousPressureReceived(object? sender, float e)
        {
            _eventAggregator.GetEvent<AerosoleContinuousPressure>().Publish(e);
        }

        public bool StopStream(string HardwareId)
        {
            var adapter = _hardwareFactory.GetOmega(HardwareId);
            if (adapter != null)
            {
                try
                {
                    adapter.ContinuousPressureReceived -= OnContinuousPressureReceived;
                    return true;
                }
                catch (Exception)
                {
                    return false;

                }
            }
            return false;

        }
        public bool SetRate(string HardwareId, AerosolSensorPressureData data)
        {
            var adapter = _hardwareFactory.GetOmega(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetRate(Convert.ToInt16(data.OmegaRateSetVal));
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }
        public int GetRate(string HardwareId)
        {
            var adapter = _hardwareFactory.GetOmega(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.GetRate();
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1;
        }
        #endregion
    }
}
