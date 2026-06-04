
using CEPCSYS.SharedKernel.Extensions;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CEPCSYS.SharedKernel.DTOs.ElectrofluidModels
{
   public  class ElectrofluidSignal : BindableBase
    {

        // 枚举选项（静态的，所有实例共享）
        private static readonly List<KeyValuePair<ElectrofluidWaveEnum, string>> _waveTypeItems =
        EnumHelper.GetEnumItems<ElectrofluidWaveEnum>();
        public static List<KeyValuePair<ElectrofluidWaveEnum, string>> WaveTypeItems => _waveTypeItems;


        private static readonly List<KeyValuePair<SignalOutputChannelEnum, string>> _channelTypeItems =
        EnumHelper.GetEnumItems<SignalOutputChannelEnum>();
        public static List<KeyValuePair<SignalOutputChannelEnum, string>> ChannelTypeItems => _channelTypeItems;
        // 波形参数
        private ElectrofluidWaveEnum _waveType;
        public ElectrofluidWaveEnum WaveType
        {
            get => _waveType;
            set => SetProperty(ref _waveType, value);
        }

        private SignalOutputChannelEnum _channelType=SignalOutputChannelEnum.Channel1;
        public SignalOutputChannelEnum ChannelType
        {
            get => _channelType;
            set => SetProperty(ref _channelType, value);
        }

        //频率
        private double _frequency = 500;
        public double Frequency
        {
            get => _frequency;
            set
            {
                if (SetProperty(ref _frequency, value))
                {
                    RaisePropertyChanged(nameof(OutputVoltage));
                }
            }
        }

        //幅度
        private double _amplitude = 1;
        public double Amplitude
        {
            get => _amplitude;
            set
            {
                if (SetProperty(ref _amplitude, value))
                {
                    RaisePropertyChanged(nameof(OutputVoltage));
                    RaisePropertyChanged(nameof(Offset));
                }
            }
        }

        //偏移电压
        public double Offset => Amplitude / 2;
        //private double _offset = 1;
        //public double Offset
        //{
        //    get => _offset;
        //    set => SetProperty(ref _offset, value);
        //}

        //起始相位
        private double _phase = 90;
        public double Phase
        {
            get => _phase;
            set => SetProperty(ref _phase, value);
        }

        //最大最小瞬时电压
        private double _minVoltage;
        public double MinVoltage
        {
            get => _minVoltage;
            set => SetProperty(ref _minVoltage, value);
        }
        private double _maxVoltage;
        public double MaxVoltage
        {
            get => _maxVoltage;
            set => SetProperty(ref _maxVoltage, value);
        }
        // 放大器参数
        private int _gain = 100;
        public int Gain
        {
            get => _gain;
            set
            {
                if (SetProperty(ref _gain, value))
                {
                    // 增益变化时，通知依赖它的属性
                    RaisePropertyChanged(nameof(OutputVoltage));
                }
            }
        }

        //private double _outputVoltage;
        //public double OutputVoltage
        //{
        //    get => _outputVoltage;
        //    set => SetProperty(ref _outputVoltage, value);
        //}


        // 计算属性（输出电压）

        public double OutputVoltage
        {
            get
            {
                // 根据您的公式修改这里
                return Amplitude * Gain;
               
            }
        }
        // 构造函数
        public ElectrofluidSignal() { }


        #region 某些波形特有
        // 方波特有  占空比
        private double _dutyCycle = 50;
        public double DutyCycle
        {
            get => _dutyCycle;
            set => SetProperty(ref _dutyCycle, Math.Clamp(value, 0, 100));
        }

        // 锯齿波特有 对称性
        private double _symmetry = 100; // 0~100，100%为上升锯齿
        public double Symmetry
        {
            get => _symmetry;
            set => SetProperty(ref _symmetry, Math.Clamp(value, 0, 100));
        }

        // 脉冲波特有 上升时间
        private double _riseTime = 1e-6; // 1us
        public double RiseTime
        {
            get => _riseTime;
            set => SetProperty(ref _riseTime, Math.Max(value, 0));
        }
        //脉宽
        private double _pulseWidth = 10e-6; // 10us
        public double PulseWidth
        {
            get => _pulseWidth;
            set => SetProperty(ref _pulseWidth, Math.Max(value, 0));
        }
        //下降时间
        private double _fallTime = 1e-6;
        public double FallTime
        {
            get => _fallTime;
            set => SetProperty(ref _fallTime, Math.Max(value, 0));
        }

        // 任意波特有
        private double[] _arbSamples;//任意样本 数组
        public double[] ArbSamples
        {
            get => _arbSamples;
            set => SetProperty(ref _arbSamples, value);
        }

        private double _arbSampleRate = 1000; // 默认1kHz
        public double ArbSampleRate//样本率
        {
            get => _arbSampleRate;
            set => SetProperty(ref _arbSampleRate, value);
        }

        #endregion

        #region 绘制波形
        public List<Point> GeneratePoints(double sampleRate, double duration)
        {
            switch (WaveType)
            {
                case ElectrofluidWaveEnum.SIN:
                    return GenerateSinePoints(sampleRate, duration);
                case ElectrofluidWaveEnum.SQU:
                    return GenerateSquarePoints(sampleRate, duration);
                //case ElectrofluidWaveEnum.RAMP:
                //    return GenerateRampPoints(sampleRate, duration);
                //case ElectrofluidWaveEnum.Pulse:
                //    return GeneratePulsePoints(sampleRate, duration);
                //case ElectrofluidWaveEnum.DC:
                //    return GenerateDCPoints(sampleRate, duration);
                //case ElectrofluidWaveEnum.Arbitrary:
                //    return GenerateArbPoints(sampleRate, duration);
                default:
                    return new List<Point>();
            }
        }

        #region 正弦波
        private List<Point> GenerateSinePoints(double sampleRate, double duration)
        {
            int count = (int)(sampleRate * duration);
            var points = new List<Point>(count);
            double dt = 1.0 / sampleRate;
            double omega = 2 * Math.PI * Frequency;
            double phaseRad = Phase * Math.PI / 180; // 假设 Phase 以度为单位
            for (int i = 0; i < count; i++)
            {
                double t = i * dt;
                double y = Offset + Amplitude * Math.Sin(omega * t + phaseRad);
                points.Add(new Point(t, y));
            }
            return points;
        }
        #endregion
        #region 方波
        private List<Point> GenerateSquarePoints(double sampleRate, double duration)
        {
            var points = new List<Point>();
            double period = 1.0 / Frequency;
            double highTime = period * DutyCycle / 100.0;
            double lowValue = Offset - Amplitude;  // 假设双极性
            double highValue = Offset + Amplitude;
            double dt = 1.0 / sampleRate;
            double t = 0;
            while (t < duration)
            {
                double timeInPeriod = t % period;
                bool isHigh = timeInPeriod < highTime;
                double currentY = isHigh ? highValue : lowValue;
                points.Add(new Point(t, currentY));

                // 检查下一个采样点是否跨越跳变沿
                double nextT = t + dt;
                if (nextT >= duration) break;
                double nextTimeInPeriod = nextT % period;
                bool nextIsHigh = nextTimeInPeriod < highTime;
                if (isHigh != nextIsHigh)
                {
                    // 在跳变时刻插入一个点（表示跳变开始），但为了避免重复 x，我们可以在 nextT 处同时画两个点
                    // 或者直接添加当前值到 nextT（但会造成斜线）。更干净的做法是：在跳变沿插入两个点
                    points.Add(new Point(nextT, currentY)); // 结束当前电平
                    points.Add(new Point(nextT, nextIsHigh ? highValue : lowValue)); // 开始新电平
                    t = nextT; // 跳过已处理的 dt（注意循环会自增 dt，所以这里需要小心）
                               // 简单起见，我们可以让循环按 dt 步进，不手动干预，但跳变沿会变成斜线。
                               // 为了得到垂直边，推荐在跳变时刻插入两个点，然后让循环继续。
                }
                t = nextT; // 如果上面已经处理了 nextT，这里重复了，所以需要调整逻辑
            }
            return points;
        }
        #endregion
        #region 锯齿波
        private List<Point> GenerateRampPoints(double sampleRate, double duration)
        {
            var points = new List<Point>();
            double dt = 1.0 / sampleRate;
            double T = 1.0 / Frequency;
            double riseTime = T * Symmetry / 100.0;
            double lowValue = Offset - Amplitude;
            double highValue = Offset + Amplitude;

            for (double t = 0; t < duration; t += dt)
            {
                double timeInPeriod = t % T;
                double y;
                if (timeInPeriod < riseTime)
                {
                    // 上升段
                    y = lowValue + (highValue - lowValue) * (timeInPeriod / riseTime);
                }
                else
                {
                    // 下降段（或瞬间跳变）
                    if (riseTime == 0)
                        y = highValue; // 对称性 0：瞬间上升，其余时间高电平？需要明确
                    else if (riseTime == T)
                        y = lowValue;  // 对称性 100：瞬间下降，其余时间低电平
                    else
                    {
                        // 三角波：下降段
                        double fallSegment = timeInPeriod - riseTime;
                        y = highValue - (highValue - lowValue) * (fallSegment / (T - riseTime));
                    }
                }
                points.Add(new Point(t, y));
            }
            return points;
        }
        #endregion
        #region 脉冲波
        private List<Point> GeneratePulsePoints(double sampleRate, double duration)
        {
            var points = new List<Point>();
            double dt = 1.0 / sampleRate;
            double T = 1.0 / Frequency; // 固定周期
            double lowValue = Offset - Amplitude;
            double highValue = Offset + Amplitude;

            for (double t = 0; t < duration; t += dt)
            {
                double timeInPeriod = t % T;
                double y;
                if (timeInPeriod < RiseTime)
                {
                    // 上升段
                    y = lowValue + (highValue - lowValue) * (timeInPeriod / RiseTime);
                }
                else if (timeInPeriod < RiseTime + PulseWidth)
                {
                    // 高电平段
                    y = highValue;
                }
                else if (timeInPeriod < RiseTime + PulseWidth + FallTime)
                {
                    // 下降段
                    double fallElapsed = timeInPeriod - (RiseTime + PulseWidth);
                    y = highValue - (highValue - lowValue) * (fallElapsed / FallTime);
                }
                else
                {
                    // 低电平段
                    y = lowValue;
                }
                points.Add(new Point(t, y));
            }
            return points;
        }
        #endregion
        #region 直流
        private List<Point> GenerateDCPoints(double sampleRate, double duration)
        {
            // 直流只需要两个点
            return new List<Point>
    {
        new Point(0, Offset),
        new Point(duration, Offset)
    };
        }
        #endregion
        #region 任意波
        private List<Point> GenerateArbPoints(double sampleRate, double duration)
        {
            var points = new List<Point>();
            if (ArbSamples == null || ArbSamples.Length == 0)
                return points;

            double dt = 1.0 / sampleRate;
            double period = ArbSamples.Length / ArbSampleRate; // 原始波形周期
            double sampleInterval = 1.0 / ArbSampleRate;       // 原始采样间隔

            for (double t = 0; t < duration; t += dt)
            {
                double modT = t % period; // 在周期内的位置
                int index = (int)(modT / sampleInterval); // 对应原始点索引
                if (index >= ArbSamples.Length) index = ArbSamples.Length - 1;
                double y = ArbSamples[index];
                points.Add(new Point(t, y));
            }
            return points;
        }
        #endregion
        #endregion
    }
}
