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
    public class LedLightOperationService:ILedLightOperationService
    {

        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public LedLightOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }

        public bool SetLightGrade(string HardwareId, CommunicateData light, int grade)
        {
            var adapter = _hardwareFactory.GetLedLight(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetChannelBrightness(Convert.ToByte(int.Parse(light.HardwareAddrCode)), Convert.ToByte(grade));
                    //特征字（$）+指令（1）打开通道  + 通道号（json指定）+ 数据（光强）+校验码
                    //特征字（$）+指令（3）设置通道亮度
                    //特征字（$）+指令（2）关闭通道

                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
            
        }

        public bool CloseLight(string HardwareId, CommunicateData light)
        {
            var adapter = _hardwareFactory.GetLedLight(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.CloseLight(Convert.ToByte(int.Parse(light.HardwareAddrCode)));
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
