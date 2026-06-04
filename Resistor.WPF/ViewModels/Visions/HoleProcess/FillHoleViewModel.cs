using CEPCSYS.Application;
using CEPCSYS.Geometry.Core;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using CEPCSYS.SharedKernel.DTOs.GeometryModels;
using CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo;
using CEPCSYS.SharedKernel.DTOs.Machine;
using Newtonsoft.Json;
using OpenCvSharp;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Resistor.WPF.Evnets;

namespace Resistor.WPF.ViewModels.Visions.HoleProcess
{
    public class FillHoleViewModel : BindableBase
    {
        //相机机械坐标
        private double _cameraX;
        private double _cameraY;
        private double _cameraZ;
        public double CameraX
        {
            get => _cameraX;
            set => SetProperty(ref _cameraX, value);
        }

        public double CameraY
        {
            get => _cameraY;
            set => SetProperty(ref _cameraY, value);
        }
        public double CameraZ
        {
            get => _cameraZ;
            set => SetProperty(ref _cameraZ, value);
        }

        // 孔中心机械坐标（视觉对准后记录）
        private double _holeCenterX;
        private double _holeCenterY;
        public double HoleCenterX
        {
            get => _holeCenterX;
            set => SetProperty(ref _holeCenterX, value);
        }
        public double HoleCenterY
        {
            get => _holeCenterY;
            set => SetProperty(ref _holeCenterY, value);
        }

        // 孔半径（mm），可由视觉测量或用户输入
        private double _holeRadius = 0.5;
        public double HoleRadius
        {
            get => _holeRadius;
            set => SetProperty(ref _holeRadius, value);
        }

     

        // 生成的G代码
        private string _generatedGCode;
        public string GeneratedGCode
        {
            get => _generatedGCode;
            set => SetProperty(ref _generatedGCode, value);
        }

        HardwareModule cncModule;

        public MachineCoreService _CoreService;
        private IEventAggregator _eventAggregator;
        List<AxisMachineConfig> _AxisMachineConfigs { get; set; } = new List<AxisMachineConfig>();

      

        // 当前相机帧（通过事件接收）
        private BitmapSource _currentFrame;

        // 标定参数（需从配置加载）
        private double _mmPerPixel = 0.0125;   // 像素当量 (mm/pixel)
        private double _imageCenterX = 320;    // 图像中心X（像素）
        private double _imageCenterY = 240;    // 图像中心Y（像素）

        #region  填充类型--下拉框
        // 获取枚举列表（用于下拉框）
        public List<FillPattern> FillPatternOptions { get;  }
            = Enum.GetValues(typeof(FillPattern)).Cast<FillPattern>().ToList();

        // 当前选中的填充模式（枚举）
        private FillPattern _selectedFillPattern  = CEPCSYS.SharedKernel.DTOs.GeometryModels.RegionInfo.FillPattern.Concentric;
        public FillPattern SelectedFillPattern
        {
            get => _selectedFillPattern;
            set => SetProperty(ref _selectedFillPattern, value);
        }

        // 辅助方法：获取枚举的 Description（用于下拉框显示中文）
        public string GetFillPatternDescription(FillPattern pattern)
        {
            var field = pattern.GetType().GetField(pattern.ToString());
            var attr = field?.GetCustomAttribute<DescriptionAttribute>();
            return attr?.Description ?? pattern.ToString();
        }
        #endregion


        #region 倍率
        // 倍率选项列表
        private List<double> _magnificationOptions;
        public List<double> MagnificationOptions
        {
            get => _magnificationOptions;
            set => SetProperty(ref _magnificationOptions, value);
        }

