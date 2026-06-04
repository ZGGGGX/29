
using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resistor.WPF.ViewModels.CNCHelper.Motion
{
    public class CoordinateControlViewModel:BindableBase
    {

        public ObservableCollection<AxisModel> Axes { get; }
        public CoordinateSystemModel _CoordSystem {  get; set; }
        MachineCoreService _CoreService { get; set; }
        List<CoordinateSystemOffsetConfig> _CoordSysOffsetConfigs {  get; set; } = new List<CoordinateSystemOffsetConfig>();
        List<AxisMachineConfig> _AxisMachineConfigs  { get; set; } = new List<AxisMachineConfig>();
        HardwareModule cncModule;

        public CoordinateControlViewModel(MachineCoreService coreService)
        {

            _CoreService = coreService;
            _CoordSysOffsetConfigs = _CoreService.GetMachineConfig().CoordinateOffsetSysyemsConfigs;
            _AxisMachineConfigs = _CoreService.GetMachineConfig().AxisMachineConfigs;
            cncModule = _CoreService.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.HardwareId == "CNC_001");
            _CoordSystem = new CoordinateSystemModel(_CoordSysOffsetConfigs);

            Axes = new ObservableCollection<AxisModel>
            {
                new AxisModel(AxisEnum.X,_CoordSystem){
                        SoftLimitMin = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.X).SoftLimitMin,
                        SoftLimitMax = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.X).SoftLimitMax
                    },
                new AxisModel(AxisEnum.Y,_CoordSystem){
                        SoftLimitMin = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.Y).SoftLimitMin,
                        SoftLimitMax = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.Y).SoftLimitMax
                    },
                new AxisModel(AxisEnum.Z,_CoordSystem){
                        SoftLimitMin = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.Z).SoftLimitMin,
                        SoftLimitMax = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.Z).SoftLimitMax
                    },
                new AxisModel(AxisEnum.A,_CoordSystem){
                        SoftLimitMin = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.A).SoftLimitMin,
                        SoftLimitMax = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.A).SoftLimitMax
                    },
                new AxisModel(AxisEnum.C,_CoordSystem){
                        SoftLimitMin = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.C).SoftLimitMin,
                        SoftLimitMax = _AxisMachineConfigs.First(c => c.Axis == AxisEnum.C).SoftLimitMax
                    },

            };


            PositiveCommand = new DelegateCommand<AxisModel>(axis => Move(axis, true));
            NegativeCommand = new DelegateCommand<AxisModel>(axis => Move(axis, false));


            // 构造函数中初始化命令
            SingleAxisZeroCommand = new DelegateCommand<AxisModel>(OnSingleAxisZero);
            AllAxesZeroCommand = new DelegateCommand(OnAllAxesZero);


            //坐标系登录
            // 构建坐标系类型列表：先加入 Machine，再加入配置中的各个工件坐标系
            // 构建工件坐标系列表（从配置中提取）
            var workTypes = _CoordSysOffsetConfigs.Select(c => c.CoordType).ToList();
            WorkCoordinateTypes = workTypes;

            // 构建下拉框列表：机械坐标 + 工件坐标系
            var dropdownTypes = new List<CoordinateType> { CoordinateType.Machine };
            dropdownTypes.AddRange(workTypes);
            AllCoordinateTypesForDropdown = dropdownTypes;

            ActivateCoordinateCommand = new DelegateCommand<object>(OnActivateCoordinate);
            // 启动定时器，定期从硬件读取机械坐标
            StartCoordinatePolling();
        }


      
        private void StartCoordinatePolling()
        {
            var timer = new System.Timers.Timer(100); // 100毫秒轮询一次
            timer.Elapsed += (sender, e) =>
            {
                // 注意：在UI线程外获取数据后，需通过Dispatcher更新到AxisModel
                foreach (var axis in Axes) 
                {
                    int macro = _AxisMachineConfigs.FirstOrDefault(c => c.Axis == axis.Axis)?.MachineCoordMacro ?? 0;
                    if (macro != 0)
                    {
                        double newValue = _CoreService._CNCOperationService.ReadData(cncModule.HardwareId, Convert.ToString(macro)); // 假设有此方法
                                                                         // 由于定时器在后台线程，需要切换到UI线程更新
                        System.Windows.Application.Current.Dispatcher.Invoke(() =>
                        {
                            axis.UpdateMachineCoord(newValue);
                        });
                    }

                }
            };
            timer.Start();
        }
        private void OnActivateCoordinate(object type)
        {
           
        }

        public DelegateCommand<AxisModel> PositiveCommand { get; set; }
        public DelegateCommand<AxisModel> NegativeCommand { get; set; }
        public DelegateCommand<object> ActivateCoordinateCommand { get; set; }




        private void Move(AxisModel axis, bool positive)
        {
            if (axis == null) return;
            double delta = positive ? axis.Step : -axis.Step;
            double newPos = axis.MachineCoord + delta;

            // 线性轴限位检查
            if (axis.Type == AxisType.Linear)
            {
                if (newPos < axis.SoftLimitMin || newPos > axis.SoftLimitMax)
                {
                    //AddLog($"{axis.Axis}轴移动被阻止：目标位置 {newPos:F3} 超出软限位 [{axis.SoftLimitMin:F1}, {axis.SoftLimitMax:F1}]", true);
                    return;
                }
            }
            // 旋转轴不做限位检查（或根据需要加上模运算）

            string gcode = $"G91 G01 {axis.Axis}{(delta >= 0 ? "+" : "")}{Math.Abs(delta):F4} F{axis.Feed:F0}";
            _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, gcode);

        }
        #region 整体归0

        public DelegateCommand<AxisModel> SingleAxisZeroCommand { get; set; }
        public DelegateCommand AllAxesZeroCommand { get; set; }
        private void OnSingleAxisZero(AxisModel axis)
        {
            if (axis == null) return;
            string gcode;
            if (_CoordSystem.ActiveSystem == CoordinateType.Machine)
            {
                // 机械坐标：移动到机械原点（例如 X0）
                gcode = $"G53 {axis.Axis}0";
            }
            else
            {
                // 工件坐标：移动到当前工件坐标系下的零点
                // 例如：G90 G54 X0
                gcode = $"G90 {_CoordSystem.ActiveSystem} {axis.Axis}0";
            }
            _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, gcode);

        }

        private void OnAllAxesZero()
        {
            string gcode;
            if (_CoordSystem.ActiveSystem == CoordinateType.Machine)
            {
                // 所有轴回机械原点（G28 或 G53 X0 Y0 Z0 A0 C0）
                gcode = "G28"; // 或者 "G53 X0 Y0 Z0 A0 C0"
            }
            else
            {
                // 所有轴移动到当前工件坐标系原点
                gcode = $"G90 {_CoordSystem.ActiveSystem} X0 Y0 Z0 A0 C0";
            }
            _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId,gcode);
        }
        #endregion

        #region 坐标登录模块
        
        // 用于卡片登录的列表（仅工件坐标系，不包含机械坐标）
        private List<CoordinateType> _workCoordinateTypes;
        public List<CoordinateType> WorkCoordinateTypes
        {
            get => _workCoordinateTypes;
            set => SetProperty(ref _workCoordinateTypes, value);
        }

        // 用于下拉框的列表（包含机械坐标 + 工件坐标系）
        private List<CoordinateType> _allCoordinateTypesForDropdown;
        public List<CoordinateType> AllCoordinateTypesForDropdown
        {
            get => _allCoordinateTypesForDropdown;
            set => SetProperty(ref _allCoordinateTypesForDropdown, value);
        }


        #endregion

    }
}
