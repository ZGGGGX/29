
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.Events;
using Newtonsoft.Json;
using OpenCvSharp;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Point = OpenCvSharp.Point;

namespace Resistor.WPF.ViewModels.Visions
{
    public class PointMeasureViewModel: BindableBase
    {

        IEventAggregator _eventAggregator;
        public PointMeasureViewModel(IEventAggregator eventAggregator)
        {
            Init标定系数管理Command();
            InitializeCalibrationData();
            _eventAggregator = eventAggregator;
            CaptureROICommand = new DelegateCommand(StartLineMeasurementWithGuidelines);
                //识别像素
                StartGetPXNumsCommand = new DelegateCommand(OnStartGetPXNums);
               
                RefreshJsonCommand = new DelegateCommand(InitializeCalibrationData);
            MeasureCommand = new DelegateCommand(OnMeasure);
            _eventAggregator.GetEvent<PointMeasureEvent>().Subscribe(OnGetCurrentFrame);
        }
        private void OnGetCurrentFrame(BitmapSource tmp)
        {
            //if (tmp != null)
            //{
            CurrentFrame = tmp.Clone();

        }
        public DelegateCommand RefreshJsonCommand { get; set; }
        public DelegateCommand MeasureCommand { get; private set; }
        bool Is初次识别 = true;
        private void OnMeasure()
        {
            Is初次识别 = false;
            OnStartGetPXNums();
        }

        private async void OnStartGetPXNums()
        {
            if (Is初次识别)
            {
                当前标定系数 = 1;
            }
            _currentImageMat = ConvertBitmapSourceToMat(CurrentFrame);
            // 检查图像通道数
            

            // 如果是单通道（灰度图），所有颜色都会显示为灰色
            if (_currentImageMat.Channels() == 1)
            {
                // 将灰度图转换为彩色图
                Cv2.CvtColor(_currentImageMat, _currentImageMat, ColorConversionCodes.GRAY2BGR);
            }
            await StartMeasurementAsync();
            Is初次识别 = true;
        }

        #region 从json中读取

