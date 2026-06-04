
using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs;
using Resistor.WPF.Services;
using Resistor.WPF.ViewModels.Visions.Cameras;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.ViewModels.Visions
{
    public class ObservationCameraViewModel:BindableBase
    {

        public MachineCoreService _CoreService { get; set; }
        private readonly IEventAggregator _eventAggregator;
        private IRegionManager _regionManager;

        //通过相机名字获得当前相机的信息

        public CameraInfo _CurCamera1 { get; set; }
     

        private DynamicCameraViewModel _CurCameraVM1;
        public DynamicCameraViewModel CurCameraVM1
        {
            get => _CurCameraVM1;
            set => SetProperty(ref _CurCameraVM1, value);
        }
        private DynamicCameraViewModel _CurCameraVM2;
        public DynamicCameraViewModel CurCameraVM2
        {
            get => _CurCameraVM2;
            set => SetProperty(ref _CurCameraVM2, value);
        }
        public CameraInfo _CurCamera2 { get; set; }
        
        
        public ObservationCameraViewModel(MachineCoreService CoreService, IEventAggregator eventAggregator, IRegionManager regionManager, SettingDialogService settingdialogService, IContainerProvider containerProvider)

        {
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _CoreService = CoreService;


            //相机信息
            _CurCamera1 = _CoreService.GetMachineConfig().CameraInfos.FirstOrDefault(x => x.CameraName == "观测相机1");
            CurCameraVM1 = new DynamicCameraViewModel(_CurCamera1, CoreService, eventAggregator, settingdialogService, containerProvider);
            _CurCamera2 = _CoreService.GetMachineConfig().CameraInfos.FirstOrDefault(x => x.CameraName == "观测相机2");
            CurCameraVM2 = new DynamicCameraViewModel(_CurCamera2, CoreService, eventAggregator, settingdialogService,containerProvider);
        }
    }
}
