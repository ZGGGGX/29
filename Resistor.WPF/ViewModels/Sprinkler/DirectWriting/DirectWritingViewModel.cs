
using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.DTOs.RecipeDataModel;
using CEPCSYS.SharedKernel.Events;
using CEPCSYS.SharedKernel.Extensions;
using Resistor.WPF.Services;
using Resistor.WPF.Services.CameraFactory;
using Resistor.WPF.Services.DeviceConfig;
using Resistor.WPF.ViewModels.Visions.Cameras;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System.Security.RightsManagement;


namespace Resistor.WPF.ViewModels.Sprinkler.DirectWriting
{
    class DirectWritingViewModel : BindableBase, INavigationAware
    {
        public MachineCoreService _CoreService;
        private IEventAggregator _eventAggregator;
        private bool _isMonitoring;

        private Workstation _curWorkstation;//从导航参数获得的
        private DirectWritePrintHead _curHead;
        private readonly IRegionManager _regionManager;
        private readonly IDialogService _dialogService;



        public CameraInfo _CurCamera { get; set; }
        private DynamicCameraViewModel _CurCameraVM;
        public DynamicCameraViewModel CurCameraVM
        {
            get => _CurCameraVM;
            set => SetProperty(ref _CurCameraVM, value);
        }
        private readonly IDeviceFeatureService _deviceFeature;
        public ICameraViewModelFactory _cameraViewModelFactory { get; set; }
        public DirectWritingViewModel(MachineCoreService CoreService, IEventAggregator eventAggregator, 
            IRegionManager regionManager, IContainerProvider containerProvider, SettingDialogService settingDialogService
            , IDeviceFeatureService deviceFeature, IDialogService dialogService,ICameraViewModelFactory cameraViewModelFactory)
        {
            _eventAggregator = eventAggregator;
            _CoreService = CoreService;
            _deviceFeature = deviceFeature;
            _regionManager = regionManager;
            _cameraViewModelFactory = cameraViewModelFactory;
            _dialogService = dialogService;
            var machineType=_CoreService.GetMachineConfig().Type;
            // 初始化时创建UsbCameraView实例
            if (machineType == "5X_29")
            {
                _CurCamera = _CoreService.GetMachineConfig().CameraInfos.FirstOrDefault(x => x.CameraName == "USB相机1");

                //创建相机的动态View ViewModel
                CurCameraVM = new DynamicCameraViewModel(_CurCamera, CoreService, eventAggregator, settingDialogService,containerProvider);
            }

            //压强相关
            InitializePressureCommand();

            InitRecipeCommand();
            ZXPBModeCommand = new DelegateCommand<bool?>(ZXPBMode);
            //InitAndRefreshUIData();
            //后台采集完所有数据后，更新UI
            _eventAggregator.GetEvent<PlcDataUpdateEvent>().Subscribe(InitAndRefreshUIData);
            //_dialogService = dialogService;

            
            Init气压管理Command();
          
            SelectedModeIndexButton = new ButtonData();
            
        }

        public bool Is小曲面Visible => _deviceFeature.IsVisible("小曲面");
        public bool Is小曲面Enabled => _deviceFeature.IsEnabled("小曲面");

        #region 直写回抽

        public DelegateCommand<bool?> ZXPBModeCommand { get; set; }
        private bool _isZXPBModeOnSwitch;
        public bool IsZXPBModeOnSwitch
        {
            get => _isZXPBModeOnSwitch;
            set => SetProperty(ref _isZXPBModeOnSwitch, value);
        }
        private void ZXPBMode(bool? ischecked)
        {
            if (ischecked.HasValue)
            {
                if (ischecked.Value)
                {


                    if (_CoreService.SendData(_CoreService.GetMachineConfig().ZXPumpBackModeAddr, 1))
                    {
                        Growl.Success("直写回抽开启成功");
                    }
                    else
                    {
                        Growl.Warning("直写回抽开启失败");
                        IsZXPBModeOnSwitch = false;
                    }
                }
                else
                {
                    if (_CoreService.SendData(_CoreService.GetMachineConfig().ZXPumpBackModeAddr, 0))
                    {
                        Growl.Success("直写回抽关闭成功");
                    }
                    else
                    {
                        Growl.Warning("直写回抽关闭失败");
                        IsZXPBModeOnSwitch = true;

                    }
                }
            }

        }
        #endregion
        #region 气压管理部分是否可用

        public bool _is气压管理Enabled;
        public bool Is气压管理Enabled { get => _is气压管理Enabled; set => SetProperty(ref _is气压管理Enabled, value); }

        private void Init气压管理Command()
        {
            string curMachineType = _CoreService.GetMachineConfig().Type;
            switch (curMachineType)
            {
                case "5X_S":

                    Is气压管理Enabled = false;
                    break;
                case "5X_M":
                case "5X_29":
                    Is气压管理Enabled = true;
                    break;
            }
        }
        #endregion
        public void InitAndRefreshUIData()
        {
            //从数据实体更新
            InitAllFileds();
        }
        /// <summary>
        /// 自动比较字段变化并通知UI更新
        /// </summary>
        /// <param name="e"></param>
        private void OnPlcDataUpdated()
        {

        }
        #region 页面导航


