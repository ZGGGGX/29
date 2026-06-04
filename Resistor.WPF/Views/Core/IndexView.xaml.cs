using CEPCSYS.Application;
using Prism.Ioc;
using Prism.Regions;
using System.Windows;
using System.Windows.Controls;

namespace Resistor.WPF.Views.Core
{
    /// <summary>
    /// IndexView.xaml 的交互逻辑
    /// </summary>
    public partial class IndexView : Window
    {
        private IContainerProvider _containerProvider;
        public IndexView(IContainerProvider containerProvider)
        {
            InitializeComponent();
            _containerProvider = containerProvider;



            btnMin.Click += (s, e) =>
            {
                this.WindowState = WindowState.Minimized;
            };

            

            btnClose.Click += (s, e) =>
            {
                this.Close();

                // 1. 先杀掉Shell进程
                KillProcessByName("Resistor.Shell");

                // 2. 杀掉当前WPF进程
                // 强制终止当前进程
                System.Diagnostics.Process.GetCurrentProcess().Kill();
              
            };


            //btnMax.Click += (s, e) =>
            //{
            //    if (this.WindowState == WindowState.Maximized)
            //    {
            //        this.WindowState = WindowState.Normal;
            //    }
            //    else
            //    {
            //        this.WindowState = WindowState.Maximized;
            //    }
            //};


            //创建内容区域
            //var contentControl = new ContentControl();

            //获取RegionManager  //初始化导航
            var regionManager = _containerProvider.Resolve<IRegionManager>();
            // 关键：将 RegionManager 设置到 ContentControl
            RegionManager.SetRegionManager(MainRegionControl, regionManager);
            RegionManager.SetRegionManager(ExternalRegionControl, regionManager);

            ////// 添加到窗口
            ////var grid = new Grid();
            ////grid.Children.Add(MainRegionControl);
            ////this.Content = grid;

            //// 导航到默认视图
            regionManager.RequestNavigate("MainRegion", "VisionMonitorWallView");
            regionManager.RequestNavigate("ExternalEquipmentRegion", "ExternalEquipmentView");

            // 异步初始化硬件模块
            //Task.Run(() =>
            //{
            //    Task.Delay(2000);
            //    var machineCore = containerProvider.Resolve<MachineCoreService>();
            //    //machineCore.InitModule();
            //    //machineCore.InitializeMachineAsync();
            //});


        }
        private void KillProcessByName(string processName)
        {
            try
            {
                var processes = System.Diagnostics.Process.GetProcessesByName(processName);
                foreach (var process in processes)
                {
                    try
                    {
                        // 确保不是当前进程
                        if (process.Id != System.Diagnostics.Process.GetCurrentProcess().Id)
                        {
                            Console.WriteLine($"终止进程: {process.ProcessName} (PID: {process.Id})");
                            process.Kill();
                            process.WaitForExit(300); // 等待3秒
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
    }
}
