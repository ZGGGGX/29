
using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System.Windows;


namespace Resistor.WPF.ViewModels.Sprinkler
{
    class SprinklerManagementViewModel : BindableBase
    {
        private readonly IRegionManager _regionManager;
        IEventAggregator _eventAggregator;
        MachineCoreService _CoreService;

        public SprinklerManagementViewModel(IRegionManager regionManager, MachineCoreService CoreService, IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
            _CoreService = CoreService;
            _regionManager = regionManager;
            _eventAggregator.GetEvent<StationHaedChangedEvent>().Subscribe(FreshStation);
            LoadDistinctWorkstations();
        }


       public async Task LoadDistinctWorkstations()
        {
            // 延迟0.1秒（不阻塞UI线程）
            await Task.Delay(10);
            // 确保在UI线程操作区域

            if (_regionManager.Regions.ContainsRegionWithName("WorkstationRegion"))
                {

                    foreach (var workstation in _CoreService.GetMachineConfig().Workstations)
                    {
                        // 动态向区域添加视图（自动生成 TabItem）
                        //var regionName = $"WorkstationRegion_{workstation.StationName}";
                        var viewName = GetCurViewname(workstation);
                        _regionManager.RequestNavigate(
                            "WorkstationRegion",
                            viewName,
                            new NavigationParameters { { "curworkstation", workstation }//导航参数把工位信息带给具体的工位ViewModel
                            }
                        );
                    }
                }
            }
        private void FreshStation(List<int> changedStationIndexes)
        {
            //_CoreService.ReloadMachineConfig();
             if (!_regionManager.Regions.ContainsRegionWithName("WorkstationRegion") || !changedStationIndexes.Any())
                return;

            var region = _regionManager.Regions["WorkstationRegion"];

            // 1. 只读取一次配置文件
          
            var allWorkstations = _CoreService.GetMachineConfig().Workstations.ToList();
            // 1. 保存当前所有视图的引用和位置
            var currentViews = region.Views.ToList();

            // 2. 清除整个区域
            foreach (var view in currentViews)
            {
                region.Remove(view);
            }


            // 3. 按顺序重新添加所有视图
            foreach (var workstation in allWorkstations)
            {
                string viewName = GetCurViewname(workstation);

                if (changedStationIndexes.Contains(workstation.StationIndex))
                {
                    // 这个工位需要更新
                    viewName = GetCurViewname(allWorkstations[workstation.StationIndex-1]); // 使用传入的sta
                }
                
              

                _regionManager.RequestNavigate(
                    "WorkstationRegion",
                    viewName
        ,
                    new NavigationParameters { { "curworkstation", workstation } }
                );
            }

            //if (_CoreService.GetMachineConfig().Type == "5X_M")
            //{
            //    //重新开启PLC的监控任务
            //    Task.Delay(2000);
            //    var hardwaremodule = _CoreService.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.Name == "西门子");
            //    _CoreService.ReConnect(hardwaremodule);
            //    //_CoreService._BusinessManage.S
            //}
            //// 2. 批量更新有变动的工位
            //foreach (var stationIndex in changedStationIndexes)
            //{
            //    var newWorkstation = allWorkstations.FirstOrDefault(w => w.StationIndex == stationIndex);
            //    if (newWorkstation != null)
            //    {
            //        // 找到对应的旧视图并替换
            //        var oldView = region.Views
            //            .OfType<FrameworkElement>()
            //            .FirstOrDefault(v => v.DataContext is Workstation station && station.StationIndex == stationIndex);

            //        if (oldView != null)
            //        {
            //            region.Remove(oldView);

            //            _regionManager.RequestNavigate(
            //                "WorkstationRegion",
            //                GetCurViewname(newWorkstation),
            //                new NavigationParameters { { "curworkstation", newWorkstation } }
            //            );
            //        }
            //    }
            //}
        }

        //private void FreshStation(Workstation sta)
        //{
        //    _CoreService.ReloadMachineConfig();


        //    if (!_regionManager.Regions.ContainsRegionWithName("WorkstationRegion"))
        //        return;

        //    var region = _regionManager.Regions["WorkstationRegion"];

        //    var workstations = _CoreService.GetMachineConfig().Workstations.ToList();
        //    // 1. 保存当前所有视图的引用和位置
        //    var currentViews = region.Views.ToList();

        //    // 2. 清除整个区域
        //    foreach (var view in currentViews)
        //    {
        //        region.Remove(view);
        //    }


        //    // 3. 按顺序重新添加所有视图
        //    foreach (var workstation in workstations)
        //    {
        //        string viewName = GetCurViewname(workstation);

        //        if (workstation.StationIndex == sta.StationIndex)
        //        {
        //            // 对于要刷新的工位，使用新的视图
        //            viewName = GetCurViewname(sta); // 使用传入的sta
        //        }

        //        _regionManager.RequestNavigate(
        //            "WorkstationRegion",
        //            viewName
        //,
        //            new NavigationParameters { { "curworkstation", workstation } }
        //        );
        //    }

        //}


        private string GetCurViewname(Workstation station)
        {
            switch (station.WorkHeadType)
            {
                case WorkHeadTypeEnum.DirectWritePrintHead:
                    //1、拿到视图名称
                    return "DirectWritingView";
                case WorkHeadTypeEnum.InkjetPrintHead:
                    return  "InkjetView";
                case WorkHeadTypeEnum.PiezoValvePrintHead:
                    return "PiezoValveView";
                case WorkHeadTypeEnum.UVLight:
                    return "UVView";
                case WorkHeadTypeEnum.NIRLight:
                    return "NIRView";
                case WorkHeadTypeEnum.LaserRangerHead:
                    return "LaserRangerView";
                case WorkHeadTypeEnum.ProbeHead:
                    return "ProbeView";
                case WorkHeadTypeEnum.AerosolPrintHead:
                    return "AerosolView";
                case WorkHeadTypeEnum.ElectroFluidPrintHead:
                    return "ElectroFluidView";
                         case WorkHeadTypeEnum.unActive:
                   
                    return "UnActiveView"; 
                default:
                    return "UnActiveView";
               
            }

           
        }
     
    }
}
         

