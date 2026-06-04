using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Resistor.WPF.Services;
using Resistor.WPF.Services.CameraFactory;
using Resistor.WPF.ViewModels.Visions.Cameras;

namespace Resistor.WPF.ViewModels.Visions.HoleProcess
{
    public class HoleProcessViewModel : BindableBase,INavigationAware
    {

        IRegionManager _regionManager;

        public MachineCoreService _CoreService;
        private IEventAggregator _eventAggregator;

        public ICameraViewModelFactory _cameraViewModelFactory { get; set; }

        public CameraInfo _CurCamera { get; set; }
        private DynamicCameraViewModel _CurCameraVM;
        public DynamicCameraViewModel CurCameraVM
        {
            get => _CurCameraVM;
            set => SetProperty(ref _CurCameraVM, value);
        }
       

        public HoleProcessViewModel(IRegionManager regionManager,MachineCoreService CoreService, IEventAggregator eventAggregator,
    ICameraViewModelFactory cameraViewModelFactory,
    SettingDialogService settingdialogService,
    IContainerProvider containerProvider)
        {
            _regionManager = regionManager;
            _CoreService = CoreService;
            _eventAggregator = eventAggregator;
         
            _cameraViewModelFactory = cameraViewModelFactory;

          
        }


        #region 页面导航


        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            _regionManager.RequestNavigate("MarkPointRegion", "MarkPointView");
            _regionManager.RequestNavigate("FillHoleRegion", "FillHoleView");
            _regionManager.RequestNavigate("VisionCalibrationRegion", "VisionCalibrationView");

            _CurCamera = _CoreService.GetMachineConfig().CameraInfos.FirstOrDefault(x => x.CameraName == $"定位相机");
            if (_CurCamera != null)
            {
                var ledlight = _CoreService.GetMachineConfig().LedLightDatas.FirstOrDefault(x => x.LightAddr.Description == $"{_CurCamera.CameraName}光源");
                CurCameraVM = _cameraViewModelFactory.GetOrCreateCameraViewModel(_CurCamera.HardwareId);
            }


        }
        #endregion
    }
}
