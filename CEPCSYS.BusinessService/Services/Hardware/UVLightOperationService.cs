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
    public class UVLightOperationService : IUVLightOperationService
    {

        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public UVLightOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }
      

        public bool SetLightGrade(string HardwareId, CommunicateData uvLight, int lightGrade)
        {
            var adapter = _hardwareFactory.GetUVLight(HardwareId);
            if (adapter != null)
            {
                try
                {
                 
                        return adapter.SetLightGrade(Convert.ToInt16(uvLight.HardwareAddrCode), lightGrade);
                    
                    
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
