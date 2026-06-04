
using Accessibility;
using CEPCSYS.BusinessService.Interfaces;
using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.BusinessService.Services;
using CEPCSYS.BusinessService.Services.Hardware;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.Enums;

using Prism.Events;
using Prism.Ioc;
using System.Reflection.Metadata;



namespace CEPCSYS.Application
{
    public class MachineCoreService
    { 
        IContainerProvider _containerProvider;

        public MachineConfig _CurMachineConfig;

        #region 业务服务

        public IBusinessManage _BusinessManage;
       
        public ICameraOperationService _CameraOperationService;
        public ICNCOperationService _CNCOperationService;
        public IHeatOperationService _HeatOperationService;
        public IInkjetOperationService _InkjetOperationService;
        public ILaserRangerOperationService _LaserRangerOperationService;
        public ILedLightOperationService _LedLightOperationService;
        public IPiezoValveOperationService _PiezoValveOperationService;
        public IPLCOperationService _PLCOperationService;
        public ISensorOperationService _SensorOperationService;
        public IUVLightOperationService _UVLightOperationService;
        public IElectroFluidOperationService _ElectroFluidOperationService;

        public IAerosolOperationService _AerosolOperationService;
        public IEventAggregator _eventAggregator;
        #endregion

        public IImageProcessingService _ImageProcessingService;
        public IGeometryProcessingService _GeometryProcessingService;
        public MachineCoreService(IContainerProvider containerProvider, ICameraOperationService cameraOperationService,
            ICNCOperationService cNCOperationService,
            IHeatOperationService heatOperationService,
            IInkjetOperationService inkjetOperationService,
            ILaserRangerOperationService laserRangerOperationService,
            ILedLightOperationService ledLightOperationService,
            IPiezoValveOperationService piezoValveOperationService,
            IPLCOperationService pLCOperationService,
            ISensorOperationService sensorOperationService,
            IUVLightOperationService uVLightOperationService,
            IElectroFluidOperationService electroFluidOperationService,
            
            IAerosolOperationService aerosolOperationService
            , IImageProcessingService imageProcessingService,
            IGeometryProcessingService geometryProcessingService
            )
        {

            _containerProvider = containerProvider;
             _BusinessManage= _containerProvider.Resolve<IBusinessManage>();
            _eventAggregator = containerProvider.Resolve<IEventAggregator>();
              _CurMachineConfig = _BusinessManage.GetMachineConfig();
            _CameraOperationService = cameraOperationService;   
            
            _CNCOperationService = cNCOperationService;
            _HeatOperationService= heatOperationService;
            _InkjetOperationService = inkjetOperationService;
            _LaserRangerOperationService = laserRangerOperationService;
            _LedLightOperationService= ledLightOperationService;
            _PiezoValveOperationService = piezoValveOperationService;
            _PLCOperationService = pLCOperationService;
            _SensorOperationService = sensorOperationService;
            _UVLightOperationService = uVLightOperationService;
            _ElectroFluidOperationService = electroFluidOperationService;
            _AerosolOperationService = aerosolOperationService;
            

            _ImageProcessingService= imageProcessingService;
            _GeometryProcessingService= geometryProcessingService;
            //_CameraOperationService = _containerProvider.Resolve<ICameraOperationService>();
            //_CNCOperationService = _containerProvider.Resolve<ICNCOperationService>();
            //_HeatOperationService = _containerProvider.Resolve<IHeatOperationService>();
            //_InkjetOperationService = _containerProvider.Resolve<IInkjetOperationService>();
            //_LaserRangerOperationService = _containerProvider.Resolve<ILaserRangerOperationService>();
            //_LedLightOperationService = _containerProvider.Resolve<ILedLightOperationService>();
            //_PiezoValveOperationService = _containerProvider.Resolve<IPiezoValveOperationService>();
            //_PLCOperationService = _containerProvider.Resolve<IPLCOperationService>();
            //_SensorOperationService = _containerProvider.Resolve<ISensorOperationService>();
            //_UVLightOperationService = _containerProvider.Resolve<IUVLightOperationService>();
            //_ElectroFluidOperationService = _containerProvider. Resolve<IElectroFluidOperationService>();
            //_AerosolOperationService = _containerProvider.Resolve<IAerosolOperationService>();
            cncModule = _CurMachineConfig.HardwareModules.FirstOrDefault(x => x.Type == HardwareTypeEnum.CNC);
             plcModule = _CurMachineConfig.HardwareModules.FirstOrDefault(x => x.Type == HardwareTypeEnum.PLC);

            _BusinessManage.InitMachine();

            //Init();
        }
        public HardwareModule cncModule;
        public HardwareModule plcModule;
        public MachineConfig ReloadMachineConfig()
        {
            var config = _BusinessManage.ReloadMachineConfig();
            _BusinessManage.InitMachine();
            return config;
        }
        public MachineConfig GetMachineConfig()
        {
            return _BusinessManage.GetMachineConfig();
        }
        public async Task<bool> ReConnect(HardwareModule module)
        {
           return  await _BusinessManage.Initialize(module);
        }


