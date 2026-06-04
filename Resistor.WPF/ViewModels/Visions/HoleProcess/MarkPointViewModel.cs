using CEPCSYS.Application;
using CEPCSYS.BusinessService.Interfaces;
using CEPCSYS.Image.Core;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.RtcpModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using Newtonsoft.Json;
using OpenCvSharp;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using Resistor.WPF.Evnets;

namespace Resistor.WPF.ViewModels.Visions.HoleProcess
{
    class MarkPointViewModel : BindableBase
    {
        private readonly IEventAggregator _eventAggregator;
        MachineCoreService _CoreService;
        HardwareModule cncModule;

        public MarkPointViewModel(IEventAggregator eventAggregator, MachineCoreService coreService)
        {
            _eventAggregator = eventAggregator;
            _CoreService = coreService;

            cncModule = _CoreService.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.HardwareId == "CNC_001");

            _eventAggregator.GetEvent<SyncFrameEvent>().Subscribe(OnFrameReceived);
            _eventAggregator.GetEvent<PxCalibrationUpdateEvent>().Subscribe(LoadCalibrationDataFromJson);

            // 加载标定数据
            LoadCalibrationDataFromJson();

            // 初始化命令
            AutoDetectCommand = new DelegateCommand(OnAutoDetect);
            CalcFromAutoCommand = new DelegateCommand(OnCalcFromAuto);
            SetFromCurrentPos1Command = new DelegateCommand(() => SetManualPointFromCurrent(1));
            SetFromCurrentPos2Command = new DelegateCommand(() => SetManualPointFromCurrent(2));
            CenterCalibrateCommand = new DelegateCommand(OnCenterCalibrate);
            CalcFromManualCommand = new DelegateCommand(OnCalcFromManual);
            ApplyG68Command = new DelegateCommand(OnApplyG68);
            ResetAngleCommand = new DelegateCommand(() => RotationAngle = 0);

            // 加载标定参数（从配置读取）
            LoadCalibrationParameters();
        }

        private void OnFrameReceived(BitmapSource frame)
        {
            _currentFrame = frame;
        }

        // 标定数据集合
        private ObservableCollection<CalibrationCoefficient> _calibrationData;
        // 倍率选项（从标定数据中提取的唯一倍率）
        private List<double> _magnificationOptions;
        // 当前选中的倍率
        private double _selectedMagnification;

        // 标定参数（使用像素/毫米单位，直接取自 CalibrationCoefficient.标定系数）
        private double _pixelPerMm = 100.0;            // 每毫米像素数（pixel/mm），默认100
        private double _cameraCenterX = 0;             // 相机中心对应机械坐标 X（标定获得）
        private double _cameraCenterY = 0;             // 相机中心对应机械坐标 Y
        private double _imageCenterX = 320;            // 图像中心 X（像素）
        private double _imageCenterY = 240;            // 图像中心 Y（像素）

        // 当前相机帧
        private BitmapSource _currentFrame;

        // 自动模式检测到的两个 Mark 点机械坐标
        private double _autoMark1X, _autoMark1Y, _autoMark2X, _autoMark2Y;

        // 手动模式输入的坐标
        private string _manualMark1X, _manualMark1Y, _manualMark2X, _manualMark2Y;

        // Mark点类型
        private string _markType = "圆形";
        private double _refAngle = 0;
        private double _rotationAngle = 0;
        private double _radValue = 0;

