
using CEPCSYS.Application;
using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Events;

using Resistor.WPF.Events;
using Resistor.WPF.Evnets;
using Resistor.WPF.Models;
using Resistor.WPF.Services;
using Resistor.WPF.Services.UserMode;
using Resistor.WPF.ViewModels.Admin;
using Resistor.WPF.Views.Admin;

using DryIoc;
using HandyControl.Controls;
using Prism;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Threading;



namespace Resistor.WPF.ViewModels.Core
{
    class IndexViewModel : BindableBase, INavigationAware
    {
        #region 定时器

        private DispatcherTimer timer;
        private Timer timerMonitor;
        TimeSpan timeDifference;
        DateTime Nowtime;
        
        #endregion
        IRegionManager _regionManager;
        IEventAggregator _eventAggregator;
        private ICNLog _logger;
        MachineCoreService _CoreService;
        MachineConfig _CurMachine;
        public string ExeVersion { get; set; } = $"曲面共形打印控制平台©技术支持 2.0.0";
        public SensorInfo sensor {  get; set; }
        private readonly IUserModeService _userMode;
        private SubscriptionToken _modeChangedToken;
        public IndexViewModel(MachineCoreService CoreService, IRegionManager regionManager, IEventAggregator eventAggregator, ICNLog cNLog,
            IAuthenticationService authService, IUserModeService userMode)
        {
           
            _logger = cNLog;
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _CoreService = CoreService;
             _authService= authService;
            _CurMachine=_CoreService.GetMachineConfig();
            //_CoreService.InitMachineAsync();
            _logger.Info("配置文件加载完成");
            sensor = _CurMachine.SensorInfos.FirstOrDefault(x => x.SensorName == "温湿度传感器ST");
            #region  温湿度检测
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);  // 间隔1秒

            _eventAggregator.GetEvent<ConnectProgressUIEvent>().Subscribe(OnShowProgress, ThreadOption.UIThread);
            Is进度显示Visible = true;
            timer.Tick += Timer_Tick;
            timer.Start();
            Nowtime = DateTime.Now;

            #endregion
            LoadModules();               // 初始化加载模块
            LoadWorkstations();
            _eventAggregator.GetEvent<NoticeMonitorHardwareStateEvent>().Subscribe(LoadModules, ThreadOption.UIThread);
            _eventAggregator.GetEvent<StationHaedChangedEvent>().Subscribe(FreshStationInfos);

            ModuleClickCommand = new DelegateCommand<HardwareModule>(moduleClick);
           
            #region 菜单、导航事件
            UpdateUserInfo(); 
            //初始化菜单
            //IsActiveChanged += IndexViewModel_IsActiveChanged;
            MenuBars = new ObservableCollection<MenuBar>();
            CreateMenuBar();

            // 监听权限变   化
            _authService.RoleChanged += OnRoleChanged;
            //导航命令
            NavigateCommand = new DelegateCommand<string>(Navigate);

            //订阅导航完成事件
            _eventAggregator.GetEvent<NavigationCompletedEvent>().Subscribe(OnNavigationCompleted);



            #endregion

            _eventAggregator.GetEvent<ExceptionMessageEvent>().Subscribe(OnShowExpection);


            #region // 订阅错误事件（自动切换到UI线程）
            DisplayErrorMsgCommand = new DelegateCommand(IsShowList);
           
            //普通错误
            _eventAggregator.GetEvent<CommonErrorUpdatedEvent>().Subscribe(UpdateFilteredErrors, ThreadOption.UIThread);
            #endregion
            Init急停();
            _eventAggregator.GetEvent<CNCDataUpdateEvent>().Subscribe(Init急停);
           
            //InitHeatChannel();
            //InitAdsorbChannel();
            //SetWDCommand = new DelegateCommand<HeatController>(OnSetWD);
            //Start吸附Command = new DelegateCommand<AdsorbController>(OnStart吸附);
            _userMode = userMode;
            Master模式Command = new DelegateCommand<bool?>(OnMaster模式);
            //SwitchToNormalCommand = new DelegateCommand(SwitchToNormal);
            //SwitchToMasterCommand = new DelegateCommand(SwitchToMaster);
            // 订阅模式变化
            _modeChangedToken = _eventAggregator
                .GetEvent<UserModeChangedEvent>()
                .Subscribe(OnModeChanged);
            Is外设操作Visible = false;
          
