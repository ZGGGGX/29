using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using CEPCSYS.SharedKernel.Enums;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels
{

    public enum AxisEnum
    {
        X,
        Y,
        Z,
        A,
        C
    }

    public enum AxisType
        {
            Linear,   // 线性轴（X,Y,Z）步长0.1mm 速度默认200-300mm/min 单位  mm / mm/min
             Rotary    // 旋转轴（A,C）  步长0.5°  速度默认100°/min   单位 deg / °/min
    }

    public class AxisModel : BindableBase
    {
        
        private readonly CoordinateSystemModel _coordSystem;

        public AxisEnum Axis { get; }

        public AxisType Type => (Axis == AxisEnum.X || Axis == AxisEnum.Y || Axis == AxisEnum.Z)
                                ? AxisType.Linear
                                : AxisType.Rotary;
        public string Unit => Type == AxisType.Linear ? "mm" : "deg";
        public string SpeedUnit => Type == AxisType.Linear ? "mm/min" : "°/min";

        // 步长选项
        public double[] StepOptions { get; } = { 0.01, 0.1, 1};

        private double _step;
        public double Step
        {
            get => _step;
            set => SetProperty(ref _step, value);
        }

        private double _feed;
        public double Feed
        {
            get => _feed;
            set => SetProperty(ref _feed, value);
        }

        private double _machineCoord;
        public double MachineCoord
        {
            get => _machineCoord;
            set => SetProperty(ref _machineCoord, value);
        }

        // 直接从控制器读取的当前工件坐标（可选）
        private double? _directWorkCoord;
        public double? DirectWorkCoord
        {
            get => _directWorkCoord;
            set => SetProperty(ref _directWorkCoord, value);
        }

        private bool _useDirectWorkCoord = false;
        public bool UseDirectWorkCoord
        {
            get => _useDirectWorkCoord;
            set => SetProperty(ref _useDirectWorkCoord, value);
        }

        // 显示坐标：根据模式选择直接工件坐标或机械坐标减偏移
        public double DisplayCoord
        {
            get
            {
                if (UseDirectWorkCoord && DirectWorkCoord.HasValue)
                    return DirectWorkCoord.Value;
                else
                    return MachineCoord - _coordSystem.GetCurrentOffset(Axis);
            }
        }
        private double _softLimitMin;
        public double SoftLimitMin
        {
            get => _softLimitMin;
            set => SetProperty(ref _softLimitMin, value);
        }

        private double _softLimitMax;
        public double SoftLimitMax
        {
            get => _softLimitMax;
            set => SetProperty(ref _softLimitMax, value);
        }
        //public DelegateCommand PositiveCommand { get; }
        //public DelegateCommand NegativeCommand { get; }

        public AxisModel(AxisEnum axis, CoordinateSystemModel coordSystem)
        {
            Axis = axis;
            
            _coordSystem = coordSystem;

            // 根据轴类型预设步长/速度
            if (Type == AxisType.Linear)
            {
                Step = (axis == AxisEnum.Z) ? 0.05 : 0.1;
                Feed = (axis == AxisEnum.Z) ? 200 : 300;
            }
            else
            {
                Step = 0.5;
                Feed = 100;
            }

            //PositiveCommand = new DelegateCommand(() => Move(true));
            //NegativeCommand = new DelegateCommand(() => Move(false));

            // 监听坐标系切换或直接工件坐标变化，刷新显示
            _coordSystem.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(CoordinateSystemModel.ActiveSystem))
                    RaisePropertyChanged(nameof(DisplayCoord));
            };
            this.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(MachineCoord) ||
                    e.PropertyName == nameof(DirectWorkCoord) ||
                    e.PropertyName == nameof(UseDirectWorkCoord))
                    RaisePropertyChanged(nameof(DisplayCoord));
            };
        }

        private void Move(bool positive)
        {
            double delta = positive ? Step : -Step;
            string moveValue = delta >= 0 ? $"+{delta:F4}" : $"{delta:F4}";
            string gcode = $"G91 G01 {Axis}{moveValue} F{Feed:F0}";
            //_remote.SendCommand(gcode);
            // 注意：机械坐标会由外部定时器更新，这里不直接修改 MachineCoord
        }

        // 外部调用，用于刷新机械坐标
        public void UpdateMachineCoord(double value)
        {
            MachineCoord = value;
        }

        // 外部调用，用于刷新直接工件坐标（如果使用该模式）
        public void UpdateDirectWorkCoord(double value)
        {
            DirectWorkCoord = value;
        }

        /// <summary>
        ///// 手动刷新显示坐标（当外部改变了偏移量时调用）
        ///// </summary>
        //public void RefreshDisplayCoord()
        //{
        //    RaisePropertyChanged(nameof(DisplayCoord));
        //}
    }
} 
