using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs.PiezoValveModels;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class PiezoValveOperationService : IPiezoValveOperationService
    {

        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public PiezoValveOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }

        public bool SetCalibrate(string HardwareId, bool state)
        {
            var adapter = _hardwareFactory.GetPiezoValve(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.Calibrat(state);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
            
        }

        public Tuple<bool, object> ReadCalibratePara(string HardwareId)
        {
            var adapter = _hardwareFactory.GetPiezoValve(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.Calibratenumerber();
                }
                catch (Exception)
                {

                    return new Tuple<bool, object>(false, null);
                }
            }
            return new Tuple<bool, object>(false, null);
        }

        public bool SetWD(string HardwareId, double val)
        {
            var adapter = _hardwareFactory.GetPiezoValve(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetHeatValue(val);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool HeatSwitch(string HardwareId, bool IsStart)
        {
            var adapter = _hardwareFactory.GetPiezoValve(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.HeatSwitch(IsStart);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
            
        }

        public bool LoadWave(string HardwareId, PiezoValveParameterModel wave)
        {
            var adapter = _hardwareFactory.GetPiezoValve(HardwareId);
            if (adapter != null)
            {
                try
                {

                }
                catch (Exception)
                {

                    return false;
                }
            }
            return adapter.LoadWave(wave);
        }

        public Tuple<bool, PiezoValveParameterModel> QueryWave(string HardwareId)
        {
            var adapter = _hardwareFactory.GetPiezoValve(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.QueryWave();
                }
                catch (Exception)
                {

                    return new Tuple<bool, PiezoValveParameterModel>(false, null);
                }
            }
            return new Tuple<bool, PiezoValveParameterModel>(false,null);
        }

        public Tuple<object, object> ReadHeatPara(string HardwareId)
        {

            try
            {

            
            var adapter = _hardwareFactory.GetPiezoValve(HardwareId);
            if (adapter!=null)
            {
                try
                {
                return adapter.ReadHeatPara();
                }
                catch (Exception)
                {

                    return new Tuple<object, object>(1, 1);
                }
            }
            return new Tuple<object, object>(1, 1);
            }
            catch (Exception)
            {

               return new Tuple<object, object>(1, 1);
            }
        }
    }
}
