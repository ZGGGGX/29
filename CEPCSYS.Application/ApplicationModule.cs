

using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.Data.Service.Services;
using CEPCSYS.Geometry.Core;
using CEPCSYS.Geometry.Service;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.Hardware.Service.Services;
using CEPCSYS.Image.Core;
using CEPCSYS.Image.Service;
using Prism.Ioc;
using Prism.Modularity;

namespace CEPCSYS.Application
{
    [Module(ModuleName = "ApplicationModule", OnDemand = false)]
    [ModuleDependency("BusinessServiceModule")]
    public class ApplicationModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterSingleton<ICNLog, CNLog>();
            containerRegistry.RegisterSingleton<IHardwareFactory, HardwareFactory>();
            containerRegistry.RegisterSingleton<IHardwareLogger, HardwareLogger>();
            containerRegistry.RegisterSingleton<IDataHelperService, JsonDataService>();
            containerRegistry.RegisterSingleton<IErrorManagerService, ErrorManagerService>();
            containerRegistry.RegisterSingleton<MachineCoreService>();
            containerRegistry.RegisterSingleton<IErrorManagerService, ErrorManagerService>();

            containerRegistry.RegisterSingleton<IROISelector, ROISelector>();
            containerRegistry.RegisterSingleton<IPreprocessor, Preprocessor>();

            containerRegistry.RegisterSingleton<IThresholder, Thresholder>();

            containerRegistry.RegisterSingleton<IMorphologyOperator, MorphologyOperator>();

            containerRegistry.RegisterSingleton<IContourAnalyzer, ContourAnalyzer>();

            containerRegistry.RegisterSingleton<IFeatureDetector, FeatureDetector>();

            containerRegistry.RegisterSingleton<ICircleDetector, CircleDetector>();
            containerRegistry.RegisterSingleton<ICrossDetector, CrossDetector>();
            containerRegistry.RegisterSingleton<IImageConverter, ImageConverter>();


            containerRegistry.RegisterSingleton<IDxfParser, DxfParser>();
            containerRegistry.RegisterSingleton<IGeometryCalculator, GeometryCalculator>();
            containerRegistry.RegisterSingleton<IContourConnector, ContourConnector>();
            containerRegistry.RegisterSingleton<IRegionGenerator, RegionGenerator>();
            containerRegistry.RegisterSingleton<IPathGenerator, PathGenerator>();
            containerRegistry.RegisterSingleton<ISliceLayerBuilder, SliceLayerBuilder>();
            containerRegistry.RegisterSingleton<ISliceService, SliceService>();





        }
    }
}
