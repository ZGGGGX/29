

using CEPCSYS.Application;
using CEPCSYS.BusinessService;
using Resistor.WPF.Services;
using Resistor.WPF.Views.Core;
using Prism.DryIoc;
using Prism.Events;
using Prism.Ioc;
using Prism.Modularity;
using System.Windows;

namespace Resistor.Shell
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
    
        protected override Window CreateShell()
        {
            return null;
        }

        //protected override void OnStartup(StartupEventArgs e)
        //{
        //    base.OnStartup(e);
        //    foreach (ResourceDictionary dict in System.Windows.Application.Current.Resources.MergedDictionaries)
        //    {
        //        if (dict.Source != null)
        //            System.Diagnostics.Debug.WriteLine(dict.Source.ToString());
        //    }
        //}

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
          

            // 注册跨模块的核心服务
           
            containerRegistry.Register<IndexView>();
        }
        private IModuleCatalog md;
        protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
        {
            base.ConfigureModuleCatalog(moduleCatalog);
            md= moduleCatalog;
            
            moduleCatalog.AddModule<CEPCSYS.BusinessService.BusinessServiceModule>();
            
            moduleCatalog.AddModule<CEPCSYS.Application.ApplicationModule>();
            moduleCatalog.AddModule<Resistor.WPF.WpfModule>();

        }
        protected override async void OnInitialized()
        {
            base.OnInitialized();


            // 订阅模块加载完成事件

            //Task.Delay(1000);
            var indexWindow = Container.Resolve<IndexView>();
            // 将IndexView设为主窗口
            System.Windows.Application.Current.MainWindow = indexWindow;

            //// 订阅窗口关闭事件
            //indexWindow.Closed += (s, e) =>
            //{
            //    // Shell 应用程序退出
            //    System.Windows.Application.Current.Shutdown();
            //};
            indexWindow.Show();


           
            //var machineCore=Container.Resolve<MachineCoreService>();
            //machineCore.Init();
        }

   


    }

}