        private string _header;
        public string Header
        {
            get => _header;
            set => SetProperty(ref _header, value);
        }
        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            //return true;
            return false;

        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
           
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            //从导航参数中获取工位信息
            _curWorkstation = navigationContext.Parameters["curworkstation"] as Workstation;
            //初始化视图数据
            // 设置自定义 Header
            Header = _curWorkstation.StationName + "--" + _curWorkstation.WorkHeadName + _curWorkstation.WorkHeadNo;
            //获取当前工位特定的打印头（直写）
            _curHead = _CoreService._BusinessManage. GetWorkHead<DirectWritePrintHead>(_curWorkstation);
            _CurCamera = _CoreService.GetMachineConfig().CameraInfos.FirstOrDefault(x => x.CameraName == $"旁轴相机{_curWorkstation.StationIndex}");
            if (_CurCamera != null)
            {
                //Is旁轴相机Visible = true;


                CurCameraVM = _cameraViewModelFactory.GetOrCreateCameraViewModel(_CurCamera.HardwareId);
            }
            InitAllFileds();

            
        }
      
        #endregion
   

        #region 压强相关  1、模式选择 2、压强设置 3、开启，关闭打印头

        #region 1、字段
        //正常模式页面
        private float _inputPPValue;
        private float _inputNPValue;
        private float _showPPMpa;
        private float _showNPMpa;
        private float _curPPValue;
        private float _curNPValue;

        public float CurPPValue
        {
            get => _curPPValue;
            set => SetProperty(ref _curPPValue, value);
        }
        public float CurNPValue
        {
            get => _curNPValue;
            set => SetProperty(ref _curNPValue, value);
        }

        public float InputPPValue
        {
            get => _inputPPValue;//通过属性访问字段 安全
            set => SetProperty(ref _inputPPValue, value);//因为字段用实体类的属性初始化的，订阅更新事件，自动更新
        }
        public float InputNPValue
        {
            get => _inputNPValue;
            set => SetProperty(ref _inputNPValue, value);
        }
        public float ShowPPMpa
        {
            get => _showPPMpa;//通过属性访问字段 安全
            set => SetProperty(ref _showPPMpa, value);//因为字段用实体类的属性初始化的，订阅更新事件，自动更新
        }

        public float ShowNPMpa
        {
            get => _showNPMpa;
            set => SetProperty(ref _showNPMpa, value);
        }


        private float _minPPValue;
        private float _minNPValue;
        private float _maxPPValue;
        private float _maxNPValue;
        
        private bool _switchValue;



        #endregion
        public ButtonData SelectedModeIndexButton { get; set; }
        
        



        private int _operatorModeValue;
        public int SelectedModeIndex
        {
            get => _operatorModeValue; set => SetProperty(ref _operatorModeValue, value);
        }
        private bool _isOnSwitch;
        public bool IsOnSwitch
        {
            get => _isOnSwitch;
            set => SetProperty(ref _isOnSwitch, value);
        }
        #region 2、绑定到UI的属性

        public float MinPPValue
        {
            get => _minPPValue;
            set => SetProperty(ref _minPPValue, value);
        }

        public float MinNPValue
        {
            get => _minNPValue; set => SetProperty(ref _minNPValue, value);
        }

        public float MaxPPValue
        {
            get => _maxPPValue; set => SetProperty(ref _maxPPValue, value);
        }

        public float MaxNPValue
        {
            get => _maxNPValue; set => SetProperty(ref _maxNPValue, value);
        }

        //public int OPeratorModeValue
        //{
        //    get => _operatorModeValue; set => SetProperty(ref _operatorModeValue, value);
        //}

        public bool SwitchValue
        {
            get => _switchValue; set => SetProperty(ref _switchValue, value);
        }
        #endregion

