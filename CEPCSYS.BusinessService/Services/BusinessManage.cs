
using CEPCSYS.BusinessService.Interfaces;
using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Services
{
    public class BusinessManage : IBusinessManage
    {
        IDataHelperService _dataHelperService;
        IEventAggregator _eventAggregator;
        MachineConfig _CurMachineConfig;
        IHardwareFactory _hardwareFactory;
        #region 监控任务
        private CancellationTokenSource _monitoringCts;
        private readonly Dictionary<string, (Task Task, CancellationTokenSource Cts)> _taskDict = new();
        #endregion
        public BusinessManage(IHardwareFactory hardwareFactory, IDataHelperService dataHelperService, IEventAggregator eventAggregator)
        {

            _eventAggregator = eventAggregator;
            _dataHelperService = dataHelperService;
            _CurMachineConfig = _dataHelperService.GetMachineConfig();
            _eventAggregator.GetEvent<MonitorTaskEvent>().Subscribe(MonitorTask);
            _hardwareFactory = hardwareFactory;
        }
        public T ConvertTo<T>(object val) where T : struct
        {
            return _dataHelperService.ConvertTo<T>(val);
        }
        public MachineConfig ReloadMachineConfig()
        {
            return _dataHelperService.GetReloadMachineConfig();
        }
        public T GetWorkHead<T>(Workstation station) where T : WorkHead
        {
            return _dataHelperService.GetWorkHead<T>(station);
        }
       
        public MachineConfig GetMachineConfig()
        {
            return _dataHelperService.GetMachineConfig();
        }

        //设备 信息 初始化

        public void InitMachine()
        {
            //_logger.Info("开始初始化设备......");
            //1、加载配置文件


            //2、初始化工位和工作头
            InitWorkstationAndWorkHead();

            ////发布可采集事件 
            //_eventAggregator.GetEvent<InitMachineOverEvent>().Publish();
        }

        private readonly Dictionary<string, int> _consecutiveFailures = new();
        private const int MaxConsecutiveFailures = 3; // 可根据需要调整

        #region 异步取消 ReadDB

        private async Task<object> ReadDBWithTimeoutAsync(
    IPLCHardwareAdapter adapter,
    string address,
    DataTypeEnum dataType,
    CancellationToken cancellationToken)
        {
            //if (adapter != null ||cancellationToken!=null)
            //{
                //var res = adapter.ReadDB("DB17.DBX0.0", DataTypeEnum.Bool);
            

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(500);

            var readTask = Task.Run(() => adapter.ReadDB(address, dataType));
             

                var completedTask = await Task.WhenAny(readTask, Task.Delay(Timeout.Infinite, cts.Token));

                if (completedTask == readTask)
                {
                    // 原地址读取任务先完成，尝试获取结果
                    try
                    {
                        // 如果读取成功，直接返回结果
                        return await readTask;
                    }
                    catch
                    {
                        // 原地址读取失败（抛出异常），需要进一步检查连接
                        // 继续执行下面的健康检查逻辑
                    }
                }

                // 执行到这里说明：
                // 1. 原地址读取超时或外部取消
                // 2. 原地址读取失败（抛异常）
                // 都需要进行健康检查以确定PLC连接状态

                using var healthCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                healthCts.CancelAfter(200); // 健康检查超时稍短

                try
                {
                    var healthTask = Task.Run(() => adapter.ReadDB("DB17.DBX0.0", DataTypeEnum.Bool));
                    var healthCompleted = await Task.WhenAny(healthTask, Task.Delay(Timeout.Infinite, healthCts.Token));

                    if (healthCompleted == healthTask)
                    {
                        // 健康地址读取成功（无论返回值），说明PLC连接正常
                        // 确保健康任务没有异常（如果有异常会在此抛出）
                        await healthTask;

                        // 原地址读取失败但连接正常，抛出特定异常以便上层区分
                        Console.WriteLine($"读取地址 {address} 失败，但PLC连接正常。");
                        return 0;
                    }
                    else
                    {
                        Console.WriteLine($"读取地址 {address} 异常。");
                        // 健康地址也超时，说明PLC可能断开
                        throw new OperationCanceledException("PLC连接可能已断开（健康检查也超时）", healthCts.Token);
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // 健康检查过程中发生其他异常（如ReadDB抛出异常），也视为PLC连接异常
                    Console.WriteLine($"读取地址 {address} 异常。");
                    throw new InvalidOperationException("PLC连接异常（健康检查失败）", ex);
                }
            //}
            //else
            //{
            //    return -1;
            //}
        }
        #endregion





        #region  硬件初始化


        private void OnConnectStatusChanged(object sender, ConnectStatusChangedEventArgs e)
        {

            //1、更新UI状态--通知某些页面
            _eventAggregator.GetEvent<HardwareStateUpdateEvent>().Publish(new ConnectStatusChangedEventArgs(
                e.HardwareId,
                e.IsConnected));
            //2、监控页面 最后一排监控灯S
            _eventAggregator.GetEvent<NoticeMonitorHardwareStateEvent>().Publish();
            //2.1更新硬件的IsConnected属性
            //2.2发布事件
            _CurMachineConfig.HardwareModules.FirstOrDefault(x=>x.HardwareId == e.HardwareId).UpdateState(e.IsConnected);
            //3、断开连接释放资源，取消订阅
            if (e.IsConnected == false) {
            _hardwareFactory.GetHardwareAdapterDict()[e.HardwareId].ConnectStatusChanged -= OnConnectStatusChanged;
            //4、处理_hardwareAdaptersDict 字典，移除该硬件实例
            if (_hardwareFactory.GetHardwareAdapterDict().ContainsKey(e.HardwareId))
            {
                _hardwareFactory.GetHardwareAdapterDict().Remove(e.HardwareId, out _);

                //_logger.Info($"硬件ID {e.HardwareId} 已从字典移除");
            }
            }
            _eventAggregator.GetEvent<MonitorTaskEvent>().Publish(new MonitorTaskEventArgs(e.HardwareId));
        }

      
        public void HandleHardwareStatus(HardwareModule hardwareModule ,bool connectRes)
        {
            if (connectRes)
            {

                //1、更新IsConnected
                hardwareModule.UpdateState(true);
                //2、向Monitor界面发布硬件状态更新事件  红/绿
                _eventAggregator.GetEvent<NoticeMonitorHardwareStateEvent>().Publish();
                //3、订阅连接断开事件
                _hardwareFactory.GetHardwareAdapterDict()[hardwareModule.HardwareId].ConnectStatusChanged += OnConnectStatusChanged;
                //4、开启该硬件的监控任务
                _eventAggregator.GetEvent<MonitorTaskEvent>().Publish(new MonitorTaskEventArgs(hardwareModule.HardwareId));
            }
            else
            {
                //连接失败
                //_logger.Info($"{hardwareModule.Name}连接失败");
                hardwareModule.UpdateState(false);
                _eventAggregator.GetEvent<NoticeMonitorHardwareStateEvent>().Publish();
                if (_hardwareFactory.GetHardwareAdapterDict().ContainsKey(hardwareModule.HardwareId))
                {

                    _hardwareFactory.GetHardwareAdapterDict().Remove(hardwareModule.HardwareId, out _);

                    Console.WriteLine($"硬件ID {hardwareModule.HardwareId} 已从字典移除");
                }
            }
        }
        public static int i = 1;

        public async Task<bool> Initialize(HardwareModule hardwareModule)
        {
            if (hardwareModule.IsConnected)
                return true;

            try
            {

          
            //创建适配器
            _hardwareFactory.CreateAdapter(hardwareModule.AttributeType, 
                hardwareModule.HardwareId,
                hardwareModule.ConnectionString);

            var adapter = _hardwareFactory.GetHardwareAdapterDict()[hardwareModule.HardwareId];

            if (hardwareModule.Type == HardwareTypeEnum.Camera)
            {
                var progress1 = new ProgressInfo
                {
                    Current = i++,
                    Total = _CurMachineConfig.HardwareModules.Count,

                };
                _eventAggregator.GetEvent<ConnectProgressUIEvent>().Publish(progress1);
                return true;
            }
           
            bool res = await adapter.Connect();
            var progress = new ProgressInfo
            {
                Current = i++,
                Total = _CurMachineConfig.HardwareModules.Count,

            };
            _eventAggregator.GetEvent<ConnectProgressUIEvent>().Publish(progress);
            
            HandleHardwareStatus(hardwareModule, res);
           

            return res;
            }
            catch (Exception)
            {

                return false;
            }

        }

        #endregion
        #region 初始化工位-工作头信息
        private void InitWorkstationAndWorkHead()
        {
            _CurMachineConfig = _dataHelperService.GetMachineConfig();
            foreach (var curstation in _CurMachineConfig.Workstations)
            {
                //根据获取的枚举值，来初始化ActivePrintHead信息
                //TryParseJsonElement(curstation);
                curstation.WorkHeadType = (WorkHeadTypeEnum)curstation.WorkHeadTypeAddr.CurrentValue;

                //if(curstation.WorkHeadType == WorkHeadTypeEnum.unActive)
                //{

                //}
                //else
                //{

                
                //根据设备的工位信息  创建工作头
                curstation.ActivePrintHead = CreateWorkHead(curstation);
                //初始化工作头---由子类实现
                curstation.ActivePrintHead.Initialize(curstation);
                curstation.GasIndex = _dataHelperService.ConvertTo<GasIndexEnum>(curstation.GasIndexAddr.CurrentValue);
                curstation.WorkHeadNo = (int)curstation.WorkHeadNoAddr.CurrentValue;
                //}
            }
        }

        //创建打印头
        private WorkHead CreateWorkHead(Workstation station)
        {

            WorkHead head = null;
            //根据工作头类型创建具体的实例,
            switch (station.WorkHeadType)
            {
                case WorkHeadTypeEnum.unActive:
                    head = new UnActiveHead();
                    station.WorkHeadName = "不启用";
                    break;
                case WorkHeadTypeEnum.DirectWritePrintHead:
                    head = new DirectWritePrintHead();
                    station.WorkHeadName = "直写";
                    break;
                case WorkHeadTypeEnum.InkjetPrintHead:
                    head = new InkjetPrintHead();
                    station.WorkHeadName = "喷墨";
                    break;
                case WorkHeadTypeEnum.PiezoValvePrintHead:
                    head = new PiezoValvePrintHead();
                    station.WorkHeadName = "压电阀";
                    break;
                case WorkHeadTypeEnum.UVLight:
                    head = new UVLight();
                    station.WorkHeadName = "UV灯";
                    break;
                case WorkHeadTypeEnum.NIRLight:
                    head = new NIRLight();
                    station.WorkHeadName = "NIR灯";
                    break;
                case WorkHeadTypeEnum.LaserRangerHead:
                    head = new LaserRangerHead();
                    station.WorkHeadName = "激光测距";
                    break;
                case WorkHeadTypeEnum.ProbeHead:
                    head = new ProbeHead();
                    station.WorkHeadName = "探针";
                    break;
                case WorkHeadTypeEnum.ElectroFluidPrintHead:
                    head = new ElectroFluidPrintHead();
                    station.WorkHeadName = "电喷印";
                    break;
                case WorkHeadTypeEnum.AerosolPrintHead:
                    head = new AerosolPrintHead();
                    station.WorkHeadName = "气溶胶";
                    break;
                default:
                    break;
            }
            //设置当前工作头的公共属性(编号)
            head.HeadNo = _dataHelperService.ConvertTo<int>(station.WorkHeadNoAddr.CurrentValue);
            return head;
        }

        #endregion
        #region 重新加载配置信息

        public void ReFreshWorkstationStationConfig()
        {

            try
            {
                _CurMachineConfig = null;//清楚缓存 强制重新加载
                _CurMachineConfig = _dataHelperService.GetReloadMachineConfig();

                InitWorkstationAndWorkHead();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"重新加载机器配置失败: {ex.Message}");
                throw;

            }


        }
        #endregion




        //硬件的监控服务----PLC 轮询监控

        public void MonitorTask(MonitorTaskEventArgs args)
        {
            try
            {
                var adapter = _hardwareFactory.GetHardwareAdapterDict()[args.HardwareId];
                var module = _CurMachineConfig.HardwareModules.FirstOrDefault(x => x.HardwareId == args.HardwareId);
                if (adapter != null)
                {
                    StartMonitoringTask(module, adapter);
                }
                else
                {
                    StopMonitoringTask(args.HardwareId);
                }
            }
            catch (Exception)
            {

                return;
            }
        }


        #region 检查任务是否开启
        private bool IsTaskRunning(string hardwareId)
        {
            return _taskDict.TryGetValue(hardwareId, out var taskInfo) &&
                   !taskInfo.Task.IsCompleted;
        }
        #endregion
        #region 开启监控任务
        public void StartMonitoringTask(HardwareModule module, IHardwareAdapter adapter)
        {

            // 如果任务已存在且未完成，则不再重复启动
            if (IsTaskRunning(module.HardwareId)) return;

            var cts = new CancellationTokenSource();
            var token = cts.Token;//每个任务专用的token

            // 定义监控任务
            var task = Task.Run(async () =>
            {
                try
                {
                    while (!token.IsCancellationRequested)
                    {
                        // 根据硬件类型调用对应的监控方法
                        Task hardwareTask = module.Type switch
                        {
                            HardwareTypeEnum.PLC =>
                                StartMonitorPlcHardwareModuleAsync(_hardwareFactory.GetPLC(module.HardwareId), token),
                            HardwareTypeEnum.CNC =>
                           StartCNCCollectionAsync(_hardwareFactory.GetCNC(module.HardwareId), token),

                            _ => Task.CompletedTask // 未知类型忽略

                        };

                        try
                        {   // 等待任务完成（或抛出异常）
                            await hardwareTask;
                            //任务完成，发布该硬件 数据采集完成事件
                            OnDataUpdate(adapter);
                        }
                        catch (Exception ex)
                        {
                            StopMonitoringTask(module.HardwareId);
                            //_logger.Error(ex);
                            _eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExMsgEventArgs($"[{module.Name}] 采集数据任务异常", ex.Message));

                        }

                        await Task.Delay(200, token);
                    }
                }
                catch (TaskCanceledException ex)
                {
                    //_logger.Info($"[{hardwareModule.Name}] 监控任务已取消");

                    HandleHardwareStatus(module, false);
                    //操作字典-更新UI
                    _eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(
                        new ExMsgEventArgs($"[{module.Name}] 采集数据任务异常，监控任务已取消", ex.Message));
                }
                catch (Exception ex)
                {
                    //_logger.Error(ex);
                    _eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExMsgEventArgs($"[{module.Name}] 监控循环异常", ex.Message));
                }
            }, token);

            // 记录任务信息
            _taskDict[module.HardwareId] = (task, cts);
        }
        #endregion

        #region 一轮采集任务完成后，发布事件


        private void OnDataUpdate(IHardwareAdapter adapter)
        {
            switch (adapter)
            {
                case IPLCHardwareAdapter plcAdapter:
                    _eventAggregator.GetEvent<PlcDataUpdateEvent>().Publish();
                    break;
                default:
                    break;
            }
        }
        #endregion

        #region 停止监控任务
        private void StopMonitoringTask(string hardwareId)
        {
            if (_taskDict.Remove(hardwareId, out var taskInfo))
            {
                try
                {
                    taskInfo.Cts.Cancel();  // 触发CancellationToken
                    taskInfo.Cts.Dispose(); // 释放资源
                    // 可选：等待任务完全停止（避免资源竞争）
                    //taskInfo.Task.ContinueWith(t =>
                    //    Console.WriteLine($"[{hardwareId}] 任务已清理"));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{hardwareId}] 停止任务时发生异常: {ex.Message}");
                    taskInfo.Cts.Dispose(); // 确保无论如何都释放资源
                }
            }
        }
        #endregion

        #region 具体的监控任务


        #region PLC监控任务
        private async Task StartMonitorPlcHardwareModuleAsync(IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            _CurMachineConfig = _dataHelperService.GetMachineConfig();
            ct.ThrowIfCancellationRequested();


            switch (_CurMachineConfig.Type)
            {
                case "5X_S":
                    //急停

                    break;
                case "5X_M":
                case "5X_L":
                    //门锁
                    foreach (var doorlock in _CurMachineConfig.DoorDatas)
                    {
                        ct.ThrowIfCancellationRequested();
                        var value1 = await ReadDBWithTimeoutAsync( adapter,doorlock.门锁.HardwareAddrCode, doorlock.门锁.DataType,ct);
                      
                        //var value1 = adapter.ReadDB(doorlock.门锁.HardwareAddrCode,doorlock.门锁.DataType);
                        doorlock.门锁.UpdateValue(value1);
                        ct.ThrowIfCancellationRequested();
                        //var value2 = adapter.ReadDB(doorlock.门关.HardwareAddrCode, doorlock.门关.DataType);
                        var value2 = await ReadDBWithTimeoutAsync(adapter, doorlock.门关.HardwareAddrCode, doorlock.门关.DataType, ct);
                        doorlock.门关.UpdateValue(value2);
                    }
                    ////2.2采集所有错误相关的PLC地址数据
                    ct.ThrowIfCancellationRequested();
                    //await StartPlcErrorRegisterAsync(adapter, ct);
                    ////设备清洗信息
                    foreach (var cleanDevice in _CurMachineConfig.CleanDeviceInfos)
                    {
                        if (cleanDevice.HeadName != "喷墨打印头")
                        {
                            ct.ThrowIfCancellationRequested();
                            var val1 = adapter.ReadDB(cleanDevice.实时位置.HardwareAddrCode, cleanDevice.实时位置.DataType);
                            cleanDevice.实时位置.UpdateValue(val1);
                            ct.ThrowIfCancellationRequested();
                            var val2 = adapter.ReadDB(cleanDevice.实时速度.HardwareAddrCode, cleanDevice.实时速度.DataType);
                            cleanDevice.实时速度.UpdateValue(val2);
                            ct.ThrowIfCancellationRequested();
                            var value1 = adapter.ReadDB(cleanDevice.准备就绪.HardwareAddrCode, cleanDevice.准备就绪.DataType);
                            cleanDevice.准备就绪.UpdateValue(value1);
                            var value2 = adapter.ReadDB(cleanDevice.故障.HardwareAddrCode, cleanDevice.故障.DataType);
                            cleanDevice.故障.UpdateValue(value2);
                            var value3 = adapter.ReadDB(cleanDevice.运行中.HardwareAddrCode, cleanDevice.运行中.DataType);
                            cleanDevice.运行中.UpdateValue(value3);
                        }

                    }

                    break;
                    //default:
                    //    break;
            }


            // 每次处理工作站前先检查取消
            ct.ThrowIfCancellationRequested();
            //2.1采集工位相关的所有地址

            StartPlcWorkstationsCollectionAsync(adapter, ct);



            //清洗信息、门锁

        }
        private async Task StartPlcErrorRegisterAsync(IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            foreach (var addr in _CurMachineConfig.AllErrorMsgAddrDatas.PlcAlarmErrAddrDatas)
            {
                ct.ThrowIfCancellationRequested();
                //var value = adapter.ReadDB(addr.HardwareAddrCode, addr.DataType);
                var value = await ReadDBWithTimeoutAsync(adapter, addr.HardwareAddrCode, addr.DataType, ct);
                addr.UpdateValue(value);
            }
        }
        private async Task StartPlcWorkstationsCollectionAsync(IPLCHardwareAdapter adapter, CancellationToken ct)
        {

            //采集所有PLC地址
            foreach (var _curWorkstation in _CurMachineConfig.Workstations)
            {
                //1、采集Workstationx信息

                // 每次处理工作站前先检查取消
                ct.ThrowIfCancellationRequested();

                await StartStationCommonCollectionAsync(_curWorkstation, adapter, ct);

                //2、当前工位打印头特有的数据
                //switch (_curWorkstation.WorkHeadType)
                //{
                //    case WorkHeadTypeEnum.DirectWritePrintHead:
                //        //采集这个打印头的所有信息
                //        await StartDirectWriteHeadCollectionAsync(_dataHelperService.GetWorkHead<DirectWritePrintHead>(_curWorkstation), adapter, ct);
                //        break;
                //    case WorkHeadTypeEnum.InkjetPrintHead:
                //        await StartInkjetHeadCollectionAsync(_dataHelperService.GetWorkHead<InkjetPrintHead>(_curWorkstation), adapter, ct);
                //        break;
                //    case WorkHeadTypeEnum.PiezoValvePrintHead:
                //        await StartPiezoValveHeadCollectionAsync(_dataHelperService.GetWorkHead<PiezoValvePrintHead>(_curWorkstation), adapter, ct);
                //        break;
                //    case WorkHeadTypeEnum.UVLight:
                //        await StartUVLightCollectionAsync(_dataHelperService.GetWorkHead<UVLight>(_curWorkstation), adapter, ct);
                //        break;
                //    case WorkHeadTypeEnum.NIRLight:
                //        await StartNIRLightCollectionAsync(_dataHelperService.GetWorkHead<NIRLight>(_curWorkstation), adapter, ct);
                //        break;
                //}


                if (_curWorkstation.ActivePrintHead == null)
                {
                    // 记录日志，跳过该工位
                    Console.WriteLine($"station {_curWorkstation.StationName} ActivePrintHead is null");
                    return;
                }

                if (_curWorkstation.ActivePrintHead is DirectWritePrintHead directHead)
                {
                    await StartDirectWriteHeadCollectionAsync(directHead, adapter, ct);
                }
                else if (_curWorkstation.ActivePrintHead is InkjetPrintHead inkjetHead)
                {
                    await StartInkjetHeadCollectionAsync(inkjetHead, adapter, ct);
                }
                else if (_curWorkstation.ActivePrintHead is PiezoValvePrintHead piezoHead)
                {
                    await StartPiezoValveHeadCollectionAsync(piezoHead, adapter, ct);
                }
                else if (_curWorkstation.ActivePrintHead is UVLight uvHead)
                {
                    await StartUVLightCollectionAsync(uvHead, adapter, ct);
                }
                else if (_curWorkstation.ActivePrintHead is NIRLight nirHead)
                {
                    await StartNIRLightCollectionAsync(nirHead, adapter, ct);
                }
                else if (_curWorkstation.ActivePrintHead is UnActiveHead unactiveHead)
                {
                    
                }
                else if (_curWorkstation.ActivePrintHead is ElectroFluidPrintHead electrofluidHead)
                {
                    await StartElectroFluidHeadCollectionAsync(electrofluidHead, adapter, ct);
                }
                else if (_curWorkstation.ActivePrintHead is ProbeHead probHead)
                {

                }
                else if (_curWorkstation.ActivePrintHead is AerosolPrintHead aerosolHead )
                {
                    
                }
                else
                {
                    Console.WriteLine($"Unknown ActivePrintHead type for station {_curWorkstation.StationName}: {_curWorkstation.ActivePrintHead.GetType()}");
                }
            }

        }



        #region 采集具体数据
        //工位通用参数信息
        private async Task StartStationCommonCollectionAsync(Workstation station, IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            //读取UPAddr; DOWNAddr
            var value1 = adapter.ReadDB(station.StationPos.UP.HardwareAddrCode, station.StationPos.UP.DataType);
            //var value1 = await ReadDBWithTimeoutAsync(adapter, station.StationPos.UP.HardwareAddrCode, station.StationPos.UP.DataType, ct);
            station.StationPos.UP.UpdateValue(value1);

            // 每次处理工作站前先检查取消
            ct.ThrowIfCancellationRequested();
            var value2 = adapter.ReadDB(station.StationPos.DOWN.HardwareAddrCode, station.StationPos.DOWN.DataType);
            //var value2 = await ReadDBWithTimeoutAsync(adapter, station.StationPos.DOWN.HardwareAddrCode, station.StationPos.DOWN.DataType, ct);
            station.StationPos.DOWN.UpdateValue(value2);
            ////当前模式下的正、负压实时值
            ct.ThrowIfCancellationRequested();
            var valueaa = adapter.ReadDB(station.PPressurePVAddr.HardwareAddrCode, station.PPressurePVAddr.DataType);
            //var valueaa = await ReadDBWithTimeoutAsync(adapter, station.PPressurePVAddr.HardwareAddrCode, station.PPressurePVAddr.DataType, ct);
            station.PPressurePVAddr.UpdateValue(valueaa);

            ct.ThrowIfCancellationRequested();
            var valuebb = adapter.ReadDB(station.NPressurePVAddr.HardwareAddrCode, station.NPressurePVAddr.DataType);
            //var valuebb = await ReadDBWithTimeoutAsync(adapter, station.NPressurePVAddr.HardwareAddrCode, station.NPressurePVAddr.DataType, ct);
            station.NPressurePVAddr.UpdateValue(valuebb);
            //读取打印参数
            ct.ThrowIfCancellationRequested();
            var value3 = adapter.ReadDB(station.PrintPara.Para1.HardwareAddrCode, station.PrintPara.Para1.DataType);
            //var value3 = await ReadDBWithTimeoutAsync(adapter, station.PrintPara.Para1.HardwareAddrCode, station.PrintPara.Para1.DataType, ct);
            station.PrintPara.Para1.UpdateValue(value3);

            ct.ThrowIfCancellationRequested();
            var value4 = adapter.ReadDB(station.PrintPara.Para2.HardwareAddrCode, station.PrintPara.Para2.DataType);
            //var value4 = await ReadDBWithTimeoutAsync(adapter, station.PrintPara.Para2.HardwareAddrCode, station.PrintPara.Para2.DataType, ct);
            station.PrintPara.Para2.UpdateValue(value4);
            ct.ThrowIfCancellationRequested();

            var value5 = adapter.ReadDB(station.PrintPara.Para3.HardwareAddrCode, station.PrintPara.Para3.DataType);
            //var value5 = await ReadDBWithTimeoutAsync(adapter, station.PrintPara.Para3.HardwareAddrCode, station.PrintPara.Para3.DataType, ct);
            station.PrintPara.Para3.UpdateValue(value5);


            ct.ThrowIfCancellationRequested();
            var value6 = adapter.ReadDB(station.PrintPara.Para4.HardwareAddrCode, station.PrintPara.Para4.DataType);
            //var value6 = await ReadDBWithTimeoutAsync(adapter, station.PrintPara.Para4.HardwareAddrCode, station.PrintPara.Para4.DataType, ct);
            station.PrintPara.Para4.UpdateValue(value6);

            //读取工位参数
            ct.ThrowIfCancellationRequested();
            var value7 = adapter.ReadDB(station.StationPara.Para1.HardwareAddrCode, station.StationPara.Para1.DataType);
            //var value7 = await ReadDBWithTimeoutAsync(adapter, station.StationPara.Para1.HardwareAddrCode, station.StationPara.Para1.DataType, ct);
            station.StationPara.Para1.UpdateValue(value7);


            ct.ThrowIfCancellationRequested();
            var value8 = adapter.ReadDB(station.StationPara.Para2.HardwareAddrCode, station.StationPara.Para2.DataType);
            //var value8 = await ReadDBWithTimeoutAsync(adapter, station.StationPara.Para2.HardwareAddrCode, station.StationPara.Para2.DataType, ct);
            station.StationPara.Para2.UpdateValue(value8);


            ct.ThrowIfCancellationRequested();
            var value9 = adapter.ReadDB(station.StationPara.Para3.HardwareAddrCode, station.StationPara.Para3.DataType);
            //var value9 = await ReadDBWithTimeoutAsync(adapter, station.StationPara.Para3.HardwareAddrCode, station.StationPara.Para3.DataType, ct);
            station.StationPara.Para3.UpdateValue(value9);


            ct.ThrowIfCancellationRequested();
            var value10 = adapter.ReadDB(station.StationPara.Para4.HardwareAddrCode, station.StationPara.Para4.DataType);
            //var value10 = await ReadDBWithTimeoutAsync(adapter, station.StationPara.Para4.HardwareAddrCode, station.StationPara.Para4.DataType, ct);
            station.StationPara.Para4.UpdateValue(value10);

            //读取清洗参数
            ct.ThrowIfCancellationRequested();
            var value11 = adapter.ReadDB(station.CleanPara.Para1.HardwareAddrCode, station.CleanPara.Para1.DataType);
            //var value11 = await ReadDBWithTimeoutAsync(adapter, station.CleanPara.Para1.HardwareAddrCode, station.CleanPara.Para1.DataType, ct);
            station.CleanPara.Para1.UpdateValue(value11);


            ct.ThrowIfCancellationRequested();
            var value12 = adapter.ReadDB(station.CleanPara.Para2.HardwareAddrCode, station.CleanPara.Para2.DataType);
            //var value12 = await ReadDBWithTimeoutAsync(adapter, station.CleanPara.Para2.HardwareAddrCode, station.CleanPara.Para2.DataType, ct);
            station.CleanPara.Para2.UpdateValue(value12);


            ct.ThrowIfCancellationRequested();
            var value13 = adapter.ReadDB(station.CleanPara.Para3.HardwareAddrCode, station.CleanPara.Para3.DataType);
            //var value13 = await ReadDBWithTimeoutAsync(adapter, station.CleanPara.Para3.HardwareAddrCode, station.CleanPara.Para3.DataType ,ct);
            station.CleanPara.Para3.UpdateValue(value13);


            ct.ThrowIfCancellationRequested();
            var value14 = adapter.ReadDB(station.CleanPara.Para4.HardwareAddrCode, station.CleanPara.Para4.DataType);
            //var value14 = await ReadDBWithTimeoutAsync(adapter, station.CleanPara.Para4.HardwareAddrCode, station.CleanPara.Para4.DataType, ct);
            station.CleanPara.Para4.UpdateValue(value14);


            ct.ThrowIfCancellationRequested();
            var value15 = adapter.ReadDB(station.CleanPara.Para5.HardwareAddrCode, station.CleanPara.Para5.DataType);
            //var value15 = await ReadDBWithTimeoutAsync(adapter, station.CleanPara.Para5.HardwareAddrCode, station.CleanPara.Para5.DataType, ct);
            station.CleanPara.Para5.UpdateValue(value15);


            ct.ThrowIfCancellationRequested();
            var value16 = adapter.ReadDB(station.CleanPara.Para6.HardwareAddrCode, station.CleanPara.Para6.DataType);
            //var value16 = await ReadDBWithTimeoutAsync(adapter, station.CleanPara.Para6.HardwareAddrCode, station.CleanPara.Para6.DataType, ct);
            station.CleanPara.Para6.UpdateValue(value16);
        }
        ////采集直写打印头相关信息
        private async Task StartDirectWriteHeadCollectionAsync(DirectWritePrintHead head, IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            ////当前模式下的正压值
            ct.ThrowIfCancellationRequested();
            var value1 = adapter.ReadDB(head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType);
            //var value1 = await ReadDBWithTimeoutAsync(adapter, head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType, ct);
            head.PPressurePVAddr.UpdateValue(value1);

            ct.ThrowIfCancellationRequested();
            var value2 = adapter.ReadDB(head.NPressurePVAddr.HardwareAddrCode, head.NPressurePVAddr.DataType);
            //var value2 = await ReadDBWithTimeoutAsync(adapter, head.NPressurePVAddr.HardwareAddrCode, head.NPressurePVAddr.DataType, ct);
            head.NPressurePVAddr.UpdateValue(value2);

            //ct.ThrowIfCancellationRequested();
            ////var value3 = adapter.ReadDB(head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType);
            //var value3 = await ReadDBWithTimeoutAsync(adapter, head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType, ct);
            //head.MinSafePPressureAddr.UpdateValue(value3);

            //ct.ThrowIfCancellationRequested();
            ////var value4 = adapter.ReadDB(head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType);
            //var value4 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType, ct);
            //head.MaxSafePPressureAddr.UpdateValue(value4);

            //ct.ThrowIfCancellationRequested();
            ////var value5 = adapter.ReadDB(head.MinSafeNPressureAddr.HardwareAddrCode, head.MinSafeNPressureAddr.DataType);
            //var value5 = await ReadDBWithTimeoutAsync(adapter, head.MinSafeNPressureAddr.HardwareAddrCode, head.MinSafeNPressureAddr.DataType, ct);
            //head.MinSafeNPressureAddr.UpdateValue(value5);

            //ct.ThrowIfCancellationRequested();
            ////var value6 = adapter.ReadDB(head.MaxSafeNPressureAddr.HardwareAddrCode, head.MaxSafeNPressureAddr.DataType);
            //var value6 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafeNPressureAddr.HardwareAddrCode, head.MaxSafeNPressureAddr.DataType, ct);
            //head.MaxSafeNPressureAddr.UpdateValue(value6);

            ct.ThrowIfCancellationRequested();
            var value7 = adapter.ReadDB(head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType);
            //var value7 = await ReadDBWithTimeoutAsync(adapter, head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType, ct);
            head.OperaterModeAddr.UpdateValue(value7);

            ct.ThrowIfCancellationRequested();
            var value8 = adapter.ReadDB(head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType);
            //var value8 = await ReadDBWithTimeoutAsync(adapter, head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType, ct);
            head.SwitchAddr.UpdateValue(value8);
        }
        private async Task StartElectroFluidHeadCollectionAsync(ElectroFluidPrintHead head, IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            ////当前模式下的正压值
            ct.ThrowIfCancellationRequested();
            var value1 = adapter.ReadDB(head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType);
            //var value1 = await ReadDBWithTimeoutAsync(adapter, head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType, ct);
            head.PPressurePVAddr.UpdateValue(value1);

            ct.ThrowIfCancellationRequested();
            //var value2 = adapter.ReadDB(head.NPressurePVAddr.HardwareAddrCode, head.NPressurePVAddr.DataType);
            var value2 = await ReadDBWithTimeoutAsync(adapter, head.NPressurePVAddr.HardwareAddrCode, head.NPressurePVAddr.DataType, ct);
            head.NPressurePVAddr.UpdateValue(value2);

            //ct.ThrowIfCancellationRequested();
            ////var value3 = adapter.ReadDB(head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType);
            //var value3 = await ReadDBWithTimeoutAsync(adapter, head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType, ct);
            //head.MinSafePPressureAddr.UpdateValue(value3);

            //ct.ThrowIfCancellationRequested();
            ////var value4 = adapter.ReadDB(head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType);
            //var value4 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType, ct);
            //head.MaxSafePPressureAddr.UpdateValue(value4);

            //ct.ThrowIfCancellationRequested();
            ////var value5 = adapter.ReadDB(head.MinSafeNPressureAddr.HardwareAddrCode, head.MinSafeNPressureAddr.DataType);
            //var value5 = await ReadDBWithTimeoutAsync(adapter, head.MinSafeNPressureAddr.HardwareAddrCode, head.MinSafeNPressureAddr.DataType, ct);
            //head.MinSafeNPressureAddr.UpdateValue(value5);

            //ct.ThrowIfCancellationRequested();
            ////var value6 = adapter.ReadDB(head.MaxSafeNPressureAddr.HardwareAddrCode, head.MaxSafeNPressureAddr.DataType);
            //var value6 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafeNPressureAddr.HardwareAddrCode, head.MaxSafeNPressureAddr.DataType, ct);
            //head.MaxSafeNPressureAddr.UpdateValue(value6);

            ct.ThrowIfCancellationRequested();
            var value7 = adapter.ReadDB(head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType);
            //var value7 = await ReadDBWithTimeoutAsync(adapter, head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType, ct);
            head.OperaterModeAddr.UpdateValue(value7);

            ct.ThrowIfCancellationRequested();
            var value8 = adapter.ReadDB(head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType);
            //var value8 = await ReadDBWithTimeoutAsync(adapter, head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType, ct);
            head.SwitchAddr.UpdateValue(value8);
        }

        ////采集喷墨打印头相关信息
        private async Task StartInkjetHeadCollectionAsync(InkjetPrintHead head, IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var value = adapter.ReadDB(head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType);
            //var value = await ReadDBWithTimeoutAsync(adapter, head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType, ct);
            head.PPressurePVAddr.UpdateValue(value);

            ct.ThrowIfCancellationRequested();
            var value1 = adapter.ReadDB(head.NPressurePVAddr.HardwareAddrCode, head.NPressurePVAddr.DataType);
            //var value1 =  await ReadDBWithTimeoutAsync(adapter, head.NPressurePVAddr.HardwareAddrCode, head.NPressurePVAddr.DataType, ct);
            head.NPressurePVAddr.UpdateValue(value1);

            //ct.ThrowIfCancellationRequested();
            ////var value3 = adapter.ReadDB(head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType);
            //var value3 = await ReadDBWithTimeoutAsync(adapter, head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType, ct);
            //head.MinSafePPressureAddr.UpdateValue(value3);

            //ct.ThrowIfCancellationRequested();
            ////var value4 = adapter.ReadDB(head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType);
            //var value4 =  await ReadDBWithTimeoutAsync(adapter, head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType, ct);
            //head.MaxSafePPressureAddr.UpdateValue(value4);

            //ct.ThrowIfCancellationRequested();
            ////var value5 = adapter.ReadDB(head.MinSafeNPressureAddr.HardwareAddrCode, head.MinSafeNPressureAddr.DataType);
            //var value5 = await ReadDBWithTimeoutAsync(adapter, head.MinSafeNPressureAddr.HardwareAddrCode, head.MinSafeNPressureAddr.DataType, ct);
            //head.MinSafeNPressureAddr.UpdateValue(value5);

            //ct.ThrowIfCancellationRequested();
            ////var value6 = adapter.ReadDB(head.MaxSafeNPressureAddr.HardwareAddrCode, head.MaxSafeNPressureAddr.DataType);
            //var value6 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafeNPressureAddr.HardwareAddrCode, head.MaxSafeNPressureAddr.DataType, ct);
            //head.MaxSafeNPressureAddr.UpdateValue(value6);

            ct.ThrowIfCancellationRequested();
            var value7 = adapter.ReadDB(head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType);
            //var value7 = await ReadDBWithTimeoutAsync(adapter, head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType, ct);
            head.OperaterModeAddr.UpdateValue(value7);

            ct.ThrowIfCancellationRequested();
            var value8 = adapter.ReadDB(head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType);
            //var value8 = await ReadDBWithTimeoutAsync(adapter, head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType, ct);
            head.SwitchAddr.UpdateValue(value8);
        }

        //采集压电阀--APJ1500打印头的相关信息
        private async Task StartPiezoValveHeadCollectionAsync(PiezoValvePrintHead head, IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            //当前模式下的正压值
            ct.ThrowIfCancellationRequested();
            var value = adapter.ReadDB(head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType);
            //var value =  await ReadDBWithTimeoutAsync(adapter, head.PPressurePVAddr.HardwareAddrCode, head.PPressurePVAddr.DataType, ct);
            head.PPressurePVAddr.UpdateValue(value);

            //ct.ThrowIfCancellationRequested();
            ////var value3 = adapter.ReadDB(head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType);
            //var value3 = await ReadDBWithTimeoutAsync(adapter, head.MinSafePPressureAddr.HardwareAddrCode, head.MinSafePPressureAddr.DataType, ct);
            //head.MinSafePPressureAddr.UpdateValue(value3);

            //ct.ThrowIfCancellationRequested();
            ////var value4 = adapter.ReadDB(head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType);
            //var value4 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafePPressureAddr.HardwareAddrCode, head.MaxSafePPressureAddr.DataType, ct);
            //head.MaxSafePPressureAddr.UpdateValue(value4);

            ct.ThrowIfCancellationRequested();
            var value8 = adapter.ReadDB(head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType);
            //var value8 = await ReadDBWithTimeoutAsync(adapter, head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType, ct);
            head.SwitchAddr.UpdateValue(value8);
        }

        //采集UV灯
        private async Task StartUVLightCollectionAsync(UVLight head, IPLCHardwareAdapter adapter, CancellationToken ct)
        {
            //当前模式下的正压值
            //ct.ThrowIfCancellationRequested();
            //var value = adapter.ReadDB(head.UVIntenSVAddr.HardwareAddrCode, head.UVIntenSVAddr.DataType);
            //head.UVIntenSVAddr.UpdateValue(value);
            ct.ThrowIfCancellationRequested();
            var value1 = adapter.ReadDB(head.UVTimeSVAddr.HardwareAddrCode, head.UVTimeSVAddr.DataType);
            //var value1 = await ReadDBWithTimeoutAsync(adapter, head.UVTimeSVAddr.HardwareAddrCode, head.UVTimeSVAddr.DataType, ct);
            head.UVTimeSVAddr.UpdateValue(value1);

            //ct.ThrowIfCancellationRequested();
            ////var value3 = adapter.ReadDB(head.MaxSafeIntenAddr.HardwareAddrCode, head.MaxSafeIntenAddr.DataType);
            //var value3 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafeIntenAddr.HardwareAddrCode, head.MaxSafeIntenAddr.DataType, ct);
            //head.MaxSafeIntenAddr.UpdateValue(value3);

            //ct.ThrowIfCancellationRequested();
            ////var value4 = adapter.ReadDB(head.MinSafeIntenAddr.HardwareAddrCode, head.MinSafeIntenAddr.DataType);
            //var value4 = await ReadDBWithTimeoutAsync(adapter, head.MinSafeIntenAddr.HardwareAddrCode, head.MinSafeIntenAddr.DataType, ct);
            //head.MinSafeIntenAddr.UpdateValue(value4);

            //ct.ThrowIfCancellationRequested();
            ////var value5 = adapter.ReadDB(head.MaxSafeTimeAddr.HardwareAddrCode, head.MaxSafeTimeAddr.DataType);
            //var value5 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafeTimeAddr.HardwareAddrCode, head.MaxSafeTimeAddr.DataType, ct);
            //head.MaxSafeTimeAddr.UpdateValue(value5);

            //ct.ThrowIfCancellationRequested();
            ////var value6 = adapter.ReadDB(head.MinSafeTimeAddr.HardwareAddrCode, head.MinSafeTimeAddr.DataType);
            //var value6 = await ReadDBWithTimeoutAsync(adapter, head.MinSafeTimeAddr.HardwareAddrCode, head.MinSafeTimeAddr.DataType, ct);
            //head.MinSafeTimeAddr.UpdateValue(value6);

            ct.ThrowIfCancellationRequested();
            var value7 = adapter.ReadDB(head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType);
            //var value7 = await ReadDBWithTimeoutAsync(adapter, head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType, ct);
            head.OperaterModeAddr.UpdateValue(value7);

            ct.ThrowIfCancellationRequested();
            var value8 = adapter.ReadDB(head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType);
            //var value8 = await ReadDBWithTimeoutAsync(adapter, head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType, ct);
            head.SwitchAddr.UpdateValue(value8);

        }

        //采集NIR灯
        private async Task StartNIRLightCollectionAsync(NIRLight head, IPLCHardwareAdapter adapter, CancellationToken ct)
        {
           
            //ct.ThrowIfCancellationRequested();
            //var value = adapter.ReadDB(head.NIRIntenSVAddr.HardwareAddrCode, head.NIRIntenSVAddr.DataType);
            //var value = await ReadDBWithTimeoutAsync(adapter, head.NIRIntenSVAddr.HardwareAddrCode, head.NIRIntenSVAddr.DataType, ct);
            //head.NIRIntenSVAddr.UpdateValue(value);

            ct.ThrowIfCancellationRequested();
            var value1 = adapter.ReadDB(head.NIRTimeSVAddr.HardwareAddrCode, head.NIRTimeSVAddr.DataType);
            //var value1 =  await ReadDBWithTimeoutAsync(adapter, head.NIRTimeSVAddr.HardwareAddrCode, head.NIRTimeSVAddr.DataType, ct);
            head.NIRTimeSVAddr.UpdateValue(value1);

            //ct.ThrowIfCancellationRequested();
            ////var value3 = adapter.ReadDB(head.MaxSafeIntenAddr.HardwareAddrCode, head.MaxSafeIntenAddr.DataType);
            //var value3 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafeIntenAddr.HardwareAddrCode, head.MaxSafeIntenAddr.DataType, ct);
            //head.MaxSafeIntenAddr.UpdateValue(value3);

            //ct.ThrowIfCancellationRequested();
            ////var value4 = adapter.ReadDB(head.MinSafeIntenAddr.HardwareAddrCode, head.MinSafeIntenAddr.DataType);
            // var value4 = await ReadDBWithTimeoutAsync(adapter, head.MinSafeIntenAddr.HardwareAddrCode, head.MinSafeIntenAddr.DataType, ct);
            //head.MinSafeIntenAddr.UpdateValue(value4);

            //ct.ThrowIfCancellationRequested();
            ////var value5 = adapter.ReadDB(head.MaxSafeTimeAddr.HardwareAddrCode, head.MaxSafeTimeAddr.DataType);
            //var value5 = await ReadDBWithTimeoutAsync(adapter, head.MaxSafeTimeAddr.HardwareAddrCode, head.MaxSafeTimeAddr.DataType, ct);
            //head.MaxSafeTimeAddr.UpdateValue(value5);

            //ct.ThrowIfCancellationRequested();
            ////var value6 = adapter.ReadDB(head.MinSafeTimeAddr.HardwareAddrCode, head.MinSafeTimeAddr.DataType);
            //var value6 = await ReadDBWithTimeoutAsync(adapter, head.MinSafeTimeAddr.HardwareAddrCode, head.MinSafeTimeAddr.DataType, ct);
            //head.MinSafeTimeAddr.UpdateValue(value6);

            ct.ThrowIfCancellationRequested();
            var value7 = adapter.ReadDB(head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType);
             //var value7 = await ReadDBWithTimeoutAsync(adapter, head.OperaterModeAddr.HardwareAddrCode, head.OperaterModeAddr.DataType, ct);
            head.OperaterModeAddr.UpdateValue(value7);

            ct.ThrowIfCancellationRequested();
            var value8 = adapter.ReadDB(head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType);
            //var value8 =await ReadDBWithTimeoutAsync(adapter, head.SwitchAddr.HardwareAddrCode, head.SwitchAddr.DataType, ct);
            head.SwitchAddr.UpdateValue(value8);
        }
        #endregion


        #endregion



        #region CNC监控任务

        private async Task StartCNCCollectionAsync(ICNCHardwareAdapter adapter, CancellationToken ct)
        {

            //1、采集Lynuc所有宏地址
            StartCNCWorkstationsCollectionAsync(adapter, ct);

            ////2、CNC本身错误
            ct.ThrowIfCancellationRequested();
            string errorStr = adapter.GetErrormessage();
            _CurMachineConfig.AllErrorMsgAddrDatas.CNCErrAddrDatas = errorStr;


        }
        private async Task StartCNCWorkstationsCollectionAsync(ICNCHardwareAdapter adapter, CancellationToken ct)
        {
            switch (_CurMachineConfig.Type)
            {
                case "5X_S":
                    //急停
                    ct.ThrowIfCancellationRequested();
                    var value = adapter.ReadMacro(_CurMachineConfig.急停.HardwareAddrCode);
                    _CurMachineConfig.急停.UpdateValue(value);
                    //门锁
                    foreach (var doorlock in _CurMachineConfig.DoorDatas)
                    {
                        ct.ThrowIfCancellationRequested();
                        var value1 = adapter.ReadMacro(doorlock.门锁.HardwareAddrCode);
                        doorlock.门锁.UpdateValue(value1);
                        ct.ThrowIfCancellationRequested();
                        var value2 = adapter.ReadMacro(doorlock.门关.HardwareAddrCode);
                        doorlock.门关.UpdateValue(value2);
                    }

                    //采集所有CNC地址
                    foreach (var station in _CurMachineConfig.Workstations)
                    {
                        ////1、采集Workstationx信息

                        //// 每次处理工作站前先检查取消

                        ct.ThrowIfCancellationRequested();
                        var value1 = adapter.ReadMacro(station.StationPos.DOWN.HardwareAddrCode);
                        station.StationPos.DOWN.UpdateValue(Convert.ToBoolean(value1));

                    }
                    break;
                case "5X_M":
                    break;
            }
            //ct.ThrowIfCancellationRequested();
            //var value = adapter.ReadMacro(_CurMachineConfig.急停.HardwareAddrCode);
            //_CurMachineConfig.急停.UpdateValue(value);
            //1、门锁
            //foreach (var doorlock in _CurMachineConfig.DoorDatas)
            //{
            //    ct.ThrowIfCancellationRequested();
            //    var value1 = adapter.ReadMacro(doorlock.门锁.HardwareAddrCode);
            //    doorlock.门锁.UpdateValue(value1);
            //    ct.ThrowIfCancellationRequested();
            //    var value2 = adapter.ReadMacro(doorlock.门关.HardwareAddrCode);
            //    doorlock.门关.UpdateValue(value2);
            //}

            //2、CNC模式
            //ct.ThrowIfCancellationRequested();
            //var value3 = adapter.ReadMacro(_CurMachine.CNCModeAddr.HardwareAddrCode);
            //_CurMachine.CNCModeAddr.UpdateValue(value3);

            ////采集所有CNC地址
            //foreach (var station in _CurMachineConfig.Workstations)
            //{
            //    ////1、采集Workstationx信息

            //    //// 每次处理工作站前先检查取消

            //    ct.ThrowIfCancellationRequested();
            //    var value1 = adapter.ReadMacro(station.StationPos.DOWN.HardwareAddrCode);
            //    station.StationPos.DOWN.UpdateValue(Convert.ToBoolean(value1));

            //}


        }

     

        #endregion
        #endregion

        //获取数据
    }

    // 扩展方法：枚举转字符串
    public static class EnumExtensions
    {
        public static string ToConfigString(this HardwareTypeEnum type)
        {
            switch (type)
            {
                case HardwareTypeEnum.Camera:
                    return "Camera";
                default:
                    return " ";
            }

        }

        public static string ToConfigString(this CommunicationProtocolEnum protocol)
        {
            switch (protocol)
            {
                case CommunicationProtocolEnum.Camera_HK:
                    return "Camera_HK";
                default:
                    return " ";
            }
        }
    }
}
