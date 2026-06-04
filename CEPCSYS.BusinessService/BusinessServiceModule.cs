


using CEPCSYS.BusinessService.Interfaces;
using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.BusinessService.Services;
using CEPCSYS.BusinessService.Services.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;

using Prism.Ioc;
using Prism.Modularity;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService
{
    [Module(ModuleName = "BusinessServiceModule")]
    public class BusinessServiceModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            //throw new NotImplementedException();
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //containerRegistry.RegisterSingleton<ICNLog, CNLog>();
            //containerRegistry.RegisterSingleton<IHardwareFactory, HardwareFactory>();
            //containerRegistry.RegisterSingleton<IHardwareLogger, HardwareLogger>();
            //containerRegistry.RegisterSingleton<IDataHelperService, JsonDataService>();
            //containerRegistry.RegisterSingleton<IErrorManagerService, ErrorManagerService>();
            containerRegistry.RegisterSingleton<IBusinessManage, BusinessManage>();
            containerRegistry.RegisterSingleton<ICameraOperationService,CameraOperationService>();
            containerRegistry.RegisterSingleton<ICNCOperationService,CNCOperationService>();
            containerRegistry.RegisterSingleton<IHeatOperationService,HeatOperationService>();
            containerRegistry.RegisterSingleton<IInkjetOperationService,InkjetOperationService>();
            containerRegistry.RegisterSingleton<ILaserRangerOperationService, LaserRangerOperationService>();
            containerRegistry.RegisterSingleton<ILedLightOperationService,LedLightOperationService>();
            containerRegistry.RegisterSingleton<IPiezoValveOperationService,PiezoValveOperationService>();
            containerRegistry.RegisterSingleton<IPLCOperationService,PLCOperationService>();
            containerRegistry.RegisterSingleton<ISensorOperationService,SensorOperationService>();
            containerRegistry.RegisterSingleton<IUVLightOperationService,UVLightOperationService>();

            containerRegistry.RegisterSingleton<IElectroFluidOperationService, ElectroFluidOperationService>();
            containerRegistry.RegisterSingleton<IAerosolOperationService, AerosolOperationService>();
            containerRegistry.RegisterSingleton<IImageProcessingService, ImageProcessingService>();
            containerRegistry.RegisterSingleton<IGeometryProcessingService, GeometryProcessingService>();



        }
    }
}