            外设SwitchCommand = new DelegateCommand<bool?>(On外设Switch);
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            Date = now.ToString("yyyy-MM-dd");
            RealTime = now.ToString("HH:mm:ss");
            count++;
            if (count == 2)
            {
                // 启动初始化，但不等待（防止多次触发）
                _eventAggregator.GetEvent<NoticeMonitorHardwareStateEvent>().Unsubscribe(LoadModules);
                //_ = Task.Run(async()=>await _CoreService.Init());
                //await Task.Run(() => _CoreService.Init());

                //LoadModules();
                //_eventAggregator.GetEvent<NoticeMonitorHardwareStateEvent>().Subscribe(LoadModules, ThreadOption.UIThread);
                // 只后台初始化，不阻塞UI
                _ = Task.Run(async () =>
                {
                    await _CoreService.Init();
                    await Task.Delay(100);
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        LoadModules();
                        _eventAggregator.GetEvent<NoticeMonitorHardwareStateEvent>().Subscribe(LoadModules, ThreadOption.UIThread);
                    });
                });
            }


            if (sensor != null)
            {
                //Temperature = Convert.ToString(await _CoreService._SensorOperationService.GetRealTimeWD(sensor.HardwareId, sensor.TemperatureAddr)) + "℃";
                //Humidity = Convert.ToString(await _CoreService._SensorOperationService.GetRealTimeSD(sensor.HardwareId, sensor.HumidityAddr)) + "%";

                _ = Task.Run(async () =>
                {
                    try
                    {
                        var wd = await _CoreService._SensorOperationService.GetRealTimeWD(sensor.HardwareId, sensor.TemperatureAddr);
                        var sd = await _CoreService._SensorOperationService.GetRealTimeSD(sensor.HardwareId, sensor.HumidityAddr);

                        // 读完再回UI线程更新
                        System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        {
                            Temperature = $"{wd}℃";
                            Humidity = $"{sd}%";
                        });
                    }
                    catch { }
                });
            }

          

        }

      





        #region 动态工位卡片
        private void FreshStationInfos(List<int> list)
        {
            //1、动态卡片
            LoadWorkstations();

        }
        private ObservableCollection<Workstation> _Workstations = new ObservableCollection<Workstation>();

        public ObservableCollection<Workstation> Workstations
        {
            get { return _Workstations; }
            set => SetProperty(ref _Workstations, value);
            
        }

  
        private void LoadWorkstations()
        {

            Workstations.Clear();
            foreach (var station in _CoreService.GetMachineConfig().Workstations)
            {
                Workstations.Add(station);
            }

        }
        #endregion












        #region 大师模式

        


        // 只读属性，用于绑定
        public UserMode CurrentMode => _userMode.CurrentMode;

        // 为了方便绑定，可以添加布尔属性
        //public bool IsNormalMode => CurrentMode == UserMode.Normal;
        //public bool IsMasterMode => CurrentMode == UserMode.Master;

        public DelegateCommand SwitchToNormalCommand { get; }
        public DelegateCommand SwitchToMasterCommand { get; }

        private void SwitchToNormal() => _userMode.SwitchToNormal();
        private void SwitchToMaster() => _userMode.SwitchToMaster();

        public DelegateCommand<bool?> Master模式Command { get; set; }
        private bool _isMaster模式OnSwitch;
        public bool IsMaster模式OnSwitch
        {
            get => _isMaster模式OnSwitch;
            set => SetProperty(ref _isMaster模式OnSwitch, value);
        }

        private void OnMaster模式(bool? ischecked)
        {
           
                if (ischecked.Value)
                {
                    _userMode.SwitchToMaster();

                
                    IsMaster模式OnSwitch = true;
                   
                }
                else
                {
                    _userMode.SwitchToNormal();
                    
                    IsMaster模式OnSwitch = false;
                 
                }

            
        
   
        }
        private void OnModeChanged(UserModeChangedEventArgs e)
        {
            // 刷新所有绑定的属性
            RaisePropertyChanged(nameof(CurrentMode));
            //RaisePropertyChanged(nameof(IsNormalMode));
            //RaisePropertyChanged(nameof(IsMasterMode));
        }

        #endregion

        #region 外设操作展示


        private bool _is外设操作Visible;

        public bool Is外设操作Visible { get => _is外设操作Visible; set => SetProperty(ref _is外设操作Visible, value); }
        // 进度显示相关属性
      
        public DelegateCommand<bool?> 外设SwitchCommand { get; set; }

        public void On外设Switch(bool? isChecked)
        {
            if (isChecked.HasValue)
            {

                if (isChecked.Value)
                {
                    Is外设操作Visible = true;
                }
                else
                {
                    Is外设操作Visible = false;
                }
            }

        }


        #endregion



        #region 进度显示覆盖


        private bool _is进度显示Visible;
     
        public bool Is进度显示Visible { get => _is进度显示Visible; set => SetProperty(ref _is进度显示Visible, value); }
        // 进度显示相关属性
        private int _currentProgress;
        public int CurrentProgress
        {
            get => _currentProgress;
            set => SetProperty(ref _currentProgress, value);
        }

        public void OnShowProgress(ProgressInfo info)
        {
            CurrentProgress = info.Current * 100 / info.Total;
            Console.WriteLine($"Progress: Current={info.Current}, Total={info.Total}, Percent={CurrentProgress}");
            if (info.Current == info.Total) {
                Task.Delay(1000);
                Is进度显示Visible = false;
            }

        }


        #endregion



        #region  管理员权限
        //1、初始化菜单
        //2、监听权限变化  管理员--显示   退出管理员--隐藏
        //3、更新用户信息

        private readonly IAuthenticationService _authService;
        private string _currentUserInfo;

        public string CurrentUserInfo
        {
            get => _currentUserInfo;
            set => SetProperty(ref _currentUserInfo, value);
        }
        public bool IsAdminMode => _authService.IsLoggedIn && _authService.CurrentRole == UserRole.Admin;
        // 切换到管理员命令
        public DelegateCommand SwitchToAdminCommand => new DelegateCommand(async () =>
        {
            await SwitchToAdminModeAsync();
        });
        public event EventHandler NavigationItemsChanged;

        // 角色变化事件处理
        private void OnRoleChanged(object sender, UserRoleChangedEventArgs e)
        {
            UpdateUserInfo();
            UpdateMenuVisibility();

            if (e.NewRole == UserRole.User)
            {
                // 退出管理员后，导航到公共页面
                NavigateToPublicView();
                Growl.Info("已退出管理员模式");
            }
        }  // 退出管理员命令
        public DelegateCommand LogoutCommand => new DelegateCommand(() =>
        {
            _authService.Logout();
            UpdateUserInfo();
            UpdateMenuVisibility();
            Navigate("VisionMonitorWallView");
            Growl.Success("已退出管理员模式");
        });



        private void NavigateToAdminView()
        {
            if (_authService.CanAccessAdmin())
            {
                // 导航到第一个管理员页面
                Navigate("ParameterView");
            }
        }

        private void NavigateToPublicView()
        {
            // 退出管理员后导航到公共页面
            Navigate("VisionMonitorWallView");
        }
        private async Task SwitchToAdminModeAsync()
        {
            if (_authService.IsLoggedIn)
            {
                // 已经是管理员，直接导航到管理员页面
                NavigateToAdminView();
            }
            else
            {
                // 显示登录对话框
                ShowLoginDialog();
            }
        }

        private void ShowLoginDialog()
        {
            try
            {
                var loginDialog = new LoginDialogView();

                // 手动创建并设置 ViewModel

                var container = Prism.Ioc.ContainerLocator.Current;

                var viewModel = container.Resolve<LoginDialogViewModel>();
                loginDialog.DataContext = viewModel;
                // 设置对话框所有者
                var mainWindow = System.Windows.Application.Current.MainWindow;
                if (mainWindow != null)
                {
                    loginDialog.Owner = mainWindow;
                    loginDialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                }
                else
                {
                    loginDialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                }

                loginDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                Growl.Warning($"打开登录对话框失败: {ex.Message}");
            }
        }

        private void OnAdminLoginSuccess(UserInfo user)
        {
            UpdateUserInfo();
            UpdateMenuVisibility();
            NavigateToAdminView();
            Growl.Success($"欢迎回来，{user.DisplayName}！");
        }

        private void UpdateUserInfo()
        {
         

            // 简化版本：只显示角色，不显示具体用户名
            CurrentUserInfo = _authService.IsLoggedIn ? "管理员" : "普通用户";
            RaisePropertyChanged(nameof(IsAdminMode));
        }

        // 新增：更新菜单选中状态的方法
        private void UpdateMenuSelection()
        {
            foreach (var menu in MenuBars)
            {
                menu.IsSelected = menu.ViewName == SelectedMenuItem;
            }
        }
        private void UpdateMenuVisibility()
        {
            // 动态更新菜单的可见性
            foreach (var menu in MenuBars)
            {
                if (IsAdminView(menu.ViewName))
                {
                    menu.IsVisible = _authService.CanAccessAdmin();
                }
                // 普通菜单保持可见
            }
        }  

        private bool IsAdminView(string viewName)
        {
            var adminViews = new[] { "ParameterView","FaultManagementView" };
            return adminViews.Contains(viewName);
        }
        void CreateMenuBar() 
        {
            //公共菜单
          
            MenuBars.Add(new MenuBar() { Icon = "\ue6b7", Name = "监控墙", ViewName = "VisionMonitorWallView", IsVisible = true }); 
            MenuBars.Add(new MenuBar() { Icon = "\ue605", Name = "参数设置", ViewName = "ParameterView", IsVisible = false });
            MenuBars.Add(new MenuBar() { Icon = "\ue610", Name = "喷头管理", ViewName = "SprinklerManagementView", IsVisible = true });
            
            MenuBars.Add(new MenuBar() { Icon = "\ue651", Name = "文件管理", ViewName = "CNCFileManageView", IsVisible = true });

           
           
            MenuBars.Add(new MenuBar() { Icon = "\ue6c6", Name = "CNC联动", ViewName = "CNCHelperView", IsVisible = true });

            MenuBars.Add(new MenuBar() { Icon = "\ue605", Name = "运动控制", ViewName = "MotionView", IsVisible = true });
            MenuBars.Add(new MenuBar() { Icon = "\ue605", Name = "Resistor视觉", ViewName = "HoleProcessView", IsVisible = true });

            //MenuBars.Add(new MenuBar() { Icon = "\ue75b", Name = "监控墙", ViewName = "VisionMonitorWallView", IsVisible = true });
            //管理员



            switch (_CurMachine.Type)
            {
                case "5X_S":
                    break;
                case "5X_M":
                case "5X_L":
                    MenuBars.Add(new MenuBar() { Icon = "\ue652", Name = "清洗功能", ViewName = "CleanStationView", IsVisible = true });
                    break;
                case "5X_29":
                    MenuBars.Add(new MenuBar() { Icon = "\ue652", Name = "清洗功能", ViewName = "CleanStationView", IsVisible = true });
                    MenuBars.Add(new MenuBar() { Icon = "\ue652", Name = "视觉采集", ViewName = "CollectionCameraView", IsVisible = true });
                    MenuBars.Add(new MenuBar() { Icon = "\ue652", Name = "视觉观测", ViewName = "ObservationCameraView", IsVisible = true });
                    break;

            }
            MenuBars.Add(new MenuBar() { Icon = "\ue75b", Name = "故障管理", ViewName = "FaultManagementView", IsVisible = false });
            //MenuBars.Add(new MenuBar() { Icon = "MonitorDashboard", Name = "公共页面", ViewName = "ShowView", IsVisible = true });
            //MenuBars.Add(new MenuBar() { Icon = "AutoMode", Name = "管理员可视", ViewName = "NotShowView", IsVisible = false });

            //MenuBars.Add(new MenuBar() { Icon = "\uec73", Name = "在线反馈", ViewName = "OnlineMonitorView", IsVisible = true });
            //MenuBars.Add(new MenuBar() { Icon = "FileDocument", Name = "文件管理", ViewName = "FileManagementView" });
            //MenuBars.Add(new MenuBar() { Icon = "BlenderOutline", Name = "IO管理", ViewName = "IOMapView" });
            //MenuBars.Add(new MenuBar() { Icon = "SitemapOutline", Name = "工艺管理", ViewName = "ProcessManagementView" });
            //MenuBars.Add(new MenuBar() { Icon = "DomeLight", Name = "固化管理", ViewName = "CuringManagementView", IsVisible = true });

            //MenuBars.Add(new MenuBar() { Icon = "\ue655", Name = "视觉采集", ViewName = "VisionCameraView", IsVisible = true });


            //MenuBars.Add(new MenuBar() { Icon = "SwapVerticalVariant", Name = "硬件通讯", ViewName = "CommunicationView" });


            //// 管理员菜单也创建，但根据权限控制可见性
            //MenuBars.Add(new MenuBar() { Icon = "Account", Name = "用户管理", ViewName = "UserManagementView" });
            //MenuBars.Add(new MenuBar() { Icon = "CogOutline", Name = "系统设置", ViewName = "SettingsView", IsVisible = _authService.CanAccessAdmin() });


            // 初始化时设置正确的可见性
            UpdateMenuVisibility();
        }


        #endregion

        #region 最后一排监控灯

        private async void moduleClick(HardwareModule module)
        {

            if (await _CoreService.ReConnect(module))
            {
                Growl.Success($"{module.Name}连接成功");
            }
            else
            {
                Growl.Warning($"{module.Name}连接失败");
            }

        }
        public DelegateCommand<HardwareModule> ModuleClickCommand { get; set; }

        // ObservableCollection自动通知UI更新
        public ObservableCollection<HardwareModule> HardwareModules { get; }
            = new ObservableCollection<HardwareModule>();


        // 加载所有硬件模块到集合中
        public void LoadModules()
        {
            HardwareModules.Clear();  // 清空现有集合
            foreach (var module in _CoreService.GetMachineConfig().HardwareModules)
            {
                //var shouldPublish = module.Name switch
                //{
                //    "USB相机1" or "USB相机2" or "观测相机1" or "观测相机2"or"采集相机" => false,
                //    _
                //=> true
                //};

                // 如果模块名称包含"相机"两个字，则shouldPublish为false
                var shouldPublish = !module.Name.Contains("相机");
                if (shouldPublish)
                {
                    HardwareModules.Add(module);
                }

            }
        }

        #endregion







        #region 温湿度
        private string _Humidity = "45%";
        public string Humidity
        {
            get { return _Humidity; }
            set { SetProperty(ref _Humidity, value); }
        }

        private string _Temperature = "25℃";
        public string Temperature
        {
            get { return _Temperature; }
            set { SetProperty(ref _Temperature, value); }
        }
        static int count = 0;

        private string _date;
        public string Date
        {
            get => _date;
            set=>SetProperty(ref _date, value);
        }
        private string _realTime;
        public string RealTime
        {
            get => _realTime;
            set => SetProperty(ref _realTime, value);
        }
      
        #endregion
        private void OnShowExpection(ExMsgEventArgs args)
        {
            Growl.Warning($"{args.Source }: {args.ExMessage}");
        }


       

    
        private CommunicateData _急停;
        public CommunicateData 急停
        {
            get => _急停;
            set => SetProperty(ref _急停, value);
        }

        public string _急停Foreground;

        public string 急停Foreground {

            get => _急停Foreground;
            set => SetProperty(ref _急停Foreground, value);

        }


        private bool myVar;

        public bool MyProperty
        {
            get { return myVar; }
            set { SetProperty(ref myVar, value); }
        }
        public bool _is急停Visible;
        public bool Is急停Visible { get => _is急停Visible; set => SetProperty(ref _is急停Visible, value); }
        private void Init急停()
        {
            string curMachineType = _CoreService.GetMachineConfig().Type;
            switch (curMachineType)
            {
                case "5X_S":
                    Is急停Visible = true;
                    急停 = _CoreService.GetMachineConfig().急停;

                    if (Convert.ToInt32(急停.CurrentValue) == 1)
                    {
                        急停Foreground = "red";
                    }
                    else
                    {
                        急停Foreground = "green";
                    }
                    break;
                case "5X_M":
                    Is急停Visible = false;
                    break;
            } 
        }
        #region 报错信息列表

        #region 字段、属性


        //是否显示所有错误列表
        private bool _isShow;
        public bool IsShow
        {
            get => _isShow;
            set => SetProperty(ref _isShow, value);
        }
        //自动更新最新的错误信息
        private string _latestErrorMsg;
        public string LatestErrorMsg
        {
            get => _latestErrorMsg;
            set => SetProperty(ref _latestErrorMsg, value);
        }
        //未处理的错误信息的数量
        private int erronum = 0;
        public int Erronum
        {
            get => erronum;
            set => SetProperty(ref erronum, value);
        }
        private void IsShowList()
        {
            IsShow = !IsShow;
        }
        //获取过滤后的错误列表
        private ObservableCollection<ErrorMessage> _filteredErrors = new ObservableCollection<ErrorMessage>();

        public ObservableCollection<ErrorMessage> FilteredErrors
        {
            get => _filteredErrors;
            set => SetProperty(ref _filteredErrors, value);
        }

        public DelegateCommand DisplayErrorMsgCommand { get; }

        #endregion
        //紧急错误
        private void OnNewUrgencyError(ErrorMessage error)
        {
            // UI线程安全操作
            _filteredErrors.Insert(0, error); // 新错误置顶显示
            if (_filteredErrors.Count > 1000)
                _filteredErrors.RemoveAt(_filteredErrors.Count - 1);
        }
        private void UpdateFilteredErrors(LinkedList<ErrorMessage> list)
        {

            FilteredErrors.Clear();
            foreach (ErrorMessage error in list)
            {
                FilteredErrors.Add(error);
            }

            Erronum = FilteredErrors.Count;
            LatestErrorMsg = list.FirstOrDefault()?.Message ?? "无错误";

        }

        #endregion

        #region 菜单、页面导航相关
        public DelegateCommand<string> NavigateCommand { get; set; }

        private void Navigate(string viewName)
        {

            // 导航到指定视图

            if (!string.IsNullOrEmpty(viewName))
            {
                _regionManager.RequestNavigate("MainRegion", viewName);
            }

            // 更新选中状态
            SelectedMenuItem = viewName;
        }



        private void OnNavigationCompleted(string viewName)
        {
            // 更新选中状态
            SelectedMenuItem = viewName;
        }

        /// <summary>
        /// 菜单
        /// </summary>
        private ObservableCollection<MenuBar> menuBars;
        public ObservableCollection<MenuBar> MenuBars
        {
            get { return menuBars; }
            set { menuBars = value; SetProperty(ref menuBars, value); }
        }
        //跟踪当前选中的菜单项，可以在用户界面上正确反映导航状态
        private string _selectedMenuItem;
        public string SelectedMenuItem
        {
            get => _selectedMenuItem;
            set
            {
                if (SetProperty(ref _selectedMenuItem, value))
                {
                    UpdateMenuSelection();  // 选中项变化时更新菜单选中状态
                }
            }
            //set => SetProperty(ref _selectedMenuItem, value);//通知UI更新
        }
       
        /// <summary>
        /// INavigationAware--具体实现
        /// </summary>
        /// <param name="navigationContext"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            //从当前View导航出去的时候触发
          
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return false;
            //释放允许重复导航进来？
            //创建新实例
            //return true;
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            //打开当前View时触发
            //_regionManager.RequestNavigate("ExternalEquipmentRegion", "ExternalEquipmentView");
        }

       
        #endregion



    }
}