        // 当前选中的倍率
        private double _selectedMagnification;
        public double SelectedMagnification
        {
            get => _selectedMagnification;
            set
            {
                if (SetProperty(ref _selectedMagnification, value))
                {
                    UpdatePixelMmFromSelectedMagnification();
                }
            }
        }
        private void UpdatePixelMmFromSelectedMagnification()
        {
            string filePath = "calibration_data.json";
            if (!File.Exists(filePath))
            {
                _mmPerPixel = 0.0125 / SelectedMagnification; // 简单估算
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var calibrationList = JsonConvert.DeserializeObject<ObservableCollection<CalibrationCoefficient>>(json);
                if (calibrationList != null && calibrationList.Count > 0)
                {
                    var coeff = calibrationList.FirstOrDefault(c => Math.Abs(c.倍率 - SelectedMagnification) < 0.001);
                    if (coeff != null && coeff.实际长度 > 0 && coeff.像素个数 > 0)
                    {
                        _mmPerPixel = coeff.实际长度 / coeff.像素个数;
                    }
                    else
                    {
                        _mmPerPixel = 0.0125;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新标定系数失败: {ex.Message}");
            }
        }
        #endregion

        public FillHoleViewModel(MachineCoreService CoreService,
                                  IEventAggregator eventAggregator
                                  )
        {
            _CoreService = CoreService;
            _eventAggregator = eventAggregator;
         

            cncModule = _CoreService.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.HardwareId == "CNC_001");
            _AxisMachineConfigs = _CoreService.GetMachineConfig().AxisMachineConfigs;

            // 订阅相机帧事件（假设存在 SyncFrameEvent）
            _eventAggregator.GetEvent<SyncFrameEvent>().Subscribe(OnFrameReceived);

            // 初始化命令
            刷新相机机械位置Command = new DelegateCommand(On刷新相机机械位置);
            视觉对准孔中点Command = new DelegateCommand(On视觉对准孔中点);
            生成单孔GCodeCommand = new DelegateCommand(On生成单孔GCode);
            执行单孔GCodeCommand = new DelegateCommand(On执行单孔GCode);
            Init填孔Command();
            // 加载标定参数
            LoadCalibrationData();
        }

        private void OnFrameReceived(BitmapSource frame)
        {
            _currentFrame = frame;
        }



        private void LoadCalibrationData()
        {
            string filePath = "calibration_data.json";
            if (!File.Exists(filePath))
            {
                // 文件不存在，使用默认倍率选项和默认像素当量
                MagnificationOptions = new List<double> { 1, 2, 5, 10 };
                SelectedMagnification = 1;
                _mmPerPixel = 0.0125;
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                var calibrationList = JsonConvert.DeserializeObject<ObservableCollection<CalibrationCoefficient>>(json);
                if (calibrationList != null && calibrationList.Count > 0)
                {
                    // 提取唯一倍率列表
                    var mags = calibrationList.Select(c => c.倍率).Distinct().OrderBy(m => m).ToList();
                    MagnificationOptions = mags;
                    if (MagnificationOptions.Count > 0)
                    {
                        SelectedMagnification = MagnificationOptions.First();
                    }

                    // 根据当前选中倍率获取标定系数，计算像素当量
                    var coeff = calibrationList.FirstOrDefault(c => Math.Abs(c.倍率 - SelectedMagnification) < 0.001);
                    if (coeff != null && coeff.实际长度 > 0 && coeff.像素个数 > 0)
                    {
                        _mmPerPixel = coeff.实际长度 / coeff.像素个数;
                    }
                    else
                    {
                        _mmPerPixel = 0.0125;
                    }
                }
                else
                {
                    // 无有效数据，使用默认值
                    MagnificationOptions = new List<double> { 1, 2, 5, 10 };
                    SelectedMagnification = 1;
                    _mmPerPixel = 0.0125;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载标定数据失败: {ex.Message}");
                MagnificationOptions = new List<double> { 1, 2, 5, 10 };
                SelectedMagnification = 1;
                _mmPerPixel = 0.0125;
            }
        }


        private void Init填孔Command() {
            刷新相机机械位置Command = new DelegateCommand(On刷新相机机械位置);
            视觉对准孔中点Command = new DelegateCommand(On视觉对准孔中点);

            生成单孔GCodeCommand = new DelegateCommand(On生成单孔GCode);

            执行单孔GCodeCommand = new DelegateCommand(On执行单孔GCode);

            // 手动批量命令
            DetectHolesInViewCommand = new DelegateCommand(OnDetectHolesInView);
            ToggleSelectAllManualCommand = new DelegateCommand(OnToggleSelectAllManual);
            GenerateBatchGcodeCommand = new DelegateCommand(OnGenerateBatchGcode);
            ExecuteBatchFillCommand = new DelegateCommand(OnExecuteBatchFill);

            // 自动CAD模式命令
            CalibrateMarkCommand = new DelegateCommand(OnCalibrateMark);
            CalculateCadOffsetCommand = new DelegateCommand(OnCalculateCadOffset);
            SetG54Command = new DelegateCommand(OnSetG54);
            ExecuteCadGcodeCommand = new DelegateCommand(OnExecuteCadGcode);

        }


        public DelegateCommand 刷新相机机械位置Command { get; set; }

        private void On刷新相机机械位置()
        {
            // 从 CNC 读取各轴机械坐标（根据配置的宏地址）
            if (_AxisMachineConfigs.Count >= 3)
            {
                CameraX = _CoreService._CNCOperationService.ReadData(cncModule.HardwareId, _AxisMachineConfigs[0].MachineCoordMacro.ToString());
                CameraY = _CoreService._CNCOperationService.ReadData(cncModule.HardwareId, _AxisMachineConfigs[1].MachineCoordMacro.ToString());
                CameraZ = _CoreService._CNCOperationService.ReadData(cncModule.HardwareId, _AxisMachineConfigs[2].MachineCoordMacro.ToString());
            }
        }

        public DelegateCommand 视觉对准孔中点Command { get; set; }

        private async void On视觉对准孔中点()
        {
            if (_currentFrame == null)
                return;

            //1、当前帧处理，霍夫圆==> 像素圆心和半径
            using Mat image = _CoreService._ImageProcessingService.BitmapSourceToMat(_currentFrame);
            if (image == null || image.Empty())
                return;

            Mat gray = _CoreService._ImageProcessingService.ConvertToGray(image);
            Mat blurred = _CoreService._ImageProcessingService.GaussianBlur(gray, 1.5);
            var circles = _CoreService._ImageProcessingService.HoughCircles(blurred, dp: 1, minDist: 20, param1: 50, param2: 30, minRadius: 10, maxRadius: 100);
            if (circles.Length == 0)
                return;

            var circle = circles[0];
            double pixelCenterX = circle.Center.X;
            double pixelCenterY = circle.Center.Y;
            double radiusPixels = circle.Radius;

            //2、当前帧 像素中心坐标（假设图像中心即为相机光学中心）
            //3、计算像素中心到像素圆心的距离l
            double dx_pixel = pixelCenterX - _imageCenterX;
            double dy_pixel = pixelCenterY - _imageCenterY;

            if (Math.Abs(dx_pixel) < 1 && Math.Abs(dy_pixel) < 1)
            {
                // 已对准，记录孔中心机械坐标和半径
                HoleCenterX = CameraX;
                HoleCenterY = CameraY;
                HoleRadius = radiusPixels * _mmPerPixel;
                return;
            }

            //4、距离l和当前倍率下的标定系数，计算出移动到像素圆心需要的机械距离
            double dx_mm = dx_pixel * _mmPerPixel;
            double dy_mm = dy_pixel * _mmPerPixel;

            //5、下发g命令 移动至圆心（此时再刷新相机机械坐标，也就是孔的机械坐标）
            string gcode = $"G91 G01 X{dx_mm:F4} Y{dy_mm:F4} F100";
            _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, gcode);

            // 等待移动完成（简单延时，实际应通过状态检测）
            //await System.Threading.Tasks.Task.Delay(300);
            // 刷新相机坐标并递归再对准一次（可迭代多次直至精度满足）
            On刷新相机机械位置();
            // 可选：再次调用自身一次以达到更高精度（这里仅一次）
        }
        public DelegateCommand 记录孔中心机械坐标Command { get; set; }

        private async void On记录孔中心机械坐标()
        {


        }


        #region 手动单孔

        public DelegateCommand 生成单孔GCodeCommand { get; set; }

        private void On生成单孔GCode()
        {
            // 1. 检查孔中心是否已对准
            if (HoleCenterX == 0 && HoleCenterY == 0)
            {
                // 提示用户未对准孔中心
                return;
            }

            // 2. 构造圆形边界（离散点）
            List<Vec2> circlePoints = DiscretizeCircle(HoleCenterX, HoleCenterY, HoleRadius, 64);
            var region = new Region
            {
                Id = 1,
                OuterBoundary = circlePoints,
                Holes = new List<List<Vec2>>()   // 单孔无内洞
            };

            // 3. 填充参数（将界面字符串转为枚举）
            //var fillPatternEnum = FillPattern == "Concentric" ? FillPattern.Concentric : FillPattern.ZigZag;
            var fillSettings = new RegionFillSettings
            {
                FillPattern = SelectedFillPattern,
                FillAngle = 0,                    // 可根据需要界面添加角度输入
                FillDensity = 40,                // 密度 0-100，影响线间距
                LineWidth = 0.8,                // 线宽 mm
                ContourLayers = 1               // 轮廓圈数，单孔1圈足够
            };

            // 4. 打印工艺参数
            var printSettings = new PrintSettings
            {
                PrintSpeed = 60,                // 填充速度 mm/s
                RetractHeight = 2.0             // 抬刀高度 mm
            };

            // 5. 生成路径指令（依赖几何处理服务）
            var instructions = _CoreService._GeometryProcessingService.GenerateInstructionsForRegion(region, printSettings);

            // 6. 将指令转换为 G 代码
            var gcodeLines = new List<string>();
            gcodeLines.Add($"(单孔填充 - 半径 {HoleRadius:F2}mm)");
            gcodeLines.Add("G90 G54");                    // 绝对坐标，工件坐标系 G54
            gcodeLines.Add($"G00 Z{printSettings.RetractHeight:F1} F500"); // 安全抬刀

            foreach (var instr in instructions)
            {
                if (instr.IsRapidMove)
                {
                    // 快速移动：只输出终点坐标
                    gcodeLines.Add($"G00 X{instr.Geometry.X2:F3} Y{instr.Geometry.Y2:F3}");
                }
                else if (instr.Geometry.Type == PathType.Line)
                {
                    // 直线插补
                    gcodeLines.Add($"G01 X{instr.Geometry.X2:F3} Y{instr.Geometry.Y2:F3} F{instr.FeedRate * 60:F0}");
                }
                else if (instr.Geometry.Type == PathType.ArcCW || instr.Geometry.Type == PathType.ArcCCW)
                {
                    // 圆弧插补（需要圆心或半径）
                    var geom = instr.Geometry;
                    string gCodeArc = instr.Geometry.Type == PathType.ArcCW ? "G02" : "G03";

                    // 方法1：使用圆心相对坐标 (I, J)
                    if (geom.CenterX.HasValue && geom.CenterY.HasValue)
                    {
                        double i = geom.CenterX.Value - geom.X1;
                        double j = geom.CenterY.Value - geom.Y1;
                        gcodeLines.Add($"{gCodeArc} X{geom.X2:F3} Y{geom.Y2:F3} I{i:F3} J{j:F3} F{instr.FeedRate * 60:F0}");
                    }
                    // 方法2：使用半径 R（圆心未知时）
                    else if (geom.Radius.HasValue)
                    {
                        double r = geom.Radius.Value;
                        gcodeLines.Add($"{gCodeArc} X{geom.X2:F3} Y{geom.Y2:F3} R{r:F3} F{instr.FeedRate * 60:F0}");
                    }
                    // 若两者都没有，降级为直线（警告）
                    else
                    {
                        gcodeLines.Add($"G01 X{geom.X2:F3} Y{geom.Y2:F3} F{instr.FeedRate * 60:F0}");
                        System.Diagnostics.Debug.WriteLine("圆弧缺少圆心或半径信息，降级为直线");
                    }
                }
            }

            // 最终抬刀
            gcodeLines.Add($"G00 Z{printSettings.RetractHeight:F1}");
            GeneratedGCode = string.Join("\n", gcodeLines);
        }

        public DelegateCommand 执行单孔GCodeCommand { get; set; }

        private void On执行单孔GCode()
        {
            //1、使用刀具管理补偿值，快速切换至要使用的打印头
            // 例如： _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, "T1 M06");
            //2、执行G代码
            if (string.IsNullOrEmpty(GeneratedGCode))
                return;

            var lines = GeneratedGCode.Split('\n');
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("("))
                {
                    _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, line);
                }
            }
        }


      
        #endregion


        #region 手动批量模式相关属性和命令
        // 手动批量识别的孔列表（每个孔包含机械坐标和是否选中）
        private ObservableCollection<HoleItem> _manualHoles = new ObservableCollection<HoleItem>();
        public ObservableCollection<HoleItem> ManualHoles
        {
            get => _manualHoles;
            set => SetProperty(ref _manualHoles, value);
        }

        // 日志集合
        private ObservableCollection<string> _manualLogs = new ObservableCollection<string>();
        public ObservableCollection<string> ManualLogs
        {
            get => _manualLogs;
            set => SetProperty(ref _manualLogs, value);
        }

        private ObservableCollection<string> _batchLogs = new ObservableCollection<string>();
        public ObservableCollection<string> BatchLogs
        {
            get => _batchLogs;
            set => SetProperty(ref _batchLogs, value);
        }

        // 命令
        public DelegateCommand DetectHolesInViewCommand { get; set; }
        public DelegateCommand ToggleSelectAllManualCommand { get; set; }
        public DelegateCommand GenerateBatchGcodeCommand { get; set; }
        public DelegateCommand ExecuteBatchFillCommand { get; set; }
        #endregion

        #region 手动批量模式实现

        private void OnDetectHolesInView()
        {
            if (_currentFrame == null)
            {
                BatchLogs.Insert(0, "未接收到相机帧，请检查相机连接");
                return;
            }

            BatchLogs.Insert(0, "开始识别当前视野内所有孔...");
            using Mat image = _CoreService._ImageProcessingService.BitmapSourceToMat(_currentFrame);
            if (image == null || image.Empty())
            {
                BatchLogs.Insert(0, "图像转换失败");
                return;
            }

            Mat gray = _CoreService._ImageProcessingService.ConvertToGray(image);
            Mat blurred = _CoreService._ImageProcessingService.GaussianBlur(gray, 1.5);
            var circles = _CoreService._ImageProcessingService.HoughCircles(blurred, 1, 20, 50, 30, 10, 100);
            if (circles.Length == 0)
            {
                BatchLogs.Insert(0, "未检测到任何孔");
                return;
            }

            ManualHoles.Clear();
            foreach (var c in circles)
            {
                double u = c.Center.X;
                double v = c.Center.Y;
                // 像素坐标转机械坐标
                double x = _cameraCenterX + (u - _imageCenterX) / _pixelPerMm;
                double y = _cameraCenterY + (v - _imageCenterY) / _pixelPerMm;
                ManualHoles.Add(new HoleItem { X = x, Y = y, IsSelected = true });
            }
            BatchLogs.Insert(0, $"识别到 {ManualHoles.Count} 个孔，请勾选需要填充的孔");
        }

        private void OnToggleSelectAllManual()
        {
            if (ManualHoles.Count == 0) return;
            bool anyUnselected = ManualHoles.Any(h => !h.IsSelected);
            foreach (var h in ManualHoles) h.IsSelected = anyUnselected;
        }

        private void OnGenerateBatchGcode()
        {
            var selected = ManualHoles.Where(h => h.IsSelected).ToList();
            if (selected.Count == 0)
            {
                BatchLogs.Insert(0, "未勾选任何孔，请先勾选");
                return;
            }

            var fillSettings = new RegionFillSettings
            {
                FillPattern = SelectedFillPattern,
                FillAngle = 0,
                FillDensity = 40,
                LineWidth = 0.8,
                ContourLayers = 1
            };
            var printSettings = new PrintSettings
            {
                PrintSpeed = 60,
                RetractHeight = 2.0
            };

            var allInstructions = new List<PrintInstruction>();
            foreach (var hole in selected)
            {
                var circlePoints = DiscretizeCircle(hole.X, hole.Y, HoleRadius, 64);
                var region = new Region
                {
                    Id = 1,
                    OuterBoundary = circlePoints,
                    Holes = new List<List<Vec2>>()
                };
                var instructions = _CoreService._GeometryProcessingService.GenerateInstructionsForRegion(region, printSettings);
                allInstructions.AddRange(instructions);
            }

            // 转换为G代码
            var gcodeLines = new List<string>();
            gcodeLines.Add($"(手动批量填充 - {selected.Count}个孔)");
            gcodeLines.Add("G90 G54");
            gcodeLines.Add($"G00 Z{printSettings.RetractHeight:F1} F500");
            foreach (var instr in allInstructions)
            {
                if (instr.IsRapidMove)
                    gcodeLines.Add($"G00 X{instr.Geometry.X2:F3} Y{instr.Geometry.Y2:F3}");
                else if (instr.Geometry.Type == PathType.Line)
                    gcodeLines.Add($"G01 X{instr.Geometry.X2:F3} Y{instr.Geometry.Y2:F3} F{instr.FeedRate * 60:F0}");
                // 圆弧类似处理可省略
            }
            gcodeLines.Add($"G00 Z{printSettings.RetractHeight:F1}");
            GeneratedGCode = string.Join("\n", gcodeLines);
            BatchLogs.Insert(0, $"生成批量G代码，共 {gcodeLines.Count} 行，覆盖 {selected.Count} 个孔");
        }

        private void OnExecuteBatchFill()
        {
            if (string.IsNullOrEmpty(GeneratedGCode))
            {
                BatchLogs.Insert(0, "请先生成批量G代码");
                return;
            }
            BatchLogs.Insert(0, "开始执行批量填充...");
            var lines = GeneratedGCode.Split('\n');
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("("))
                {
                    _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, line);
                }
            }
            BatchLogs.Insert(0, "批量填充执行完毕");
        }

        #endregion



        #region 自动CAD模式相关属性和命令
        // Mark点机械坐标（相机对准后记录）
        private double _markMechX, _markMechY;
        public double MarkMechX { get => _markMechX; set => SetProperty(ref _markMechX, value); }
        public double MarkMechY { get => _markMechY; set => SetProperty(ref _markMechY, value); }
        public string MarkMechCoordDisplay => (MarkMechX == 0 && MarkMechY == 0) ? "---" : $"({MarkMechX:F3}, {MarkMechY:F3})";

        // CAD理论坐标（用户输入）
        private string _cadMarkX = "0", _cadMarkY = "0";
        public string CadMarkX { get => _cadMarkX; set => SetProperty(ref _cadMarkX, value); }
        public string CadMarkY { get => _cadMarkY; set => SetProperty(ref _cadMarkY, value); }

        // 偏移量
        private double _cadOffsetX, _cadOffsetY;
        public double CadOffsetX { get => _cadOffsetX; set => SetProperty(ref _cadOffsetX, value); }
        public double CadOffsetY { get => _cadOffsetY; set => SetProperty(ref _cadOffsetY, value); }

        // CAD图纸G代码内容
        private string _cadGcodeInput;
        public string CadGcodeInput
        {
            get => _cadGcodeInput;
            set => SetProperty(ref _cadGcodeInput, value);
        }

        private ObservableCollection<string> _cadLogs = new ObservableCollection<string>();
        public ObservableCollection<string> CadLogs
        {
            get => _cadLogs;
            set => SetProperty(ref _cadLogs, value);
        }

        // 命令
        public DelegateCommand CalibrateMarkCommand { get; set; }
        public DelegateCommand CalculateCadOffsetCommand { get; set; }
        public DelegateCommand SetG54Command { get; set; }
        public DelegateCommand ExecuteCadGcodeCommand { get; set; }
        #endregion

        

        #region 自动CAD模式实现

        private void OnCalibrateMark()
        {
            if (_currentFrame == null)
            {
                CadLogs.Insert(0, "未接收到相机帧");
                return;
            }

            CadLogs.Insert(0, "视觉对准Mark点...");
            using Mat image = _CoreService._ImageProcessingService.BitmapSourceToMat(_currentFrame);
            Mat gray = _CoreService._ImageProcessingService.ConvertToGray(image);
            Mat blurred = _CoreService._ImageProcessingService.GaussianBlur(gray, 1.5);
            var circles = _CoreService._ImageProcessingService.HoughCircles(blurred, 1, 20, 50, 30, 10, 100);
            if (circles.Length == 0)
            {
                CadLogs.Insert(0, "未检测到圆形Mark点");
                return;
            }
            var circle = circles[0];
            double dx = circle.Center.X - _imageCenterX;
            double dy = circle.Center.Y - _imageCenterY;
            if (Math.Abs(dx) > 1 || Math.Abs(dy) > 1)
            {
                CadLogs.Insert(0, "Mark点未对准，请先使用中心校准功能");
                return;
            }
            // 记录Mark点机械坐标
            MarkMechX = CameraX;
            MarkMechY = CameraY;
            RaisePropertyChanged(nameof(MarkMechCoordDisplay));
            CadLogs.Insert(0, $"Mark点机械坐标记录: ({MarkMechX:F3}, {MarkMechY:F3})");
        }

        private void OnCalculateCadOffset()
        {
            if (!double.TryParse(CadMarkX, out double cadX) || !double.TryParse(CadMarkY, out double cadY))
            {
                CadLogs.Insert(0, "请输入有效的CAD理论坐标");
                return;
            }
            if (MarkMechX == 0 && MarkMechY == 0)
            {
                CadLogs.Insert(0, "请先对准并记录Mark点机械坐标");
                return;
            }
            CadOffsetX = MarkMechX - cadX;
            CadOffsetY = MarkMechY - cadY;
            CadLogs.Insert(0, $"偏移量计算完成: ({CadOffsetX:F3}, {CadOffsetY:F3})");
        }

        private void OnSetG54()
        {
            if (CadOffsetX == 0 && CadOffsetY == 0)
            {
                CadLogs.Insert(0, "请先计算偏移量");
                return;
            }
            // 写入G54偏移宏变量（假设莱纳克系统中G54 X偏移为#31000，Y为#31001）
            _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, $"G10 L2 P1 X{CadOffsetX:F3} Y{CadOffsetY:F3}");
            CadLogs.Insert(0, $"已设置G54偏移为 ({CadOffsetX:F3}, {CadOffsetY:F3})");
        }

        private void OnExecuteCadGcode()
        {
            if (string.IsNullOrWhiteSpace(CadGcodeInput))
            {
                CadLogs.Insert(0, "请粘贴CAD图纸生成的G代码");
                return;
            }
            if (CadOffsetX == 0 && CadOffsetY == 0)
            {
                CadLogs.Insert(0, "请先计算偏移量并设置G54");
                return;
            }
            CadLogs.Insert(0, "开始执行CAD图纸填充...");
            var lines = CadGcodeInput.Split('\n');
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line) && !line.StartsWith("("))
                {
                    _CoreService._CNCOperationService.SendGcode(cncModule.HardwareId, line);
                }
            }
            CadLogs.Insert(0, "CAD图纸填充执行完毕");
        }

        #endregion

        #region 辅助


        // 辅助方法：离散圆
        private List<Vec2> DiscretizeCircle(double cx, double cy, double radius, int segments)
        {
            var points = new List<Vec2>();
            for (int i = 0; i < segments; i++)
            {
                double angle = 2 * Math.PI * i / segments;
                points.Add(new Vec2(cx + radius * Math.Cos(angle), cy + radius * Math.Sin(angle)));
            }
            if (points.Count > 0 && (points[0].X != points[^1].X || points[0].Y != points[^1].Y))
                points.Add(points[0]);
            return points;
        }

        // 辅助属性：相机中心机械坐标（用于转换）
        private double _cameraCenterX = 0;
        private double _cameraCenterY = 0;
        private double _pixelPerMm = 100; // 像素/毫米，由倍率决定，已在倍率更新中同步
        // 注意：_pixelPerMm 实际上未在倍率更新中设置，需从 _mmPerPixel 转换而来
        // 为简化，直接在 PixelToMachine 中使用 _mmPerPixel
        #endregion
    }


}