        // 可供选择的 Mark 类型
        public List<KeyValuePair<string, string>> MarkTypeItems { get; } = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("圆形", "圆形"),
            new KeyValuePair<string, string>("十字", "十字")
        };

        // 属性
        public string MarkType { get => _markType; set => SetProperty(ref _markType, value); }
        public double RefAngle { get => _refAngle; set => SetProperty(ref _refAngle, value); }

        public List<double> MagnificationOptions
        {
            get => _magnificationOptions;
            set => SetProperty(ref _magnificationOptions, value);
        }

        public double SelectedMagnification
        {
            get => _selectedMagnification;
            set
            {
                if (SetProperty(ref _selectedMagnification, value))
                {
                    UpdatePixelPerMmFromSelectedMagnification();
                }
            }
        }

        public double AutoMark1X { get => _autoMark1X; set => SetProperty(ref _autoMark1X, value); }
        public double AutoMark1Y { get => _autoMark1Y; set => SetProperty(ref _autoMark1Y, value); }
        public double AutoMark2X { get => _autoMark2X; set => SetProperty(ref _autoMark2X, value); }
        public double AutoMark2Y { get => _autoMark2Y; set => SetProperty(ref _autoMark2Y, value); }

        public string ManualMark1X { get => _manualMark1X; set => SetProperty(ref _manualMark1X, value); }
        public string ManualMark1Y { get => _manualMark1Y; set => SetProperty(ref _manualMark1Y, value); }
        public string ManualMark2X { get => _manualMark2X; set => SetProperty(ref _manualMark2X, value); }
        public string ManualMark2Y { get => _manualMark2Y; set => SetProperty(ref _manualMark2Y, value); }

        public double RotationAngle { get => _rotationAngle; set => SetProperty(ref _rotationAngle, value); }
        public double RadValue { get => _radValue; set => SetProperty(ref _radValue, value); }

        // 命令
        public DelegateCommand AutoDetectCommand { get; }
        public DelegateCommand CalcFromAutoCommand { get; }
        public DelegateCommand SetFromCurrentPos1Command { get; }
        public DelegateCommand SetFromCurrentPos2Command { get; }
        public DelegateCommand CenterCalibrateCommand { get; }
        public DelegateCommand CalcFromManualCommand { get; }
        public DelegateCommand ApplyG68Command { get; }
        public DelegateCommand ResetAngleCommand { get; }

        #region 相机倍率

        // 从 JSON 文件加载标定数据
        private void LoadCalibrationDataFromJson()
        {
            string filePath = "calibration_data.json";
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    var data = JsonConvert.DeserializeObject<ObservableCollection<CalibrationCoefficient>>(json);
                    if (data != null && data.Count > 0)
                    {
                        _calibrationData = data;
                        // 提取唯一倍率列表，去重排序
                        var mags = _calibrationData.Select(c => c.倍率).Distinct().OrderBy(m => m).ToList();
                        MagnificationOptions = mags;
                        if (MagnificationOptions.Count > 0)
                        {
                            SelectedMagnification = MagnificationOptions.First();
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"加载标定数据失败: {ex.Message}");
                }
            }
            else
            {
                // 如果没有标定文件，使用默认倍率选项
                MagnificationOptions = new List<double> { 1, 2, 5, 10 };
                SelectedMagnification = 1;
            }
        }

        // 根据选中倍率更新每毫米像素数（直接使用存储的标定系数）
        private void UpdatePixelPerMmFromSelectedMagnification()
        {
            if (_calibrationData != null)
            {
                var coeff = _calibrationData.FirstOrDefault(c => Math.Abs(c.倍率 - SelectedMagnification) < 0.001);
                if (coeff != null && coeff.标定系数 > 0)
                {
                    // 标定系数 = 像素个数 / 实际长度 (pixel/mm)
                    _pixelPerMm = coeff.标定系数;
                }
                else
                {
                    // 容错：使用默认值
                    _pixelPerMm = 100.0;
                }
            }
            else
            {
                // 默认按倍率估算（例如1倍时100 pixel/mm，2倍时200 pixel/mm，可根据实际调整）
                _pixelPerMm = 100.0 * SelectedMagnification;
            }
        }

        private void LoadCalibrationParameters()
        {
            // 从配置读取相机中心机械坐标、图像中心等（实际应从标定结果获取）
            _cameraCenterX = 0;
            _cameraCenterY = 0;
            _imageCenterX = 640 / 2.0;
            _imageCenterY = 480 / 2.0;
        }

        // 像素坐标转机械坐标（使用 pixel/mm 单位）
        private (double x, double y) PixelToMachine(double u, double v)
        {
            // 偏移像素转换为毫米：像素差 / (像素/毫米) = 毫米差
            double x = _cameraCenterX + (u - _imageCenterX) / _pixelPerMm;
            double y = _cameraCenterY + (v - _imageCenterY) / _pixelPerMm;
            return (x, y);
        }
        #endregion

        // 自动识别双Mark点
        private async void OnAutoDetect()
        {
            if (_currentFrame == null)
            {
                // 无图像时模拟随机生成两个点
                Random rand = new Random();
                AutoMark1X = rand.Next(50, 150);
                AutoMark1Y = rand.Next(50, 150);
                AutoMark2X = rand.Next(200, 300);
                AutoMark2Y = rand.Next(200, 300);
                return;
            }

            using Mat image = _CoreService._ImageProcessingService.BitmapSourceToMat(_currentFrame);
            if (image == null) return;

            var gray = _CoreService._ImageProcessingService.ConvertToGray(image);
            var blurred = _CoreService._ImageProcessingService.GaussianBlur(gray, 1.5);

            List<Point2f> centers = new List<Point2f>();
            if (MarkType == "圆形")
            {
                var circles = _CoreService._ImageProcessingService.HoughCircles(blurred, 1, 20, 50, 30, 10, 100);
                foreach (var c in circles)
                    centers.Add(new Point2f(c.Center.X, c.Center.Y));
            }
            else
            {
                var binary = _CoreService._ImageProcessingService.AdaptiveThreshold(blurred, AdaptiveThresholdTypes.MeanC, ThresholdTypes.BinaryInv, 31, -10);
                var closed = _CoreService._ImageProcessingService.Close(binary, 3);
                var center = _CoreService._ImageProcessingService.DetectCrossCenter(closed);
                if (center.HasValue) centers.Add(center.Value);
            }

            if (centers.Count < 2)
            {
                return;
            }

            // 取距离图像中心最近的两个点
            centers.Sort((a, b) =>
                (Math.Pow(a.X - _imageCenterX, 2) + Math.Pow(a.Y - _imageCenterY, 2))
                    .CompareTo(Math.Pow(b.X - _imageCenterX, 2) + Math.Pow(b.Y - _imageCenterY, 2)));
            var p1 = centers[0];
            var p2 = centers[1];

            (double mx1, double my1) = PixelToMachine(p1.X, p1.Y);
            (double mx2, double my2) = PixelToMachine(p2.X, p2.Y);
            AutoMark1X = mx1;
            AutoMark1Y = my1;
            AutoMark2X = mx2;
            AutoMark2Y = my2;
        }

        private void OnCalcFromAuto()
        {
            CalculateRotation(AutoMark1X, AutoMark1Y, AutoMark2X, AutoMark2Y);
        }

        private void SetManualPointFromCurrent(int pointIndex)
        {
            double curX = _CoreService._CNCOperationService.ReadData(cncModule.HardwareId, Convert.ToString(30128));  // X 机械坐标
            double curY = _CoreService._CNCOperationService.ReadData(cncModule.HardwareId, Convert.ToString(30178));  // Y 机械坐标
            if (pointIndex == 1)
            {
                ManualMark1X = curX.ToString("F3");
                ManualMark1Y = curY.ToString("F3");
            }
            else
            {
                ManualMark2X = curX.ToString("F3");
                ManualMark2Y = curY.ToString("F3");
            }
        }

        private void OnCalcFromManual()
        {
            if (!double.TryParse(ManualMark1X, out double x1) || !double.TryParse(ManualMark1Y, out double y1) ||
                !double.TryParse(ManualMark2X, out double x2) || !double.TryParse(ManualMark2Y, out double y2))
                return;
            CalculateRotation(x1, y1, x2, y2);
        }

        private void CalculateRotation(double x1, double y1, double x2, double y2)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            if (Math.Sqrt(dx * dx + dy * dy) < 0.001) return;

            double actualRad = Math.Atan2(dy, dx);
            double actualDeg = actualRad * 180 / Math.PI;
            double rot = actualDeg - RefAngle;
            while (rot > 180) rot -= 360;
            while (rot < -180) rot += 360;

            RotationAngle = rot;
            RadValue = actualRad;
        }

        // 中心校准：闭环移动相机中心对准单个 Mark 点
        private async void OnCenterCalibrate()
        {
            if (_currentFrame == null) return;

            using Mat image = _CoreService._ImageProcessingService.BitmapSourceToMat(_currentFrame);
            var gray = _CoreService._ImageProcessingService.ConvertToGray(image);
            var blurred = _CoreService._ImageProcessingService.GaussianBlur(gray, 1.5);

            Point2f? center = null; 
            if (MarkType == "圆形")
            {
                var circles = _CoreService._ImageProcessingService.HoughCircles(blurred, 1, 20, 50, 30, 10, 100);
                if (circles.Length > 0) center = new Point2f(circles[0].Center.X, circles[0].Center.Y);
            }
            else
            {
                var binary = _CoreService._ImageProcessingService.AdaptiveThreshold(blurred, AdaptiveThresholdTypes.MeanC, ThresholdTypes.BinaryInv, 31, -10);
                var closed = _CoreService._ImageProcessingService.Close(binary, 3);
                center = _CoreService._ImageProcessingService.DetectCrossCenter(closed);
            }

            if (!center.HasValue) return;

            double dx_pixel = center.Value.X - _imageCenterX;
            double dy_pixel = center.Value.Y - _imageCenterY;
            if (Math.Abs(dx_pixel) < 1 && Math.Abs(dy_pixel) < 1) return;

            // 使用除法得到毫米偏移
            double dx_mm = dx_pixel / _pixelPerMm;
            double dy_mm = dy_pixel / _pixelPerMm;
            string gcode = $"G91 G01 X{dx_mm:F4} Y{dy_mm:F4} F100";

            _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, gcode);

            await Task.Delay(300);
        }

        private void OnApplyG68()
        {
            if (Math.Abs(RotationAngle) < 0.001) return;
            string gcode = $"G68 X0 Y0 R{RotationAngle:F3}";
            _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, gcode);
        }

        public void Dispose()
        {
            _eventAggregator.GetEvent<SyncFrameEvent>().Unsubscribe(OnFrameReceived);
        }
    }
}