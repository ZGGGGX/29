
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
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.ViewModels.Visions
{
    public class CollectionCameraViewModel:BindableBase
    {

        public MachineCoreService _CoreService { get; set; }
        private readonly IEventAggregator _eventAggregator;
        private IRegionManager _regionManager;

        //通过相机名字获得当前相机的信息

        public CameraInfo _CurCamera { get; set; }
        
        public LedLightController _cameraLight { get; set; }
        private DynamicCameraViewModel _CurCameraVM;
        public DynamicCameraViewModel CurCameraVM
        {
            get => _CurCameraVM;
            set => SetProperty(ref _CurCameraVM, value);
        }
        public CollectionCameraViewModel(MachineCoreService CoreService, IEventAggregator eventAggregator, IRegionManager regionManager, SettingDialogService settingdialogService, IContainerProvider containerProvider)

        {
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _CoreService = CoreService;


            //相机信息
            _CurCamera = _CoreService.GetMachineConfig().CameraInfos.FirstOrDefault(x => x.CameraName == "采集相机");
            //获取该相机对应的旁轴光源
            _cameraLight = _CoreService.GetMachineConfig().LedLightDatas.FirstOrDefault(x => x.HardwareId == "LedLight_002");


            //创建相机的动态View ViewModel
            CurCameraVM = new DynamicCameraViewModel(_CurCamera, CoreService, eventAggregator, settingdialogService,containerProvider, _cameraLight);

        }
    }
    }
