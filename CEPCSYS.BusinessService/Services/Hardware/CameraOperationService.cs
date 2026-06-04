using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.Events;

using Prism.Events;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class CameraOperationService : ICameraOperationService
    {
        IHardwareFactory _hardwareFactory; 
        public IEventAggregator _eventAggregator;
        IDataHelperService _dataHelperService;
        public CameraOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator, IDataHelperService dataHelperService) 
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
            _dataHelperService = dataHelperService;
        }  

        public Task<bool> ConnectAgain(HardwareModule hardwareModule)
        {
            throw new NotImplementedException();
        }



      
        //public PixelFormat ConvertToWpfFormat(string pixelFormat)
        //{
        //    switch (pixelFormat)
        //    {
        //        case "Gray8":
        //            return PixelFormats.Gray8;
        //        case "Gray16":
        //            return PixelFormats.Gray16;
        //        case "Rgb24":
        //            return PixelFormats.Rgb24;
        //        case "Bgr24":
        //            return PixelFormats.Bgr24;
        //        case "Rgba64":
        //            return PixelFormats.Rgba64;
        //        case "Bgra32":
        //            return PixelFormats.Bgra32;
        //        default:
        //            return PixelFormats.Bgr24;
        //    }
        //}



        // 具名事件处理方法
        private void OnFrameCaptured(object sender, FrameCapturedEventArgs e)
        {
            _eventAggregator.GetEvent<FrameUpdateEvent>().Publish(new FrameCapturedEventArgs(
                    e.HardwareId,
                    e.FrameDataPointer,
                    e.Width,
                    e.Height,
                    e.PixelFormat,
                    e.Stride,
                    e.BufferSize,
                    e.Timestamp));
        }
        #region 提供给UI的
        public async Task<bool> ConnectCamera(string HardwareId)
        {
            try
            {

            
            var module = _dataHelperService.GetMachineConfig().HardwareModules.FirstOrDefault(x=>x.HardwareId == HardwareId);
            if (module.IsConnected)
            {
                return true;
            }
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            adapter.FrameCaptured += OnFrameCaptured;

            bool res =await adapter.Connect();

            module.UpdateState(true);
            if (!res)
            {
                //连接失败，取消订阅
                adapter.FrameCaptured -= OnFrameCaptured;
                return false;
            }
               
            //if(adapter is IROICapable roiAdapter)
            //{
            //    roiAdapter.SetRoi();
            //}
            return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public async Task<bool> DisConnectCamera(string HardwareId)
        {

            var module = _dataHelperService.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.HardwareId == HardwareId);
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            //先取消订阅

            adapter.FrameCaptured -= OnFrameCaptured;
            //再断开连接
            if (adapter != null)
            {

                try
                {

                bool res = await adapter.Disconnect();
                    if (!res) 
                    {
                        return false;
                    }
                    module.UpdateState(false);
                    return true;
                }
                catch (Exception)
                {
                    module.UpdateState(false);
                    return false;
                }
            }
            module.UpdateState(false);
            return false;
         
        }

        public bool SetExposure(string HardwareId, float exposure)
        {
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetExposure( exposure);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool SetGain(string HardwareId, float gain)
        {
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.SetGain( gain);
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool StartGrab(string HardwareId, float exposure = 10, float gain = 15)
        {
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            if (adapter != null)
            {
                try
                {
                    var res = adapter.StartGrabbing(exposure, gain);
                    return res;
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool StartRecord(string HardwareId)
        {
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.StartRecording();
                    
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool StopGrab(string HardwareId)
        {
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.StopGrabbing();
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }

        public bool StopRecord(string HardwareId)
        {
            var adapter = _hardwareFactory.GetCamera(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.StopRecording();
                }
                catch (Exception)
                {

                    return false;
                }
            }
            return false;
        }
        #endregion
    }
}