        public async Task Init()
        {
            var modules = _BusinessManage.GetMachineConfig().HardwareModules;
            for (int i = 0 ; i < modules.Count; i++)
            {
                var module = modules[i];
                await Task.Run(() => _BusinessManage.Initialize(module)); 
                // 更新进度并发布事件（由于 ThreadOption.UIThread，可以直接在这里发布）
                //var progress = new ProgressInfo
                //{
                //    Current = i + 1,
                //    Total = modules.Count,
                  
                //};
                //_eventAggregator.GetEvent<ConnectProgressUIEvent>().Publish(progress);
            }
        }

        public bool SendData(CommunicateData CurHardwareAddr, object value)
        {
            try
            {
                switch (_BusinessManage.GetMachineConfig().Type)
                {
                    case "5X_S":
                    case "5X_原理机":
                        //var cncModule = _CurMachineConfig.HardwareModules.FirstOrDefault(x => x.Type == HardwareTypeEnum.CNC);
                        return _CNCOperationService.SendData(cncModule.HardwareId,CurHardwareAddr, value);

                    case "5X_M":
                    case "5X_L":
                    case "5X_29":
                        return _PLCOperationService.SendDB(plcModule.HardwareId,CurHardwareAddr.HardwareAddrCode, value, CurHardwareAddr.DataType);


                    default:
                        return false;

                }
            }
            catch (Exception)
            {

                return false;
            }

        }
        public bool SendDataToCNC(CommunicateData CurHardwareAddr, object value)
        {
            try
            {
                
                        var cncModule = _BusinessManage.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.Type == HardwareTypeEnum.CNC);
                        return _CNCOperationService.SendData(cncModule.HardwareId, CurHardwareAddr, value);

            }
            catch (Exception)
            {

                return false;
            }

        }

        public Tuple<bool, object> GetCurCNCMode()
        {
            try
            {
                var addr = _BusinessManage.GetMachineConfig().CNCModeAddr;
                string curMachineType = _CurMachineConfig.Type;
                switch (curMachineType)
                {
                    case "5X_S":
                    case "5X_原理机":
                        var cncModule = _BusinessManage.GetMachineConfig().HardwareModules.
                            FirstOrDefault(x => x.Type == HardwareTypeEnum.CNC);
                        var res = _CNCOperationService.GetMode(cncModule.HardwareId);
                     
                        if (res < 0)
                        { 
                            return new Tuple<bool, object>(false, res);
                        }
                        else
                        {
                            return new Tuple<bool, object>(true, res);
                        }
                    case "5X_M":
                    case "5X_L":
                        var plcModule = _BusinessManage.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.Type == HardwareTypeEnum.PLC);
                        //var res1 = Convert.ToInt32(_PLCOperationService.ReadDB(plcModule.HardwareId, addr.HardwareAddrCode, addr.DataType,));

                        return new Tuple<bool, object>(true, 0);


                    default:
                        return new Tuple<bool, object>(false, -1);

                }
            }
            catch (Exception ex) { return new Tuple<bool, object>(false, -1); }
        }
    }
}
