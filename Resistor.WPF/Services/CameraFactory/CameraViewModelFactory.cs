using CEPCSYS.Application;
using Resistor.WPF.ViewModels.Visions.Cameras;
using Prism.Events;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services.CameraFactory
{
    public class CameraViewModelFactory : ICameraViewModelFactory
    {
        private readonly Dictionary<string, DynamicCameraViewModel> _cache = new();
        private readonly IContainerProvider _container;
        private readonly MachineCoreService _coreService;
        private readonly IEventAggregator _eventAggregator;



        public CameraViewModelFactory(IContainerProvider container, MachineCoreService coreService, IEventAggregator eventAggregator /*...*/)
        {
            _container = container;
            _coreService = coreService;
            _eventAggregator = eventAggregator;
        }

        public DynamicCameraViewModel GetOrCreateCameraViewModel(string hardwareId)
        {
            if (_cache.TryGetValue(hardwareId, out var vm))
                return vm;

            // 根据 hardwareId 获取对应的 CameraInfo（可从配置或服务中获取）

            var cameraInfo = _coreService.GetMachineConfig().CameraInfos.FirstOrDefault(x => x.HardwareId == hardwareId);

            var ledlight = _coreService.GetMachineConfig().LedLightDatas.FirstOrDefault(x=>x.LightAddr.Description ==$"{cameraInfo.CameraName}光源");

            vm= new DynamicCameraViewModel(
                cameraInfo,
                _coreService,
                _eventAggregator,
                _container.Resolve<SettingDialogService>(),
                _container,
                ledlight);

            _cache[hardwareId] = vm;
            return vm;

            // 创建新实例
            //return  new DynamicCameraViewModel(
            //    cameraInfo,
            //    _coreService,
            //    _eventAggregator,
            //    _container.Resolve<SettingDialogService>(),
            //    _container,
            //    ledlight);

         
        }
    }
}
