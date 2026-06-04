using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Events;
using Newtonsoft.Json;
using OpenCvSharp;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Resistor.WPF.Evnets;
using Resistor.WPF.Services;
using Resistor.WPF.Services.CameraFactory;
using Resistor.WPF.ViewModels.Visions.Cameras;

namespace Resistor.WPF.ViewModels.Visions.HoleProcess
{
    class VisionCalibrationViewModel : BindableBase
    {

        public MachineCoreService _CoreService;
        private IEventAggregator _eventAggregator;


        public VisionCalibrationViewModel(MachineCoreService CoreService, IEventAggregator eventAggregator,

    IContainerProvider containerProvider)
        {
            _CoreService = CoreService;
            _eventAggregator = eventAggregator;



            Init标定系数管理Command();
            InitializeCalibrationData();
            //CaptureROICommand = new DelegateCommand(StartLineMeasurementWithGuidelines);
            StartGetPXNumsCommand = new DelegateCommand(OnStartGetPXNums);
            MeasureCommand = new DelegateCommand(OnMeasure);
            RefreshJsonCommand = new DelegateCommand(InitializeCalibrationData);

            _eventAggregator.GetEvent<DealImageEvent>().Subscribe(OnGetCurrentFrame);
        }
        public DelegateCommand MeasureCommand { get; private set; }
        public DelegateCommand StartGetPXNumsCommand { get; private set; }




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


        #region ROI框选校准
        private async void OnStartGetPXNums()
        {
            //if (Is初次识别)
            //{
            //    当前标定系数 = 1;
            //}

            //_currentImageMat = BitmapSourceToMat(CurrentFrame);
            ////var grayMat = ConvertToGray(_currentImageMat);
            //var 滤波1 = MedianFilter(_currentImageMat);
            //var 滤波 = GaussianBlur(滤波1);

            ////选择ROI
            //_ROI = await SelectROIAsync(滤波);
            //////灰度图片
            ////if (_ROI != null)
            ////{


            //if (_ROI != null)
            //{


            //    //去噪（中值 -->高斯）


            //    //var 滤波 = GaussianBlur(grayMat);

            //    //二值化
            //    //_binaryROIMat.Dispose();
            //    _binaryROIMat = BinarizeROI(滤波, (Rect)_ROI).Clone();

            //    //形态学操作
            //    //腐蚀前景
            //    _handledMat = Erode(_binaryROIMat, 6);

            //    //分析轮廓
            //    _allContours = ExtractExternalContours(_handledMat);
            //    // 找到面积最大的轮廓
            //    Point[] largestContour = _allContours
            //        .OrderByDescending(contour => Cv2.ContourArea(contour))
            //        .FirstOrDefault();


            //    if (largestContour != null && largestContour.Length > 0)
            //    {
            //        // 创建绘制用的图像（如果是现有图像，可以直接使用）
            //        Mat result = new Mat(_currentImageMat.Size(), MatType.CV_8UC3, new Scalar(0, 0, 0));

            //        // 计算最小外接矩形
            //        RotatedRect minAreaRect = Cv2.MinAreaRect(largestContour);

            //        // 绘制原始轮廓
            //        Cv2.DrawContours(result, new Point[][] { largestContour }, 0,
            //            new Scalar(0, 255, 0), 2); // 绿色轮廓

            //        // 绘制最小外接矩形
            //        Point2f[] rectPoints = minAreaRect.Points();
            //        for (int i = 0; i < 4; i++)
            //        {
            //            Cv2.Line(result,
            //                (Point)rectPoints[i],
            //                (Point)rectPoints[(i + 1) % 4],
            //                new Scalar(0, 0, 255), 2); // 红色矩形
            //        }

            //        //Cv2.ImShow("Min Area Rectangle", result);

            //    }
            //    // 创建结果显示图像

            //    var resImage = ExtractROIMat(BitmapSourceToMat(CurrentFrame), (Rect)_ROI);
            //    //var resImage = BitmapSourceToMat(CurrentFrame);
            //    // 1. 绘制原始轮廓（红色）
            //    Cv2.DrawContours(resImage, new Point[][] { largestContour }, 0,
            //                    new Scalar(0, 0, 255), 2);

            //    // 2. 绘制最小外接矩形（红色）

            //    //var res = DrawRectFromVerticalMinDistances(resImage, largestContour, new Scalar(0, 255, 0));
            //    var res = DrawMinAreaRectangle(resImage, largestContour, new Scalar(0, 255, 0));
            //    // 3. 添加文本信息
            //    RotatedRect rotatedRect = Cv2.MinAreaRect(largestContour);


            //    结果BitmapSource = MatToBitmapSource(res);
            //    //}
            //    Is初次识别 = true;
            //}
        }
        #endregion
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
            set
            {
                if (SetProperty(ref _selectedCC, value))
                {
                    // 刷新删除按钮的可执行状态
                    DeleteCalibrationCommand?.RaiseCanExecuteChanged();
                }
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
        public DelegateCommand RefreshJsonCommand { get; set; }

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
                _eventAggregator.GetEvent<PxCalibrationUpdateEvent>().Publish();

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
    }
}