        private void LoadFromJson()
            {
                try
                {
                    if (File.Exists("calibration_data.json"))
                    {
                        string json = File.ReadAllText("calibration_data.json");
                        var data = JsonConvert.DeserializeObject<ObservableCollection<CalibrationCoefficient>>(json);

                        if (data != null && data.Count > 0)
                        {
                            CC = data;
                            SetupCollectionChangeTracking();
                            HasChanges = false;

                            // 默认选择第一个倍率
                            if (倍率选项.Count > 0)
                            {
                                选中倍率
        = 倍率选项.First();
                            }

                            //                    System
                            //.Windows.MessageBox.Show($"成功加载 {CC.Count} 条标定数据", "加载成功",
                            //                        MessageBoxButton
                            //.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            //                    System
                            //.Windows.MessageBox.Show("JSON文件为空或格式不正确", "加载失败",
                            //                        MessageBoxButton
                            //.OK, MessageBoxImage.Warning);
                        }
                    }
                    else
                    {
                        //                System
                        //.Windows.MessageBox.Show("未找到calibration_data.json文件", "文件不存在",
                        //                    MessageBoxButton
                        //.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    //            System
                    //.Windows.MessageBox.Show($"加载JSON文件失败: {ex.Message}", "错误",
                    //                MessageBoxButton
                    //.OK, MessageBoxImage.Error);
                }
            }

            private void SetupCollectionChangeTracking()
            {
                // 监听集合变化
                CC.CollectionChanged += (s, e) =>
                {
                    HasChanges = true;
                    Update倍率选项();
                };

                // 监听每个项目的属性变化
                foreach (var item in CC)
                {
                    item.PropertyChanged += (s, e) =>
                    {
                        HasChanges = true;
                        if (e.PropertyName == nameof(CalibrationCoefficient.倍率) ||
                            e.PropertyName == nameof(CalibrationCoefficient.标定系数))
                        {
                            Update倍率选项();
                            Update当前标定系数();
                        }
                    };
                }

                Update倍率选项();
            }
            #endregion
            #region 下拉框相关属性

            // 下拉框相关属性
            private ObservableCollection<double> _倍率选项;
            private double _选中倍率;
            private double _当前标定系数;

            public ObservableCollection<double>
             倍率选项
            {
                get => _倍率选项;
                set => SetProperty(ref _倍率选项, value);
            }

            public double 选中倍率
            {
                get => _选中倍率;
                set
                {
                    if (SetProperty(ref _选中倍率, value))
                    {
                        // 当选择倍率变化时，更新当前标定系数
                        Update当前标定系数();
                    }
                }
            }

            public double 当前标定系数
            {
                get => _当前标定系数;
                set => SetProperty(ref _当前标定系数, value);
            }


            #region 下拉框更新方法

            private void Update倍率选项()
            {
                if (CC == null) return;

                var options = CC.Select(x => x.倍率)
                               .Distinct()
                               .OrderBy(x => x)
                               .ToList();

                倍率选项
        = new ObservableCollection<double>(options);

                // 如果当前选中的倍率不存在于新选项中，选择第一个
                if (!倍率选项.Contains(选中倍率) && 倍率选项.Count > 0)
                {
                    选中倍率
        = 倍率选项.First();
                }
            }

            private void Update当前标定系数()
            {
                if (CC == null || 倍率选项 == null || 倍率选项.Count == 0)
                {
                    当前标定系数
        = 0;
                    return;
                }

                var coefficient = CC.FirstOrDefault(x => Math.Abs(x.倍率 - 选中倍率) < 0.001);
                if (coefficient != null)
                {
                    当前标定系数
        = coefficient.标定系数;
                }
                else
                {
                    当前标定系数
        = 0;
                }
            }

            #endregion
            #endregion
            #region 新增输入属性

            // 新增输入属性
            private double _new倍率 = 1.0;
            private double _new实际长度 = 25.0;
            private int _new像素个数 = 100;
            public double
         New倍率
            {
                get => _new倍率;
                set => SetProperty(ref _new倍率, value);
            }

            public double
         New实际长度
            {
                get => _new实际长度;
                set => SetProperty(ref _new实际长度, value);
            }

            public int
         New像素个数
            {
                get => _new像素个数;
                set => SetProperty(ref _new像素个数, value);
            }

            #endregion

            #region 标定系数保存

            private ObservableCollection<CalibrationCoefficient> _cc;

            public ObservableCollection<CalibrationCoefficient>
             CC
            {
                get => _cc;
                set => SetProperty(ref _cc, value);
            }

            private CalibrationCoefficient _selectedCC;

            public CalibrationCoefficient SelectedCC
            {
                get => _selectedCC;
                set
                {
                    SetProperty(ref _selectedCC, value);

                }
            }
            private CalibrationCoefficient _editingCC;

            public CalibrationCoefficient EditingCC
            {
                get => _editingCC;
                set => SetProperty(ref _editingCC, value);
            }

            private bool _isEditing;
            public bool IsEditing
            {
                get => _isEditing;
                set => SetProperty(ref _isEditing, value);
            }

            private bool _hasChanges;

            public bool
             HasChanges
            {
                get => _hasChanges;
                set
                {
                    SetProperty(ref _hasChanges, value);
                    SaveCalibrationCommand
        .RaiseCanExecuteChanged();
                }
            }
            private CalibrationCoefficient _标定系数Model;// 像素/毫米
            public CalibrationCoefficient 标定系数Model
            {
                get => _标定系数Model;
                set => SetProperty(ref _标定系数Model, value);
            }


            #region 命令定义


            public DelegateCommand SaveCalibrationCommand { get; set; }
            public DelegateCommand AddCalibrationCommand { get; set; }
            public DelegateCommand DeleteCalibrationCommand { get; set; }
            public DelegateCommand ResetCalibrationCommand { get; set; }
            public DelegateCommand ClearInputCommand { get; set; }

            #endregion
            private void Init标定系数管理Command()
            {
                // 初始化命令
                SaveCalibrationCommand = new DelegateCommand(SaveCalibration, CanSaveCalibration);
                AddCalibrationCommand = new DelegateCommand(AddCalibration, CanAddCalibration);
                DeleteCalibrationCommand = new DelegateCommand(DeleteCalibration, CanDeleteCalibration);
                ResetCalibrationCommand = new DelegateCommand(ResetCalibration);
                ClearInputCommand = new DelegateCommand(ClearInput);
            }
            #region 命令


            private void InitializeCalibrationData()
            {
                // 优先从JSON文件加载数据
                if (File.Exists("calibration_data.json"))
                {
                    LoadFromJson();
                }
                else
                {
                    // 如果没有JSON文件，使用默认数据
                    CC
        = new ObservableCollection<CalibrationCoefficient>
                    {
                new CalibrationCoefficient { 倍率 = 0.7, 实际长度 = 25, 像素个数 = 100 },
                new CalibrationCoefficient { 倍率 = 1.0, 实际长度 = 25, 像素个数 = 150 },
                new CalibrationCoefficient { 倍率 = 1.5, 实际长度 = 25, 像素个数 = 200 }
                    };

                    SetupCollectionChangeTracking();
                }
                //        CC
                //= new ObservableCollection<CalibrationCoefficient>
                //        {
                //        new CalibrationCoefficient { 倍率 = 0.7, 实际长度 = 25, 像素个数 = 100 },
                //        new CalibrationCoefficient { 倍率 = 1.0, 实际长度 = 25, 像素个数 = 150 },
                //        new CalibrationCoefficient { 倍率 = 1.5, 实际长度 = 25, 像素个数 = 200 }
                //        };

                //        // 监听集合变化
                //        CC.CollectionChanged += (s, e) => HasChanges = true;

                //        // 监听每个项目的属性变化
                //        foreach (var item in CC)
                //        {
                //            item .PropertyChanged += (s, e) => HasChanges = true;
                //        }
            }
            private void AddCalibration()
            {
                // 验证输入
                if (!ValidateInput())
                {
                    System.Windows.MessageBox.Show("请输入有效的数值！", "输入错误",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 创建新项目
                var newItem = new CalibrationCoefficient
                {
                    倍率 = New倍率,
                    实际长度 = New实际长度,
                    像素个数 = New像素个数
                };

                // 检查是否已存在相同倍率的记录
                if (CC.Any(x => Math.Abs(x.倍率 - New倍率) < 0.001))
                {
                    var result = System.Windows.MessageBox.Show($"倍率 {New倍率} 已存在，是否覆盖？",
                        "确认覆盖", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // 覆盖现有记录
                        var existing = CC.First(x => Math.Abs(x.倍率 - New倍率) < 0.001);
                        existing.实际长度 = New实际长度;
                        existing.像素个数 = New像素个数;
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    // 添加新记录
                    newItem.PropertyChanged += (s, e) => HasChanges = true;
                    CC.Add(newItem);
                    SelectedCC = newItem;
                }

                HasChanges = true;

                // 可选：清空输入框
                // ClearInput();
            }

            private bool CanAddCalibration()
            {
                return ValidateInput();
            }

            private bool ValidateInput()
            {
                return New倍率 > 0 &&
                       New实际长度 > 0 &&
                       New像素个数 > 0;
            }

            private void ClearInput()
            {
                New倍率 = 1.0;
                New实际长度 = 25.0;
                New像素个数 = 100;
            }

            private void DeleteCalibration()
            {
                if (SelectedCC != null)
                {
                    var result = System.Windows.MessageBox.Show($"确定要删除倍率 {SelectedCC.倍率} 的记录吗？",
                        "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        CC.Remove(SelectedCC);
                        HasChanges = true;
                    }
                }
            }

            private bool CanDeleteCalibration()
            {
                return SelectedCC != null;
            }

            private void SaveCalibration()
            {
                try
                {
                    // 保存逻辑
                    string json = JsonConvert.SerializeObject(CC, Formatting.Indented);
                    File.WriteAllText("calibration_data.json", json);

                    HasChanges = false;
                    System.Windows.MessageBox.Show("标定数据保存成功！", "成功",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"保存失败: {ex.Message}", "错误",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            private bool CanSaveCalibration()
            {
                return HasChanges && CC != null && CC.Count > 0;
            }

            private void ResetCalibration()
            {
                var result = System.Windows.MessageBox.Show("确定要重置所有标定数据吗？",
                    "确认重置", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    InitializeCalibrationData();
                    HasChanges = false;
                }
            }


            #endregion




            #endregion


            #region Mat和BitmapSource 互相转化

            /// <summary>
            /// 将OpenCV Mat转换为WPF BitmapSource
            /// </summary>
            /// // 直接内存转换（高性能）
            private BitmapSource ConvertMatToBitmapSource(Mat mat)
            {
                try
                {
                    // 检查图像格式
                    if (mat.Type() != MatType.CV_8UC3 && mat.Type() != MatType.CV_8UC1)
                    {
                        throw new Exception($"不支持的图像格式: {mat.Type()}");
                    }

                    System.Windows.Media.PixelFormat pixelFormat = mat.Type() == MatType.CV_8UC3 ?
                        PixelFormats.Bgr24 : PixelFormats.Gray8;

                    int stride = mat.Cols * mat.ElemSize();
                    byte[] data = new byte[mat.Rows * stride];

                    // 复制数据到托管数组
                    Marshal.Copy(mat.Data, data, 0, data.Length);

                    // 创建BitmapSource
                    return BitmapSource.Create(
                        mat.Width, mat.Height,
                        96, 96, // DPI
                        pixelFormat,
                        null,
                        data,
                        stride);
                }
                catch (Exception ex)
                {
                    throw new Exception($"直接转换失败: {ex.Message}");
                }
            }
            private Mat ConvertBitmapSourceToMat(BitmapSource bitmapSource)
            {
                if (bitmapSource == null) return null;

                // 将 BitmapSource 转换为 System.Drawing.Bitmap
                Bitmap bitmap;
                using (var outStream = new MemoryStream())
                {
                    BitmapEncoder enc = new BmpBitmapEncoder();
                    enc
            .Frames.Add(BitmapFrame.Create(bitmapSource));
                    enc
            .Save(outStream);
                    bitmap
            = new Bitmap(outStream);
                }

                // 将 Bitmap 转换为 OpenCV Mat
                Mat mat = new Mat();
                //mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);
                bitmap
            .Dispose();

                return mat;
            }
            #endregion
         

        
            private Mat _currentImageMat;
            public DelegateCommand SelectImageCommand { get; set; }
            #region 字段属性 
            private BitmapSource _currentFrame;
            public BitmapSource CurrentFrame
            {
                get => _currentFrame;
                set => SetProperty(ref _currentFrame, value);
            }
            private string statusMessage;
            public string StatusMessage
            {
                get { return statusMessage; }
                set => SetProperty(ref statusMessage, value);
            }



            private double _实际长度;
            public double 实际长度
            {
                get => _实际长度;
                set => SetProperty(ref _实际长度, value);
            }

            private int _像素个数;
            public int 像素个数
            {
                get => _像素个数;
                set => SetProperty(ref _像素个数, value);
            }
            #endregion

            #region 获取像素个数
            public DelegateCommand StartGetPXNumsCommand { get; set; }
            public async void StartLineMeasurementWithGuidelines()
            {
                //try
                //{
                //var openFileDialog = new OpenFileDialog
                //{
                //    Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp;*.gif|所有文件|*.*",
                //    Title = "选择图片文件",
                //    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                //};

                //if (openFileDialog.ShowDialog() == true)
                //{
                //    // 使用OpenCV读取图片
                //    _currentImageMat = new Mat(openFileDialog.FileName, ImreadModes.Color);

                //    if (_currentImageMat.Empty())
                //    {
                //        StatusMessage = "无法加载图片文件";
                //        return;
                //    }

                // 使用真正的异步操作
                await StartMeasurementAsync();



                //    }
                //}
                //catch (Exception ex)
                //{
                //    StatusMessage = $"选择图片失败: {ex.Message}";
                //}



            }

            private async Task StartMeasurementAsync()
            {
                await Task.Run(() =>
                {
                    string windowName = "连线测量 - 点击起点和终点 (ESC取消)";
                    Cv2.NamedWindow(windowName, WindowFlags.Normal);

                    try
                    {
                        using (var displayMat = _currentImageMat.Clone())
                        {
                           

                          
                            // 绘制已存在的测量
                            foreach (var measurement in _lineMeasurements)
                            {
                                DrawLineWithGuidelines(displayMat, measurement.Item1, measurement.Item2, measurement.Item3);
                            }

                            Cv2.ImShow(windowName, displayMat);

                            Cv2.SetMouseCallback(windowName, (eventType, x, y, flags, userData) =>
            {
                if (eventType == MouseEventTypes.LButtonDown)
                {
                    if (!_isDrawingLine)
                    {
                        // 开始测量
                        _lineStart = new Point(x, y);
                        _isDrawingLine = true;
                        //UpdateStatusSafe("请点击终点");
                    }
                    else
                    {
                        // 结束测量
                        _lineEnd = new Point(x, y);
                        _isDrawingLine = false;

                        // 计算连线长度
                        double lineLength = CalculateDistance(_lineStart, _lineEnd);
                        double realDistance;
                        if (Is初次识别)
                        {
                            New像素个数 = Convert.ToInt32(lineLength);
                             realDistance = lineLength / 1;
                        }
                        else
                        {
                            New像素个数 = Convert.ToInt32(lineLength);
                             realDistance = lineLength / _当前标定系数;
                        }


                            // 保存测量结果
                            _lineMeasurements
        .Add(new Tuple<Point, Point, double>(
                        _lineStart
        , _lineEnd, realDistance));

                        // 更新显示
                        UpdateLineMeasurementDisplay(windowName);

                        //UpdateStatusSafe($"连线长度: {realDistance:F2} mm (像素: {lineLength:F1})");
                    }
                }

                // 实时显示绘制中的测量
                if (_isDrawingLine && eventType == MouseEventTypes.MouseMove)
                {
                    using (var tempMat = _currentImageMat.Clone())
                    {
                        // 绘制已存在的测量
                        foreach (var measurement in _lineMeasurements)
                        {
                            DrawLineWithGuidelines(tempMat, measurement.Item1, measurement.Item2, measurement.Item3);
                        }

                        // 绘制当前正在测量的辅助线
                        DrawCurrentLineWithGuidelines(tempMat, _lineStart, new Point(x, y));

                        Cv2.ImShow(windowName, tempMat);
                    }
                }
            });

                            // 等待用户操作
                            WaitForUserInteraction(windowName);
                        }
                    }
                    finally
                    {
                        // 确保窗口被销毁
                        try
                        {
                            Cv2
            .DestroyWindow(windowName);
                        }
                        catch
                        {
                            // 忽略异常
                        }
                    }
                });
            }
            private void WaitForUserInteraction(string windowName)
            {
                while (true)
                {
                    int key = Cv2.WaitKey(30);
                    if (key == 27) // ESC键退出
                    {
                        //UpdateStatusSafe("连线测量已取消");
                        break;
                    }
                    if (key == 99 || key == 67) // 'c' 或 'C' 清除所有测量
                    {
                        _lineMeasurements.Clear();
                        UpdateLineMeasurementDisplay(windowName);
                        //UpdateStatusSafe("已清除所有测量");
                    }
                    if (key == 114 || key == 82) // 'r' 或 'R' 重新开始当前测量
                    {
                        _isDrawingLine = false;
                        UpdateLineMeasurementDisplay(windowName);
                        //UpdateStatusSafe("已重置当前测量");
                    }

                    // 检查窗口是否关闭
                    if (!IsWindowOpen(windowName))
                    {
                        //UpdateStatusSafe("测量窗口已关闭，测量结束");
                        break;
                    }
                }

                // 清理数据
                _lineMeasurements
            .Clear();
                _isDrawingLine
            = false;
            }

            private bool IsWindowOpen(string windowName)
            {
                try
                {
                    var prop = Cv2.GetWindowProperty(windowName, WindowPropertyFlags.Visible);
                    return prop > 0;
                }
                catch
                {
                    return false;
                }
            }

            //// 线程安全的状态更新
            //private void UpdateStatusSafe(string message)
            //{
            //    Application
            //.Current.Dispatcher.I nvoke(() =>
            //{
            //    StatusMessage = message;
            //});
            //}
            #endregion

            #region  起始点

            public DelegateCommand CaptureROICommand { get; set; }

            private Point _lineStart, _lineEnd;
            private bool _isDrawingLine = false;
            private List<Tuple<Point, Point, double>> _lineMeasurements = new List<Tuple<Point, Point, double>>();

      

            private void DrawLineWithGuidelines(Mat image, Point start, Point end, double distance)
            {
                // 计算连线长度和角度
                double lineLength = CalculateDistance(start, end);
                double angle = Math.Atan2(end.Y - start.Y, end.X - start.X) * 180 / Math.PI;

                // 1. 绘制主连线（实线）
                Cv2.Line(image, start, end, new Scalar(0, 255, 0), 3); // 绿色主连线

                // 2. 绘制以起点为中心的辅助线（与主连线平行）
                DrawParallelGuideline(image, start, angle, 40, new Scalar(255, 0, 0)); // 蓝色辅助线

                // 3. 绘制以终点为中心的辅助线（与主连线平行）
                DrawParallelGuideline(image, end, angle, 40, new Scalar(255, 0, 0)); // 蓝色辅助线

                // 4. 绘制起点到终点的垂直线（虚线）
                DrawPerpendicularLines(image, start, end, new Scalar(0, 255, 255)); // 黄色垂直线

                // 5. 绘制端点
                Cv2.Circle(image, start, 6, new Scalar(0, 255, 255), -1); // 黄色起点
                Cv2.Circle(image, end, 6, new Scalar(255, 0, 255), -1);   // 粉色终点

                // 6. 显示距离信息
                Point midPoint = new Point((start.X + end.X) / 2, (start.Y + end.Y) / 2);
            if(Is初次识别 == true)
            {
                string pixelText = $"{lineLength:F1} px";
                Cv2.PutText(image, pixelText,
                           new Point(midPoint.X - 30, midPoint.Y + 5),
                           HersheyFonts.HersheySimplex, 1.5,
                           new Scalar(200, 200, 200), 4);
            }
            else
            {
                string distanceText = $"{distance:F2} mm";
                Cv2.PutText(image, distanceText,
                           new Point(midPoint.X - 40, midPoint.Y - 15),
                           HersheyFonts.HersheySimplex, 1.5,
                           new Scalar(255, 255, 255), 4);
            }
                

               

                string angleText = $"{angle:F1}°";
                //Cv2.PutText(image, angleText,
                //           new Point(midPoint.X - 20, midPoint.Y + 25),
                //           HersheyFonts.HersheySimplex, 0.5,
                //           new Scalar(200, 200, 0), 1);
            }

            private void DrawCurrentLineWithGuidelines(Mat image, Point start, Point current)
            {
                // 计算连线长度和角度
                double lineLength = CalculateDistance(start, current);
                double angle = Math.Atan2(current.Y - start.Y, current.X - start.X) * 180 / Math.PI;
                double realDistance = lineLength / 当前标定系数;

                // 1. 绘制主连线（实线）
                Cv2.Line(image, start, current, new Scalar(0, 255, 255), 2); // 黄色主连线（绘制中）

                // 2. 绘制以起点为中心的辅助线
                DrawParallelGuideline(image, start, angle, 40, new Scalar(255, 0, 0)); // 蓝色固定辅助线

                // 3. 绘制以当前点为中心的辅助线
                DrawParallelGuideline(image, current, angle, 40, new Scalar(0, 255, 255)); // 黄色移动辅助线

                // 4. 绘制起点到当前点的垂直线
                DrawPerpendicularLines(image, start, current, new Scalar(0, 200, 200)); // 青色垂直线

                // 5. 绘制端点
                Cv2.Circle(image, start, 5, new Scalar(0, 255, 255), -1); // 黄色起点
                Cv2.Circle(image, current, 5, new Scalar(255, 255, 0), -1); // 青色当前点

            //6.实时显示距离信息
                Point midPoint = new Point((start.X + current.X) / 2, (start.Y + current.Y) / 2);

            string distanceText = $"{realDistance:F2} ";
            Cv2.PutText(image, distanceText,
                       new Point(midPoint.X - 40, midPoint.Y - 15),
                       HersheyFonts.HersheySimplex, 0.6,
                       new Scalar(255, 255, 255), 2);
        }

            private void DrawParallelGuideline(Mat image, Point center, double angle, int length, Scalar color)
            {
                // 将角度转换为弧度
                double angleRad = angle * Math.PI / 180;

                // 增加辅助线长度 - 从40增加到80（或其他你需要的长度）
                int extendedLength = 80; // 这里可以调整辅助线长度
                                         // 计算辅助线的两个端点
                int halfLength = extendedLength / 2;
                Point p1 = new Point(
                    (int)(center.X - halfLength * Math.Cos(angleRad)),
                    (int)(center.Y - halfLength * Math.Sin(angleRad))
                );
                Point p2 = new Point(
                    (int)(center.X + halfLength * Math.Cos(angleRad)),
                    (int)(center.Y + halfLength * Math.Sin(angleRad))
                );

                // 绘制平行辅助线（虚线）
                DrawDashedLine(image, p1, p2, color, 2);

                // 在端点绘制小标记
                Cv2.Circle(image, p1, 3, color, -1);
                Cv2.Circle(image, p2, 3, color, -1);
            }

            private void DrawPerpendicularLines(Mat image, Point start, Point end, Scalar color)
            {
                // 计算主连线的垂直角度
                double mainAngle = Math.Atan2(end.Y - start.Y, end.X - start.X);
                double perpendicularAngle = mainAngle + Math.PI / 2; // 垂直角度

                // 垂直线的长度
                int perpendicularLength = 80;
                Scalar redcolor = new Scalar(0, 0, 255);
                // 在起点绘制垂直线
                Point startPerp1 = new Point(
                    (int)(start.X - perpendicularLength * Math.Cos(perpendicularAngle)),
                    (int)(start.Y - perpendicularLength * Math.Sin(perpendicularAngle))
                );
                Point startPerp2 = new Point(
                    (int)(start.X + perpendicularLength * Math.Cos(perpendicularAngle)),
                    (int)(start.Y + perpendicularLength * Math.Sin(perpendicularAngle))
                );
                DrawDashedLine(image, startPerp1, startPerp2, redcolor, 3);

                // 在终点绘制垂直线
                Point endPerp1 = new Point(
                    (int)(end.X - perpendicularLength * Math.Cos(perpendicularAngle)),
                    (int)(end.Y - perpendicularLength * Math.Sin(perpendicularAngle))
                );
                Point endPerp2 = new Point(
                    (int)(end.X + perpendicularLength * Math.Cos(perpendicularAngle)),
                    (int)(end.Y + perpendicularLength * Math.Sin(perpendicularAngle))
                );
                DrawDashedLine(image, endPerp1, endPerp2, redcolor, 3);
            }

            private double CalculateDistance(Point p1, Point p2)
            {
                return Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            }

            private void DrawDashedLine(Mat image, Point start, Point end, Scalar color, int thickness)
            {
                double lineLength = Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));
                int dashLength = 8;
                int gapLength = 4;

                double dx = (end.X - start.X) / lineLength;
                double dy = (end.Y - start.Y) / lineLength;

                double currentX = start.X;
                double currentY = start.Y;
                double traveled = 0;

                while (traveled < lineLength)
                {
                    double segmentLength = Math.Min(dashLength, lineLength - traveled);
                    Point segmentStart = new Point((int)currentX, (int)currentY);

                    currentX += dx * segmentLength;
                    currentY += dy * segmentLength;
                    traveled += segmentLength;

                    Point segmentEnd = new Point((int)currentX, (int)currentY);

                    Cv2.Line(image, segmentStart, segmentEnd, color, thickness);

                    // 跳过间隔
                    if (traveled < lineLength)
                    {
                        double gap = Math.Min(gapLength, lineLength - traveled);
                        currentX += dx * gap;
                        currentY += dy * gap;
                        traveled += gap;
                    }
                }
            }

            private void UpdateLineMeasurementDisplay(string windowName)
            {
                using (var displayMat = _currentImageMat.Clone())
                {
                    // 绘制ROI区域
                    //Cv2.Rectangle(displayMat, _curROI.Value, new Scalar(0, 0, 255), 2);

                    // 绘制所有测量
                    foreach (var measurement in _lineMeasurements)
                    {
                        DrawLineWithGuidelines(displayMat, measurement.Item1, measurement.Item2, measurement.Item3);
                    }

                    Cv2.ImShow(windowName, displayMat);
                }
            }

            public void ClearLineMeasurements()
            {
                _lineMeasurements.Clear();
                _isDrawingLine = false;
                StatusMessage = "已清除所有连线测量";
            }
            #endregion
        }
    }

