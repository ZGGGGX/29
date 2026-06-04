using Resistor.WPF.Services;
using Resistor.WPF.Services.CameraFactory;
using Resistor.WPF.Services.DeviceConfig;
using Resistor.WPF.Services.UserMode;
using Resistor.WPF.ViewModels.Visions.Cameras;
using Resistor.WPF.Views.Admin;
using Resistor.WPF.Views.CleanStation;
using Resistor.WPF.Views.CNCHelper;
using Resistor.WPF.Views.CNCHelper.Motion;
using Resistor.WPF.Views.Core;
using Resistor.WPF.Views.FaultManagement;

using Resistor.WPF.Views.Parameter;
using Resistor.WPF.Views.Sprinkler;


using Resistor.WPF.Views.Sprinkler.DirectWriting;

using Resistor.WPF.Views.Sprinkler.WorkHeadRecipeInfo;
using Resistor.WPF.Views.Visions;
using Resistor.WPF.Views.Visions.Cameras;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Resistor.WPF.Views.Visions.HoleProcess;

namespace Resistor.WPF
{
    [Module(ModuleName = "WpfModule", OnDemand = false)]
    [ModuleDependency("ApplicationModule")]
    public class WpfModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            // 提前加载KeyBoard.WPF程序集，确保XAML解析时可用
            //var assembly = Assembly.Load("KeyBoard.WPF");
        }

        public  void RegisterTypes(IContainerRegistry containerRegistry)
        {

            containerRegistry.RegisterSingleton<IAuthenticationService, AuthenticationService>();

            containerRegistry.RegisterForNavigation<ExternalEquipmentView>();

            containerRegistry.RegisterForNavigation<FaultManagementView>();

    

            containerRegistry.RegisterForNavigation<ParameterView>();
            // 注册设备特性服务（单例）
            containerRegistry.RegisterSingleton<IDeviceFeatureService, DeviceFeatureService>();
            containerRegistry.RegisterSingleton<ICameraViewModelFactory, CameraViewModelFactory>();
            containerRegistry.RegisterSingleton<IUserModeService, UserModeService>();
            containerRegistry.RegisterForNavigation<DirectWritingView>();
            
     
            containerRegistry.RegisterForNavigation<VisionMonitorWallView>();
            containerRegistry.RegisterForNavigation<HoleProcessView>();

            containerRegistry.RegisterForNavigation<MarkPointView>();

            containerRegistry.RegisterForNavigation<FillHoleView>();

            containerRegistry.RegisterForNavigation<VisionCalibrationView>();









            containerRegistry.RegisterForNavigation<RecipeSaveView>();
            containerRegistry.RegisterForNavigation<RecipeManagementView>();

         
            containerRegistry.RegisterForNavigation<CleanStationView>();
            containerRegistry.RegisterForNavigation<SprinklerManagementView>();
            containerRegistry.RegisterForNavigation<CNCHelperView>();
            containerRegistry.RegisterForNavigation<RtcpView>();
           
            //containerRegistry.RegisterForNavigation<NumberInputView>(); 
           

            
            containerRegistry.RegisterForNavigation<CNCFileManageView>();

            


            containerRegistry.RegisterForNavigation<PosCalibrationView>();
            containerRegistry.RegisterForNavigation<QuickMoveView>();
            containerRegistry.RegisterForNavigation<CoordinateControlView>();
            containerRegistry.RegisterForNavigation<MotionView>();
           

            

            // 注册为导航视图（如果DynamicCameraView是一个完整的页面）
            containerRegistry.RegisterForNavigation<DynamicCameraView>();


           


            containerRegistry.RegisterSingleton<AppDbContext>();
            //containerRegistry.RegisterSingleton<IAuthenticationService, AuthenticationService>();
            containerRegistry.RegisterForNavigation<LoginDialogView>();

            // 注册对话框View
            containerRegistry.RegisterForNavigation<SettingDialog>();

            // 为每种类型注册对话框                                               
            // 注册具体类型的 ViewModel
            containerRegistry.RegisterDialog<IntSettingDialog, IntSettingDialogViewModel>("IntSettingDialog");
            containerRegistry.RegisterDialog<FloatSettingDialog, FloatSettingDialogViewModel>("FloatSettingDialog");
            //containerRegistry.RegisterDialog<SettingDialog, DoubleSettingDialogViewModel>("DoubleSettingDialog");
        }   

       
    }
}
