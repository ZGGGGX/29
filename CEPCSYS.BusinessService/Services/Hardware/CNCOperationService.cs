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
    public class CNCOperationService : ICNCOperationService
    {
        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public CNCOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }
       

        public async Task<bool> UpLoadFile(string HardwareId, string filePath)
        {
            var adapter = _hardwareFactory.GetCNC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return await adapter.UpLoadFile(filePath);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }
        public bool CNCModeSelect(string HardwareId,LynucModeEnum mode)
        {
            var adapter = _hardwareFactory.GetCNC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SelectMode(mode);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public double GetMode(string HardwareId)
        {
            var adapter = _hardwareFactory.GetCNC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.GetMode();
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1;
            
        }

        public bool SendData(string HardwareId, CommunicateData CurHardwareAddr, object value)
        {
            var adapter = _hardwareFactory.GetCNC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.WriteMacro(CurHardwareAddr.HardwareAddrCode, Convert.ToDouble(value));
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }
        public double ReadData(string HardwareId, CommunicateData CurHardwareAddr)
        {
            var adapter = _hardwareFactory.GetCNC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.ReadMacro(CurHardwareAddr.HardwareAddrCode);
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1;
        }
        public double ReadData(string HardwareId, string macro)
        {
            var adapter = _hardwareFactory.GetCNC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.ReadMacro(macro);
                }
                catch (Exception)
                {

                    return -1;
                }
            }
            return -1;
        }
        public bool SendGcode(string HardwareId, string gcode)
        {
            var adapter = _hardwareFactory.GetCNC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.WriteStr(gcode);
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