        bool issucced = true;
        #region  3、初始化字段 <用（打印头的）实体属性 >
        private void InitAllFileds()
        {
            if (_curHead != null)
            {
                try
                {

                    if (issucced)
                    {
                        _inputPPValue = Convert.ToSingle(_curHead.PPressureSVAddr.CurrentValue);
                        _inputNPValue = Convert.ToSingle(_curHead.NPressureSVAddr.CurrentValue);
                        issucced = false;
                    }


                    CurPPValue = Convert.ToSingle(_curHead.PPressurePVAddr.CurrentValue);
                    CurNPValue = Convert.ToSingle(_curHead.NPressurePVAddr.CurrentValue);

                    ShowPPMpa = CurPPValue / 1000;
                    ShowNPMpa = CurNPValue / 1000;

                    //MinPPValue = (float)_curHead.MinSafePPressureAddr.CurrentValue;
                    //MinNPValue = (float)_curHead.MinSafeNPressureAddr.CurrentValue;
                    //MaxPPValue = (float)_curHead.MaxSafePPressureAddr.CurrentValue;
                    //MaxNPValue = (float)_curHead.MaxSafeNPressureAddr.CurrentValue;

                    SelectedModeIndex = Convert.ToInt32(_curHead.OperaterModeAddr.CurrentValue);
                    SelectedModeIndexButton.SetValue(Convert.ToInt32(_curHead.OperaterModeAddr.CurrentValue));
                    SelectedModeIndex = SelectedModeIndexButton.data;
                    SwitchValue = (bool)_curHead.SwitchAddr.CurrentValue;


                }
                catch (Exception)
                {

                    throw;
                }
            }
        }
        #endregion
        #region 4、命令
        //1、模式选择
        public DelegateCommand ModeSelectedCommand { get; set; }
        //2、设置压强
        public DelegateCommand SetPPressureCommand { get; set; }
        public DelegateCommand SetNPressureCommand { get; set; }
        //3、打印开关
        public DelegateCommand<bool?> SwitchSelectedCommand { get; set; }
        #endregion
        private void OnSwitchSelected(bool? isChecked)
        {
            if (!isChecked.HasValue)
                return;
            if (isChecked.Value)
            {
                if (_CoreService.SendData(_curHead.SwitchAddr, true))
                {
                    Growl.Success("开启成功");
                }
                else
                {
                    Growl.Warning("开启失败");
                    IsOnSwitch = false;
                }
            }
            else
            {
                if (_CoreService.SendData(_curHead.SwitchAddr, false))
                {
                    Growl.Success("关闭成功");
                }
                else
                {
                    Growl.Warning("关闭失败");
                    IsOnSwitch = true;
                }
            }
        
        }

        #region 5、委托--初始化命令

        private void InitializePressureCommand()
        {
            ModeSelectedCommand = new DelegateCommand(ModeSelected);

            SetPPressureCommand = new DelegateCommand(OnSetPPressure);

            SetNPressureCommand = new DelegateCommand(OnSetNPressure);
            SwitchSelectedCommand = new DelegateCommand<bool?>(OnSwitchSelected);
        }
        private void OnSetPPressure()
        {

                if (_CoreService.SendData(_curHead.PPressureSVAddr, InputPPValue))
                {
                    
                    Growl.Success("设置正压成功");
                }
                else
                { 
                    Growl.Warning("设置正压失败");
                }

            }
        private void OnSetNPressure()
        {


            if (_CoreService.SendData(_curHead.NPressureSVAddr, InputNPValue))
            {
                Growl.Success("设置负压成功");
            }
            else
            {
                Growl.Warning("设置负压失败");
            }

        }

        private void ModeSelected()
        {
            SelectedModeIndexButton.SetSendData(SelectedModeIndex);
            if (_CoreService.SendData(_curHead.OperaterModeAddr, Convert.ToInt16(SelectedModeIndex)))
            {    
                Growl.Success("模式切换成功");
            }
            else
            {
                Growl.Warning("模式切换失败");
            }
        }

        #endregion

        #endregion

        #region 配方

        private DirectRecipe _currentRecipe = new DirectRecipe();
        public DirectRecipe CurrentRecipe
        {
            get => _currentRecipe;
            set => SetProperty(ref _currentRecipe, value);
        }
        public DelegateCommand SaveRecipeCommand { get; set; }
        public DelegateCommand ManageRecipeCommand { get; set; }
        private void InitRecipeCommand()
        {

            _eventAggregator.GetEvent<ExportRecipeEvent>().Subscribe(OnRecipeImported);
            SaveRecipeCommand = new DelegateCommand(OnSaveRecipe);

            ManageRecipeCommand = new DelegateCommand(OnManageRecipe);
        }

        private void OnManageRecipe()
        {
            DialogParameters param = new DialogParameters();//向对话框传递参数
            param.Add("targetType", typeof(DirectRecipe));
            _dialogService.ShowDialog("RecipeManagementView", param, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    // 这里不需要再通过参数获取选中的配方，因为导入操作通过事件直接推送
                    // 可做一些后续处理（如刷新列表等）
                }
            });

        }

        private void OnSaveRecipe()
        {
            DialogParameters param = new DialogParameters();
            CurrentRecipe.PrintPPressure = InputPPValue;

            CurrentRecipe.PumpBackNPressure = InputNPValue;

            param.Add("recipe", CurrentRecipe);
            _dialogService.ShowDialog("RecipeSaveView", param, result =>
            {
                if (result.Result == ButtonResult.OK)
                {
                    // 保存成功，可刷新或提示
                }
            });

        }
        private void OnRecipeImported(IRecipeData recipe)
        {
            // 检查是否为 InkjetRecipe 类型
            if (recipe is DirectRecipe directRecipe)
            {
                CurrentRecipe = directRecipe;
                InputPPValue =CurrentRecipe.PrintPPressure ;

                InputNPValue =CurrentRecipe.PumpBackNPressure ;
                Growl.Success("配方导入成功");
                OnSetPPressure();
                OnSetNPressure();

            }
            else
            {
                Growl.Warning("导入的配方类型不匹配");
            }
        }
        #endregion


    }


}

