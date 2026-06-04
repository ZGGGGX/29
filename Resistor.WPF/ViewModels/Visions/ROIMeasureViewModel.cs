
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.Events;
using Newtonsoft.Json;
using OpenCvSharp;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Point = OpenCvSharp.Point;
using Rect = OpenCvSharp.Rect;
using Size = OpenCvSharp.Size;

namespace Resistor.WPF.ViewModels.Visions
{

        public class ROIMeasureViewModel : BindableBase
        {
            IEventAggregator _eventAggregator;

            public ROIMeasureViewModel(IEventAggregator eventAggregator)
            {
                Init标定系数管理Command();
                InitializeCalibrationData();
                //CaptureROICommand = new DelegateCommand(StartLineMeasurementWithGuidelines);
                StartGetPXNumsCommand = new DelegateCommand(OnStartGetPXNums);
                MeasureCommand = new DelegateCommand(OnMeasure);
                RefreshJsonCommand = new DelegateCommand(InitializeCalibrationData);
                _eventAggregator = eventAggregator;

                _eventAggregator.GetEvent<DealImageEvent>().Subscribe(OnGetCurrentFrame);
            }
            public DelegateCommand MeasureCommand { get; private set; }
            public DelegateCommand StartGetPXNumsCommand { get; private set; }
            private Rect? _ROI;
            private Mat _binaryROIMat;
            private Mat _handledMat;
            Point[][] _allContours;
            HierarchyIndex[] _hierarchy;
            private BitmapSource _结果BitmapSource;
            public BitmapSource 结果BitmapSource
            {
                get => _结果BitmapSource;
                set => SetProperty(ref _结果BitmapSource, value);
            }
            bool Is初次识别 = true;
            private void OnMeasure()
            {
                Is初次识别 = false;
                OnStartGetPXNums();

            }
        private Mat _currentImageMat;
        private void OnGetCurrentFrame(BitmapSource tmp)
        {
            //if (tmp != null)
            //{
            CurrentFrame = tmp.Clone();
        }

        #region 标定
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

        #region 从json中读取

