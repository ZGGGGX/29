
using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Resistor.WPF.ViewModels.CleanStation
{
    public class CleanStationViewModel:BindableBase
    {
        
        private readonly CleanStationViewModel _CurViewModel;
        public readonly IEventAggregator _eventAggregator;

        public DelegateCommand<object> aCommand { get; set; } 
        public MachineCoreService _CoreService;
        public CleanStationViewModel(MachineCoreService CoreService, IEventAggregator eventAggregator)
        {
            PrintSetting = new ObservableCollection<清洗装置参数>();
            _CoreService = CoreService;
            _eventAggregator = eventAggregator;
            InitSetCommand();
            LoadPrintHeadCleanInfo();
            _eventAggregator.GetEvent<PlcDataUpdateEvent>().Subscribe(LoadPrintHeadCleanInfo, ThreadOption.UIThread);
            _eventAggregator.GetEvent<StationHaedChangedEvent>().Subscribe(LoadPrintHeadCleanInfo1);
        }



        public ObservableCollection<清洗装置参数> PrintSetting { get; set; }

        private void LoadPrintHeadCleanInfo()
        {
            PrintSetting.Clear();
            foreach (var station in _CoreService.GetMachineConfig().Workstations)
            {
                switch (station.WorkHeadType)
                {
                    case WorkHeadTypeEnum.DirectWritePrintHead:
                        PrintSetting.Add(_CoreService.GetMachineConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "直写打印头"));
                        break;
                    case WorkHeadTypeEnum.PiezoValvePrintHead:
                        PrintSetting.Add(_CoreService.GetMachineConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "压电阀打印头"));
                        break;
                    case WorkHeadTypeEnum.InkjetPrintHead:
                        PrintSetting.Add(_CoreService.GetMachineConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "喷墨打印头"));
                        break;
                }
            }
        }
        private void LoadPrintHeadCleanInfo1(List<int> list)
        {
            PrintSetting.Clear();
            foreach (var station in _CoreService.GetMachineConfig().Workstations)
            {
                switch (station.WorkHeadType)
                {
                    case WorkHeadTypeEnum.DirectWritePrintHead:
                        PrintSetting.Add(_CoreService.GetMachineConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "直写打印头"));
                        break;
                    case WorkHeadTypeEnum.PiezoValvePrintHead:
                        PrintSetting.Add(_CoreService.GetMachineConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "压电阀打印头"));
                        break;
                    case WorkHeadTypeEnum.InkjetPrintHead:
                        PrintSetting.Add(_CoreService.GetMachineConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "喷墨打印头"));
                        break;
                }
            }
        }

      
        public DelegateCommand<CommunicateData> SetValueCommand { get; set; }
        public DelegateCommand<CommunicateData> StartCleanCommand { get; set; }
        public DelegateCommand<CommunicateData> StopCleanCommand { get; set; }

        private void InitSetCommand()
        {

            SetValueCommand = new DelegateCommand<CommunicateData>((addr) =>
        {
            _CoreService.SendData(addr, addr.CurrentValue);

        });

            StartCleanCommand = new DelegateCommand<CommunicateData>((addr) =>
            {
                var res =_CoreService.SendData(addr, true);
                if (res)
                {
                    Growl.Success("开启清洗成功");
                }
                else
                {
                    Growl.Warning("开启清洗失败");
                }

            });
            StopCleanCommand = new DelegateCommand<CommunicateData>((addr) =>
            {
                var res = _CoreService.SendData(addr, false);
                if (res)
                {
                    Growl.Success("关闭清洗成功");
                }
                else
                {
                    Growl.Warning("关闭清洗失败");
                }

            });

        }

    }
}
