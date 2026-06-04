using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;

using Resistor.WPF.Events;
using Resistor.WPF.Services;
using Resistor.WPF.ViewModels.Visions.Cameras;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Reflection.PortableExecutable;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Resistor.WPF.ViewModels.Visions
{
    public class VisionMonitorWallViewModel:BindableBase
    {


        public MachineCoreService _CoreService { get; set; }
        private readonly IEventAggregator _eventAggregator;
       
        private IRegionManager _regionManager;

        //通过相机名字获得当前相机的信息

        public CameraInfo _CurCamera { get; set; }
        public LedLightController _cameraLight { get; set; }
        public DynamicCameraViewModel CurCameraVM { get; }
        private readonly SettingDialogService _settingdialogService;
        private readonly IContainerProvider _containerProvider;
        public VisionMonitorWallViewModel(MachineCoreService CoreService, IEventAggregator eventAggregator, IRegionManager regionManager, SettingDialogService settingdialogService, IContainerProvider containerProvider)

        {
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _CoreService = CoreService;
            _settingdialogService = settingdialogService;
            _containerProvider = containerProvider;

            //CameraVMs = new ObservableCollection<DynamicCameraViewModel>();
            CameraDoubleClickCommand = new DelegateCommand<DynamicCameraViewModel>(OnCameraDoubleClick);
            InitCameraList();
            // 根据相机数量计算行列
            UpdateGridSize();
            // 初始均分布局
            UpdateLayout();

            _eventAggregator.GetEvent<ToggleFullScreenEvent>().Subscribe(OnToggleFullScreenRequest);

        }

        private void OnToggleFullScreenRequest(DynamicCameraViewModel camera)
        {
            // 这里的逻辑与之前的双击命令一致
            if (_zoomedCamera == camera)
                _zoomedCamera = null;   // 缩小
            else
                _zoomedCamera = camera; // 放大

            UpdateLayout(); // 更新所有相机的布局属性
        }


        // 相机集合
        public ObservableCollection<DynamicCameraViewModel> CameraVMs
        {
            get => _CameraVMs;
            set => SetProperty(ref _CameraVMs, value);
        }
        private ObservableCollection<DynamicCameraViewModel> _CameraVMs = new ObservableCollection<DynamicCameraViewModel>();
      
        
        // 当前被放大的相机（null 表示均分模式）
        private DynamicCameraViewModel _zoomedCamera;
        public DynamicCameraViewModel ZoomedCamera
        {
            get => _zoomedCamera;
            set => SetProperty(ref _zoomedCamera, value);
        }

        // 双击命令
        public DelegateCommand<DynamicCameraViewModel> CameraDoubleClickCommand { get; }

        //初始化相机列表
        private void InitCameraList()
        {
            // 初始化相机列表
            var cameraInfos = _CoreService.GetMachineConfig().CameraInfos;
            foreach (var cameraInfo in cameraInfos)
            {

                if ((!cameraInfo.CameraName.Contains("旁轴"))&& (!cameraInfo.CameraName.Contains("观墨")))
                {


                    var light = _CoreService.GetMachineConfig().LedLightDatas
                        .FirstOrDefault(x => x.LightAddr.Description == $"{cameraInfo.CameraName}光源");

                    var cameraVM = new DynamicCameraViewModel(
                        cameraInfo,
                        _CoreService,
                        _eventAggregator,
                        _settingdialogService,
                        _containerProvider,
                        light);

                    CameraVMs.Add(cameraVM);
                }
                //UpdateLayout();
            }

        }

        private void OnCameraDoubleClick(DynamicCameraViewModel camera)
        {
            if (ZoomedCamera == null)
            {
                // 无放大 -> 放大当前相机
                ZoomedCamera = camera;
            }
            else if (ZoomedCamera == camera)
            {
                // 已放大且双击的是同一个相机 -> 缩小
                ZoomedCamera = null;
            }
            // 如果双击其他相机，可以忽略，也可以切换到新相机（根据需求调整）

           
        }


        #region   动态行列

        private int _gridRows;
        public int GridRows
        {
            get => _gridRows;
            set => SetProperty(ref _gridRows, value);
        }

        private int _gridColumns;
        public int GridColumns
        {
            get => _gridColumns;
            set => SetProperty(ref _gridColumns, value);
        }

        private void UpdateGridSize()
        {
            int count = CameraVMs.Count;
            if (count == 0)
            {
                GridRows = 1;
                GridColumns = 1;
                return;
            }

            // 计算列数：向上取整的平方根
            int cols = (int)Math.Ceiling(Math.Sqrt(count));
            // 行数：确保行数 * 列数 >= 相机数量
            int rows = (int)Math.Ceiling((double)count / cols);
            GridRows = rows;
            GridColumns = cols;
        }

        #endregion
        private void UpdateLayout()
        {
             int gridRows = GridRows;   // 固定行数，可根据相机数量动态计算，但为简单先固定
             int gridCols = GridColumns;

            int total = CameraVMs.Count;

            //均分模式
            for (int i = 0; i < total; i++)
            {
                var cam = CameraVMs[i];
                if (ZoomedCamera == null)
                {
                    // 均分模式：按顺序放入网格
                    cam.Row = i / gridCols;
                    cam.Column = i % gridCols;
                    cam.RowSpan = 1;
                    cam.ColumnSpan = 1;
                    cam.Visibility = Visibility.Visible;
                }
                else
                {
                    if (cam == ZoomedCamera)
                    {
                        // 放大的相机占满整个网格
                        cam.Row = 0;
                        cam.Column = 0;
                        cam.RowSpan = gridRows;
                        cam.ColumnSpan = gridCols;
                        cam.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        // 其他相机隐藏
                        cam.Visibility = Visibility.Collapsed;
                    }
                }
            }
        }
    }
}
