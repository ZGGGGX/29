using CEPCSYS.Application;
using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using Resistor.WPF.Services;
using Resistor.WPF.Services.UserMode;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Resistor.WPF.ViewModels.Core
{
    public class ExternalEquipmentViewModel:BindableBase
    {
        IRegionManager _regionManager;
        IEventAggregator _eventAggregator;
        private ICNLog _logger;
        MachineCoreService _CoreService;
        MachineConfig _CurMachine;
        public DispatcherTimer timer;


        // 添加温度监控相关字段
        //private ConcurrentDictionary<string, TemperatureMonitor> _temperatureMonitors = new ConcurrentDictionary<string, TemperatureMonitor>();
        private const double OVERSHOOT_THRESHOLD = 10.0; // 过冲阈值（超过设定值10度）
        private const double MAX_OVERSHOOT = 20.0; // 最大允许过冲（超过设定值20度）
        private const int NO_RISE_TIMEOUT = 30; // 温度不上升超时时间（秒）
        private const double MIN_TEMP_RISE = 0.5; // 最小温度上升阈值（度/秒），低于此值认为不上升


        public ExternalEquipmentViewModel(MachineCoreService CoreService, IRegionManager regionManager, IEventAggregator eventAggregator, ICNLog cNLog,
            IAuthenticationService authService, IUserModeService userMode)
        {

            _logger = cNLog;
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;
            _CoreService = CoreService;
       

            _CurMachine = _CoreService.GetMachineConfig();
            LoadDoorInfos();
            timer = new DispatcherTimer();
            timer.Interval =TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
            InitHeatChannel();
            InitAdsorbChannel();
            UnlockCommand = new DelegateCommand<CommunicateData>(Unlock);
            SetWDCommand = new DelegateCommand<HeatController>(OnSetWD);
            Start吸附Command = new DelegateCommand<AdsorbController>(OnStart吸附);
            加热盒开关Command = new DelegateCommand<bool?>(On加热盒开关Command);
        }


        #region 门锁

        public ObservableCollection<DoorInfo> DoorInfos { get; set; } = new ObservableCollection<DoorInfo>();


        //加载门锁信息
        private void LoadDoorInfos()
        {
            DoorInfos.Clear();
            foreach (var door in _CoreService.GetMachineConfig().DoorDatas)
            {
                DoorInfos.Add(door);
            }
        }
        private CommunicateData _上锁;
        public CommunicateData 上锁
        {
            get => _上锁;
            set
            {
                SetProperty(ref _上锁, value);
                //更新锁状态();
            }
        }

        private CommunicateData _关门;
        public CommunicateData 关门
        {
            get => _关门;
            set
            {
                SetProperty(ref _关门, value);
            }
        }

        //private void InitDoorlockStates()
        //{//0   3
        //    上锁 = _CoreService.GetMachineConfig().DoorDatas.FirstOrDefault(x=>x.DoorName=="前门").门锁;
        //    关门 = _CoreService.GetMachineConfig().DoorDatas.FirstOrDefault(x => x.DoorName == "前门").门状态;
        // }    
        //0开 3锁  2门关
        public DelegateCommand<CommunicateData> UnlockCommand { get; set; }
        private void Unlock(CommunicateData door)
        {
            if (_CoreService.SendData(door, 1))
            {
                Growl.Success("解锁成功");
            }
            else
            {
                Growl.Warning("解锁失败");
            }

        }
        #endregion


        #region 开关

        public DelegateCommand<bool?> 加热盒开关Command { get; set; }
        private bool _is加热盒Switch;
        public bool Is加热盒Switch
        {
            get => _is加热盒Switch;
            set => SetProperty(ref _is加热盒Switch, value);
        }
        private void On加热盒开关Command(bool? ischecked)
        {
            if (ischecked.HasValue)
            {
                if (ischecked.Value)
                {


                    if (_CoreService.SendData(_CoreService.GetMachineConfig().HeatBoxAddr, 1))
                    {
                        Growl.Success("加热盒开启成功");
                    }
                    else
                    {
                        Growl.Warning("加热盒开启失败");
                        Is加热盒Switch = false;
                    }
                }
                else
                {
                    if (_CoreService.SendData(_CoreService.GetMachineConfig().HeatBoxAddr, 0))
                    {
                        Growl.Success("加热盒关闭成功");
                    }
                    else
                    {
                        Growl.Warning("加热盒关闭失败");
                        Is加热盒Switch = true;

                    }
                }
            }

        }
        #endregion
        private async void Timer_Tick(object sender, EventArgs e)
        {
            foreach (var heatChannel in _CoreService.GetMachineConfig().HeatChannelDatas)
            {
               

                // 记录旧值
                //double oldValue = heatChannel.CurHotValue;

                // 获取新值
                heatChannel.CurHotValue = await _CoreService._HeatOperationService.GetRealTimeWD(heatChannel.HardwareId, heatChannel.PVAddrs);
                heatChannel.ReadCurSetValue = await _CoreService._HeatOperationService.GetSetWD(heatChannel.HardwareId, heatChannel.SVAddrs);

                // 监控温度异常
                //MonitorTemperatureAbnormality(heatChannel, oldValue);
            }
        }

        private void MonitorTemperatureAbnormality(HeatController heatChannel, double oldValue)
        {



            //// 1. 检查温度过冲（超过设定值）
            if (heatChannel.ReadCurSetValue > 0) // 只有设定了有效温度才检查
            {
                double overshoot = heatChannel.CurHotValue - heatChannel.ReadCurSetValue;

                if (overshoot > OVERSHOOT_THRESHOLD)
                {
                    // 轻微过冲提醒  10°
                  
                }

                if (overshoot > MAX_OVERSHOOT)
                {
                    // 严重过冲报警
                    //超过20°
                }
            }

            // 2. 检查温度不上升（加热故障）
         
        }


        #region 固化管理
        #region 固化加热通道设置
        public ObservableCollection<HeatController> HeatChannelInfos { get; set; } = new ObservableCollection<HeatController>();

        private void InitHeatChannel()
        {
            HeatChannelInfos.Clear();
            foreach (var heatChannel in _CoreService.GetMachineConfig().HeatChannelDatas)
            {
                HeatChannelInfos.Add(heatChannel);
            }


        }

        public ObservableCollection<AdsorbController> AdsorbChannelInfos { get; set; } = new ObservableCollection<AdsorbController>();

        private void InitAdsorbChannel()
        {
            AdsorbChannelInfos.Clear();
            foreach (var adsorbChannel in _CoreService.GetMachineConfig().AdsorbChannelDatas)
            {
                AdsorbChannelInfos.Add(adsorbChannel);
            }


        }

        public DelegateCommand<HeatController> SetWDCommand { get; set; }


        private async void OnSetWD(HeatController heatchannel)
        {
            //1、更新预期加热温度
            //heatchannel.SVAddrs.UpdateValue(Hot1Value);

            //2、写入硬件
            var res = await _CoreService._HeatOperationService.SetWDToHeatChannel(heatchannel.HardwareId, heatchannel.SVAddrs);
            if (res == true)
            {

                Growl.Success($"加热通道{heatchannel.HeatChannelIndex}：下发温度成功");

                //3、通知温度监控页面，当前热台实体属性改变了
                //_eventAggregator.GetEvent<TemperatureEvent>().Publish(heat1);
            }
            else
            {
                Growl.Warning($"加热通道{heatchannel.HeatChannelIndex}：下发温度失败");
            }
        }


        public static float UshortsToFloat(ushort[] values, bool isBigEndian = true)
        {

            short tmp = (short)values[0];
            return (float)(tmp * 0.1);
        }

        #endregion

        #region 吸附相关

        private bool _is吸附;
        public bool Is吸附
        {
            get => _is吸附;
            set => SetProperty(ref _is吸附, value);
        }


        public DelegateCommand<AdsorbController> Start吸附Command { get; set; }
        public void OnStart吸附(AdsorbController adsorbChannel)
        {

            if (adsorbChannel.IsAdsorb)
            {

                if (_CoreService.SendData(adsorbChannel.AdsorbAddr, 1))
                {
                    Growl.Success("开启吸附成功");
                }
                else
                {
                    Growl.Warning("开启吸附失败");
                    adsorbChannel.IsAdsorb = false;
                }
            }
            else
            {
                if (_CoreService.SendData(adsorbChannel.AdsorbAddr, 0))
                {
                    Growl.Success("关闭吸附成功");
                }
                else
                {
                    Growl.Warning("关闭吸附失败");
                    adsorbChannel.IsAdsorb = true;
                }
            }
        }
        #endregion
        #endregion
    }
}