        private void LoadFromJson()
        {
            try
            {
                if (File.Exists("calibration_data.json"))
                {
                    string json = File.ReadAllText("calibration_data.json");
                    var data = JsonConvert.DeserializeObject<
                        ObservableCollection<CalibrationCoefficient>
                    >(json);

                    if (data != null && data.Count > 0)
                    {
                        CC = data;
                        SetupCollectionChangeTracking();
                        HasChanges = false;

                        // 默认选择第一个倍率
                        if (倍率选项.Count > 0)
                        {
                            选中倍率 = 倍率选项.First();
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
                    if (
                        e.PropertyName == nameof(CalibrationCoefficient.倍率)
                        || e.PropertyName == nameof(CalibrationCoefficient.标定系数)
                    )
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

        public ObservableCollection<double> 倍率选项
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
            if (CC == null)
                return;

            var options = CC.Select(x => x.倍率).Distinct().OrderBy(x => x).ToList();

            倍率选项 = new ObservableCollection<double>(options);

            // 如果当前选中的倍率不存在于新选项中，选择第一个
            if (!倍率选项.Contains(选中倍率) && 倍率选项.Count > 0)
            {
                选中倍率 = 倍率选项.First();
            }
        }

        private void Update当前标定系数()
        {
            if (CC == null || 倍率选项 == null || 倍率选项.Count == 0)
            {
                当前标定系数 = 0;
                return;
            }

            var coefficient = CC.FirstOrDefault(x => Math.Abs(x.倍率 - 选中倍率) < 0.001);
            if (coefficient != null)
            {
                当前标定系数 = coefficient.标定系数;
            }
            else
            {
                当前标定系数 = 0;
            }
        }

        #endregion
        #endregion
        #region 新增输入属性

        // 新增输入属性
        private double _new倍率 = 1.0;
        private double _new实际长度 = 25.0;
        private int _new像素个数 = 100;
        public double New倍率
        {
            get => _new倍率;
            set => SetProperty(ref _new倍率, value);
        }

        public double New实际长度
        {
            get => _new实际长度;
            set => SetProperty(ref _new实际长度, value);
        }

        public int New像素个数
        {
            get => _new像素个数;
            set => SetProperty(ref _new像素个数, value);
        }

        #endregion

        #region 标定系数保存

        private ObservableCollection<CalibrationCoefficient> _cc;

        public ObservableCollection<CalibrationCoefficient> CC
        {
            get => _cc;
            set => SetProperty(ref _cc, value);
        }

        private CalibrationCoefficient _selectedCC;

        public CalibrationCoefficient SelectedCC
        {
            get => _selectedCC;
            set { SetProperty(ref _selectedCC, value); }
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

        public bool HasChanges
        {
            get => _hasChanges;
            set
            {
                SetProperty(ref _hasChanges, value);
                SaveCalibrationCommand.RaiseCanExecuteChanged();
            }
        }
        private CalibrationCoefficient _标定系数Model; // 像素/毫米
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
                CC = new ObservableCollection<CalibrationCoefficient>
                {
                    new CalibrationCoefficient
                    {
                        倍率 = 0.7,
                        实际长度 = 25,
                        像素个数 = 100,
                    },
                    new CalibrationCoefficient
                    {
                        倍率 = 1.0,
                        实际长度 = 25,
                        像素个数 = 150,
                    },
                    new CalibrationCoefficient
                    {
                        倍率 = 1.5,
                        实际长度 = 25,
                        像素个数 = 200,
                    },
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
                System.Windows.MessageBox.Show(
                    "请输入有效的数值！",
                    "输入错误",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            // 创建新项目
            var newItem = new CalibrationCoefficient
            {
                倍率 = New倍率,
                实际长度 = New实际长度,
                像素个数 = New像素个数,
            };

            // 检查是否已存在相同倍率的记录
            if (CC.Any(x => Math.Abs(x.倍率 - New倍率) < 0.001))
            {
                var result = System.Windows.MessageBox.Show(
                    $"倍率 {New倍率} 已存在，是否覆盖？",
                    "确认覆盖",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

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
            return New倍率 > 0 && New实际长度 > 0 && New像素个数 > 0;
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
                var result = System.Windows.MessageBox.Show(
                    $"确定要删除倍率 {SelectedCC.倍率} 的记录吗？",
                    "确认删除",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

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

                System.Windows.MessageBox.Show(
                    "标定数据保存成功！",
                    "成功",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"保存失败: {ex.Message}",
                    "错误",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private bool CanSaveCalibration()
        {
            return HasChanges && CC != null && CC.Count > 0;
        }

        private void ResetCalibration()
        {
            var result = System.Windows.MessageBox.Show(
                "确定要重置所有标定数据吗？",
                "确认重置",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                InitializeCalibrationData();
                HasChanges = false;
            }
        }

        #endregion


        #endregion
        #endregion

        #region ROI框选
        private async void OnStartGetPXNums()
        {
            if (Is初次识别)
            {
                当前标定系数 = 1;
            }

            _currentImageMat = BitmapSourceToMat(CurrentFrame);
            //var grayMat = ConvertToGray(_currentImageMat);
            var 滤波1 = MedianFilter(_currentImageMat);
            var 滤波 = GaussianBlur(滤波1);

            //选择ROI
            _ROI = await SelectROIAsync(滤波);
            ////灰度图片
            //if (_ROI != null)
            //{


            if (_ROI != null)
            {


                //去噪（中值 -->高斯）


                //var 滤波 = GaussianBlur(grayMat);

                //二值化
                //_binaryROIMat.Dispose();
                _binaryROIMat = BinarizeROI(滤波, (Rect)_ROI).Clone();

                //形态学操作
                //腐蚀前景
                _handledMat = Erode(_binaryROIMat, 6);

                //分析轮廓
                _allContours = ExtractExternalContours(_handledMat);
                // 找到面积最大的轮廓
                Point[] largestContour = _allContours
                    .OrderByDescending(contour => Cv2.ContourArea(contour))
                    .FirstOrDefault();


                if (largestContour != null && largestContour.Length > 0)
                {
                    // 创建绘制用的图像（如果是现有图像，可以直接使用）
                    Mat result = new Mat(_currentImageMat.Size(), MatType.CV_8UC3, new Scalar(0, 0, 0));

                    // 计算最小外接矩形
                    RotatedRect minAreaRect = Cv2.MinAreaRect(largestContour);

                    // 绘制原始轮廓
                    Cv2.DrawContours(result, new Point[][] { largestContour }, 0,
                        new Scalar(0, 255, 0), 2); // 绿色轮廓

                    // 绘制最小外接矩形
                    Point2f[] rectPoints = minAreaRect.Points();
                    for (int i = 0; i < 4; i++)
                    {
                        Cv2.Line(result,
                            (Point)rectPoints[i],
                            (Point)rectPoints[(i + 1) % 4],
                            new Scalar(0, 0, 255), 2); // 红色矩形
                    }

                    //Cv2.ImShow("Min Area Rectangle", result);

                }
                // 创建结果显示图像

                var resImage = ExtractROIMat(BitmapSourceToMat(CurrentFrame), (Rect)_ROI);
                //var resImage = BitmapSourceToMat(CurrentFrame);
                // 1. 绘制原始轮廓（红色）
                Cv2.DrawContours(resImage, new Point[][] { largestContour }, 0,
                                new Scalar(0, 0, 255), 2);

                // 2. 绘制最小外接矩形（红色）

                //var res = DrawRectFromVerticalMinDistances(resImage, largestContour, new Scalar(0, 255, 0));
                var res = DrawMinAreaRectangle(resImage, largestContour, new Scalar(0, 255, 0));
                // 3. 添加文本信息
                RotatedRect rotatedRect = Cv2.MinAreaRect(largestContour);


                结果BitmapSource = MatToBitmapSource(res);
                //}
                Is初次识别 = true;
            }
        }
        public Mat DrawMinAreaRectangle(Mat image, Point[] contour, Scalar color, int thickness = 2)
        {
            Mat result = image.Clone();

            if (contour == null || contour.Length < 3)
                return result;

            try
            {
                // 1. 计算最小外接矩形
                RotatedRect minAreaRect = Cv2.MinAreaRect(contour);

                // 2. 获取矩形的四个顶点
                Point2f[] rectPoints = minAreaRect.Points();

                // 3. 绘制最小外接矩形
                for (int i = 0; i < 4; i++)
                {
                    Cv2
        .Line(result,
                            (Point)rectPoints[i],
                            (Point)rectPoints[(i + 1) % 4],
                            color
        , thickness);
                }



             
                DrawRotatedRectFeatures(result, minAreaRect);
           
                Point center = new Point((int)minAreaRect.Center.X, (int)minAreaRect.Center.Y);
                Cv2
        .Circle(result, center, 4, new Scalar(255, 0, 0), -1); // 蓝色中心点

                // 5. 可选：绘制原始轮廓（绿色）
                Cv2
        .DrawContours(result, new Point[][] { contour }, 0,
                                new Scalar(0, 255, 0), 1);

                // 6. 添加尺寸
                AddRectangleInfoText(result, 当前标定系数, minAreaRect);

                return result;
            }
            catch (Exception ex)
            {
                Console
        .WriteLine($"绘制最小外接矩形失败: {ex.Message}");
                return result;
            }
        }
        // 简化版：绘制中心点到四边的垂直距离
        private void DrawRotatedRectFeatures(Mat image, RotatedRect rotatedRect)
        {
            Point2f center = rotatedRect.Center;
            Point2f[] rectPoints = rotatedRect.Points();

            // 绘制中心点
            Cv2.Circle(image, (Point)center, 5, new Scalar(255, 0, 0), -1);

            // 计算并绘制到四条边的垂直距离
            for (int i = 0; i < 4; i++)
            {
                Point2f p1 = rectPoints[i];
                Point2f p2 = rectPoints[(i + 1) % 4];

                // 计算垂足点
                Point2f footPoint = GetFootPoint(center, p1, p2);

                // 绘制垂直距离线（黄色）
                Cv2.Line(image, (Point)center, (Point)footPoint, new Scalar(0, 255, 255), 2);

                // 标记垂足点（红色）
                Cv2.Circle(image, (Point)footPoint, 3, new Scalar(0, 0, 255), -1);
            }
        }

        // 计算点到直线的垂足
        private Point2f GetFootPoint(Point2f point, Point2f lineP1, Point2f lineP2)
        {
            float dx = lineP2.X - lineP1.X;
            float dy = lineP2.Y - lineP1.Y;

            float u = ((point.X - lineP1.X) * dx + (point.Y - lineP1.Y) * dy) / (dx * dx + dy * dy);
            u = Math.Max(0, Math.Min(1, u)); // 限制在线段范围内

            return new Point2f(lineP1.X + u * dx, lineP1.Y + u * dy);
        }
        private void AddRectangleInfoText(Mat image, double 标定系数, RotatedRect rotatedRect)
        {
            // 获取矩形信息
            Point2f center = rotatedRect.Center;
            Size2f size = rotatedRect.Size;
            float angle = rotatedRect.Angle;

            // 计算实际尺寸（应用标定系数）
            float actualWidth = (float)(size.Width / 标定系数);
            float actualHeight = (float)(size.Height / 标定系数);

            // 获取矩形的四个顶点
            Point2f[] rectPoints = rotatedRect.Points();

            // 计算矩形的边界框
            float minX = rectPoints.Min(p => p.X);
            float maxX = rectPoints.Max(p => p.X);
            float minY = rectPoints.Min(p => p.Y);
            float maxY = rectPoints.Max(p => p.Y);

            // 计算矩形内部右下角位置（留出边距）
            int innerRightX = (int)(maxX - 10);  // 距离矩形右边界10像素
            int innerBottomY = (int)(maxY - 10); // 距离矩形底边界10像素

            // 根据识别状态显示不同的文本
            string sizeInfo;
            //string angleInfo = $"Angle: {angle:F1}°";

            if (Is初次识别 == true)
            {
                sizeInfo = $"W H - {size.Width:F0} x {size.Height:F0} px";
            }
            else
            {
                sizeInfo = $"W H - {actualWidth:F2} x {actualHeight:F2} mm";
            }

            // 组合文本（尺寸和角度）
            string fullText = $"{sizeInfo}";

            // 获取文本尺寸以进行右对齐
            Size textSize = Cv2.GetTextSize(fullText, HersheyFonts.HersheySimplex, 0.8, 1, out int baseline);
            int textX = innerRightX - textSize.Width;  // 右对齐
            int textY = innerBottomY;

            // 添加半透明背景以便文本更清晰
            Rect textBgRect = new Rect(textX - 2, textY - textSize.Height - 2,
                                     textSize.Width + 4, textSize.Height + 4 + baseline);

            // 确保背景矩形不超出图像边界
            if (textBgRect.X >= 0 && textBgRect.Y >= 0 &&
                textBgRect.X + textBgRect.Width < image.Width &&
                textBgRect.Y + textBgRect.Height < image.Height)
            {
                Mat roi = image[textBgRect];
                Cv2.AddWeighted(roi, 0.6, new Mat(roi.Size(), roi.Type(), new Scalar(0, 0, 0)), 0.4, 0, roi);
            }

            // 在矩形内部右下角绘制文本
            Cv2.PutText(image, fullText, new Point(textX, textY),
                       HersheyFonts.HersheySimplex, 0.8, new Scalar(0, 0, 255), 2);

            //// 可选：在图像左上角显示详细信息
            //string detailInfo = $"Center: ({center.X:F0}, {center.Y:F0}) Size: {size.Width:F1}×{size.Height:F1}";
            //Cv2.PutText(image, detailInfo, new Point(10, 30),
            //           HersheyFonts.HersheySimplex, 0.6, new Scalar(255, 255, 255), 2);
        }

        public Mat BinarizeROI(
          Mat sourceImage,
          Rect roi,
          AdaptiveThresholdTypes method = AdaptiveThresholdTypes.GaussianC,
          ThresholdTypes thresholdType = ThresholdTypes.Binary,
          int blockSize = 31,
          double c = -5,
          bool invert = true// 新增反转参数
      )
        {
            if (sourceImage == null || sourceImage.Empty())
            {
                throw new ArgumentException("源图像为空");
            }

            if (roi.Width <= 0 || roi.Height <= 0)
            {
                throw new ArgumentException("ROI区域无效");
            }

            // 确保ROI在图像范围内
            roi.X = Math.Max(0, Math.Min(roi.X, sourceImage.Width - 1));
            roi.Y = Math.Max(0, Math.Min(roi.Y, sourceImage.Height - 1));
            roi.Width = Math.Min(roi.Width, sourceImage.Width - roi.X);
            roi.Height = Math.Min(roi.Height, sourceImage.Height - roi.Y);

            try
            {
                // 提取ROI区域
                using (var roiMat = new Mat(sourceImage, roi))
                using (var grayMat = new Mat())
                {
                    // 转换为灰度图
                    if (roiMat.Channels() == 3)
                    {
                        Cv2.CvtColor(roiMat, grayMat, ColorConversionCodes.BGR2GRAY);
                    }
                    else
                    {
                        roiMat.CopyTo(grayMat);
                    }

                    // 创建二值化结果Mat
                    var binaryMat = new Mat();

                    // 如果启用反转，调整阈值类型 
                    ThresholdTypes finalThresholdType = thresholdType;
                    if (invert)
                    {
                        // 反转阈值类型
                        finalThresholdType = (thresholdType == ThresholdTypes.Binary)
                            ? ThresholdTypes.BinaryInv
                            : ThresholdTypes.Binary;
                    }

                   

                    // 使用固定阈值进行二值化
                    double customThreshold = 128; // 你的自定义阈值，范围通常是0-255
                    Cv2
            .Threshold(
                        grayMat
            ,
                        binaryMat
            ,
                        customThreshold
            ,      // 自定义阈值
                        255,                 // 最大值
                        finalThresholdType
                    // 阈值类型
                    );

                    return binaryMat;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"ROI二值化处理失败: {ex.Message}", ex);
            }
        }
        #endregion
     


            public DelegateCommand RefreshJsonCommand { get; set; }
            

             #region Mat和BitmapSource 互相转化

            /// <summary>
            /// 将OpenCV Mat转换为WPF BitmapSource
            /// </summary>
            /// // 直接内存转换（高性能）
            private BitmapSource MatToBitmapSource(Mat mat)
            {
                try
                {
                    // 检查图像格式
                    if (mat.Type() != MatType.CV_8UC3 && mat.Type() != MatType.CV_8UC1)
                    {
                        throw new Exception($"不支持的图像格式: {mat.Type()}");
                    }

                    System.Windows.Media.PixelFormat pixelFormat =
                        mat.Type() == MatType.CV_8UC3 ? PixelFormats.Bgr24 : PixelFormats.Gray8;

                    int stride = mat.Cols * mat.ElemSize();
                    byte[] data = new byte[mat.Rows * stride];

                    // 复制数据到托管数组
                    Marshal.Copy(mat.Data, data, 0, data.Length);

                    // 创建BitmapSource
                    return BitmapSource.Create(
                        mat.Width,
                        mat.Height,
                        96,
                        96, // DPI
                        pixelFormat,
                        null,
                        data,
                        stride
                    );
                }
                catch (Exception ex)
                {
                    throw new Exception($"直接转换失败: {ex.Message}");
                }
            }

            private Mat BitmapSourceToMat(BitmapSource bitmapSource)
            {
                if (bitmapSource == null)
                    return null;

                // 将 BitmapSource 转换为 System.Drawing.Bitmap
                Bitmap bitmap;
                using (var outStream = new MemoryStream())
                {
                    BitmapEncoder enc = new BmpBitmapEncoder();
                    enc.Frames.Add(BitmapFrame.Create(bitmapSource));
                    enc.Save(outStream);
                    bitmap = new Bitmap(outStream);
                }

                // 将 Bitmap 转换为 OpenCV Mat
                Mat mat = new Mat();
                //mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);
                bitmap.Dispose();

                return mat;
            }
            #endregion

            

        #region 要调用的函数

        #region ROI 选择函数

        public async Task<Rect?> SelectROIAsync(Mat image)
        {
            if (image == null || image.Empty())
            {
                //StatusMessage = "图像为空，无法选择ROI";
                return null;
            }

            try
            {
                //StatusMessage = "请在图片上框选ROI区域...";

                var result = await Task.Run(() =>
                {
                    try
                    {
                        using (var tempMat = image.Clone())
                        {
                            string windowName = "选择ROI区域 - 拖拽框选，松手确认 (ESC取消)";

                            Cv2.NamedWindow(windowName, WindowFlags.Normal);
                            Cv2.ResizeWindow(windowName, tempMat.Width, tempMat.Height);

                            Rect? selectedROI = new Rect();
                            bool selectionComplete = false;
                            Point startPoint = new Point();
                            bool isSelecting = false;
                            bool windowClosed = false;

                            // 辅助函数：检查窗口是否仍然存在
                            bool IsWindowOpen(string winName)
                            {
                                try
                                {
                                    var prop = Cv2.GetWindowProperty(
                                        winName,
                                        WindowPropertyFlags.Fullscreen
                                    );
                                    return prop >= 0;
                                }
                                catch
                                {
                                    return false;
                                }
                            }

                            // 设置鼠标回调
                            Cv2.SetMouseCallback(
                                windowName,
                                (eventType, x, y, flags, userData) =>
                                {
                                    if (!IsWindowOpen(windowName))
                                        return;

                                    // 限制坐标在图像范围内
                                    x = Math.Max(0, Math.Min(x, tempMat.Width - 1));
                                    y = Math.Max(0, Math.Min(y, tempMat.Height - 1));

                                    if (eventType == MouseEventTypes.LButtonDown)
                                    {
                                        isSelecting = true;
                                        startPoint = new Point(x, y);
                                        selectedROI = new Rect(x, y, 0, 0);
                                    }
                                    else if (eventType == MouseEventTypes.MouseMove && isSelecting)
                                    {
                                        // 计算ROI，确保不超出图像边界
                                        int roiX = Math.Min(x, startPoint.X);
                                        int roiY = Math.Min(y, startPoint.Y);
                                        int roiWidth = Math.Abs(x - startPoint.X);
                                        int roiHeight = Math.Abs(y - startPoint.Y);

                                        // 确保ROI不超出图像边界
                                        roiWidth = Math.Min(roiWidth, tempMat.Width - roiX);
                                        roiHeight = Math.Min(roiHeight, tempMat.Height - roiY);

                                        selectedROI = new Rect(roiX, roiY, roiWidth, roiHeight);

                                        // 实时显示选择区域
                                        using (var displayMat = tempMat.Clone())
                                        {
                                            // 绘制选择矩形
                                            Cv2.Rectangle(
                                                displayMat,
                                                (Rect)selectedROI,
                                                Scalar.Green,
                                                2
                                            );

                                            // 绘制十字准星
                                            Cv2.DrawMarker(
                                                displayMat,
                                                startPoint,
                                                Scalar.Blue,
                                                MarkerTypes.Cross,
                                                20,
                                                2
                                            );
                                            Cv2.DrawMarker(
                                                displayMat,
                                                new Point(x, y),
                                                Scalar.Red,
                                                MarkerTypes.Cross,
                                                20,
                                                2
                                            );

                                            // 显示尺寸信息
                                            string sizeInfo =
                                                $"{selectedROI.Value.Width} x {selectedROI.Value.Height}";
                                            Cv2.PutText(
                                                displayMat,
                                                sizeInfo,
                                                new Point(
                                                    selectedROI.Value.X,
                                                    selectedROI.Value.Y - 10
                                                ),
                                                HersheyFonts.HersheySimplex,
                                                0.7,
                                                Scalar.Green,
                                                2
                                            );

                                            Cv2.ImShow(windowName, displayMat);
                                        }
                                    }
                                    else if (eventType == MouseEventTypes.LButtonUp && isSelecting)
                                    {
                                        isSelecting = false;
                                        // 触摸屏：松手即确认，检查最小尺寸
                                        if (
                                            selectedROI.Value.Width > 10
                                            && selectedROI.Value.Height > 10
                                        )
                                        {
                                            selectionComplete = true;
                                        }
                                        else
                                        {
                                            // 如果选择区域太小，清空选择并重置显示
                                            selectedROI = new Rect(0, 0, 0, 0);
                                            using (var displayMat = tempMat.Clone())
                                            {
                                                Cv2.ImShow(windowName, displayMat);
                                            }
                                        }
                                    }
                                }
                            );

                            // 初始显示
                            using (var displayMat = tempMat.Clone())
                            {
                                Cv2.ImShow(windowName, displayMat);
                            }

                            // 等待选择完成或窗口关闭
                            DateTime lastUpdate = DateTime.Now;
                            while (!selectionComplete && !windowClosed)
                            {
                                int key = Cv2.WaitKey(30);

                                if (key == 27) // ESC键
                                {
                                    selectedROI = new Rect(0, 0, 0, 0);
                                    break;
                                }

                                // 检查窗口是否被关闭
                                if (!IsWindowOpen(windowName))
                                {
                                    windowClosed = true;
                                    selectedROI = new Rect(0, 0, 0, 0);
                                    break;
                                }

                                // 定期更新显示，防止窗口无响应
                                if ((DateTime.Now - lastUpdate).TotalMilliseconds > 500)
                                {
                                    if (IsWindowOpen(windowName))
                                    {
                                        using (var displayMat = tempMat.Clone())
                                        {
                                            if (
                                                selectedROI.Value.Width > 0
                                                && selectedROI.Value.Height > 0
                                            )
                                            {
                                                Cv2.Rectangle(
                                                    displayMat,
                                                    (Rect)selectedROI,
                                                    new Scalar(0, 255, 0),
                                                    2
                                                );
                                            }
                                            Cv2.ImShow(windowName, displayMat);
                                        }
                                    }
                                    lastUpdate = DateTime.Now;
                                }
                            }

                            // 安全销毁窗口（如果还存在）
                            try
                            {
                                if (IsWindowOpen(windowName))
                                {
                                    Cv2.DestroyWindow(windowName);
                                }
                            }
                            catch { }

                            if (selectedROI.Value.Width > 0 && selectedROI.Value.Height > 0)
                            {
                                return selectedROI;
                            }
                            return null;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"ROI选择失败: {ex.Message}");
                    }
                });

                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion

        #region 灰度图处理

        public Mat ConvertToGray(Mat sourceImage, Rect? roi = null)
            {
                if (sourceImage == null || sourceImage.Empty())
                {
                    throw new ArgumentException("源图像为空");
                }
                                               
                try
                {
                    Mat processingImage;

                    // 如果指定了ROI，提取ROI区域；否则使用整张图片
                    if (roi.HasValue)
                    {
                        // 验证和调整ROI区域
                        var validRoi = roi.Value;
                        validRoi.X = Math.Max(0, Math.Min(validRoi.X, sourceImage.Width - 1));
                        validRoi.Y = Math.Max(0, Math.Min(validRoi.Y, sourceImage.Height - 1));
                        validRoi.Width = Math.Min(validRoi.Width, sourceImage.Width - validRoi.X);
                        validRoi.Height = Math.Min(validRoi.Height, sourceImage.Height - validRoi.Y);

                        processingImage = new Mat(sourceImage, validRoi);
                    }
                    else
                    {
                        processingImage = sourceImage;
                    }

                    var grayMat = new Mat();

                    // 转换为灰度图
                    if (processingImage.Channels() == 3)
                    {
                        Cv2.CvtColor(processingImage, grayMat, ColorConversionCodes.BGR2GRAY);
                    }
                    else
                    {
                        processingImage.CopyTo(grayMat);
                    }

                    // 如果创建了临时ROI Mat，需要释放
                    if (roi.HasValue && processingImage != sourceImage)
                    {
                        processingImage.Dispose();
                    }

                    return grayMat;
                }
                catch (Exception ex)
                {
                    throw new Exception($"灰度图转换失败: {ex.Message}", ex);
                }
            }
            #endregion
            #region 去噪

            public Mat GaussianBlur(Mat source, double sigma = 1.0)
            {
                Mat result = new Mat();
                int kernelSize = (int)(sigma * 3) * 2 + 1; // 确保核大小为奇数
                Cv2.GaussianBlur(source, result, new Size(kernelSize, kernelSize), sigma);
                return result;
            }

            public Mat MedianFilter(Mat source, int kernelSize = 3)
            {
                Mat result = new Mat();
                Cv2.MedianBlur(source, result, kernelSize);
                return result;
            }
            #endregion
           

            #region 提取轮廓
            // 提取外部轮廓（最外层轮廓）
            public Point[][] ExtractExternalContours(Mat binaryImage)
            {
                Point[][] contours;
                HierarchyIndex[] hierarchy;

                Cv2.FindContours(
                    binaryImage,
                    out contours,
                    out hierarchy,
                    RetrievalModes.External, // 只提取最外层轮廓
                    ContourApproximationModes.ApproxSimple
                );

                return contours;
            }

          
        #endregion
        #region 提取ROI

        public Mat ExtractROIMat(Mat sourceImage, Rect roi)
            {
                if (sourceImage == null || sourceImage.Empty())
                    throw new ArgumentException("源图像为空");

                if (roi.Width <= 0 || roi.Height <= 0)
                    throw new ArgumentException("ROI区域无效");

                try
                {
                    // 确保ROI在图像范围内
                    Rect safeROI = GetSafeROI(sourceImage, roi);

                    // 直接使用Rect提取ROI区域
                    Mat roiMat = new Mat(sourceImage, safeROI);

                    return roiMat;
                }
                catch (Exception ex)
                {
                    throw new Exception($"提取ROI失败: {ex.Message}", ex);
                }
            }

            // 确保ROI不超出图像边界
            private Rect GetSafeROI(Mat image, Rect roi)
            {
                int x = Math.Max(0, Math.Min(roi.X, image.Width - 1));
                int y = Math.Max(0, Math.Min(roi.Y, image.Height - 1));
                int width = Math.Min(roi.Width, image.Width - x);
                int height = Math.Min(roi.Height, image.Height - y);

                return new Rect(x, y, width, height);
            }
            #endregion
            #region 形态学处理
            /// <summary>
            /// 腐蚀
            /// </summary>
            /// <param name="source"></param>
            /// <param name="kernelSize"></param>
            /// <param name="iterations"></param>
            /// <returns></returns>
            public Mat Erode(Mat source, int kernelSize = 3, int iterations = 1)
            {
                Mat result = new Mat();
                Mat kernel = Cv2.GetStructuringElement(
                    MorphShapes.Rect,
                    new Size(kernelSize, kernelSize)
                );

                Cv2.Erode(source, result, kernel, iterations: iterations);
                kernel.Dispose();

                return result;
            }
            #endregion

            #endregion
        }
    }
