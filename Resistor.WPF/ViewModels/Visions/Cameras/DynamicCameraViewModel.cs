using CEPCSYS.Application;
using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using Resistor.WPF.Events;
using Resistor.WPF.Services;
using Resistor.WPF.ViewModels.Visions.Cameras.Help;
using HandyControl.Controls;
using Microsoft.Extensions.Logging;
using OpenCvSharp;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using Resistor.WPF.Evnets;

namespace Resistor.WPF.ViewModels.Visions.Cameras
{                                                      
    public class DynamicCameraViewModel:BindableBase
    {

        #region 行列大小
        private int _row;
        public int Row
        {
            get => _row;
            set => SetProperty(ref _row, value);
        }

        private int _column;
        public int Column
        {
            get => _column;
            set => SetProperty(ref _column, value);
        }

        private int _rowSpan = 1; // 默认值为1
        public int RowSpan
        {
            get => _rowSpan;
            set => SetProperty(ref _rowSpan, value);
        }

        private int _columnSpan = 1; // 默认值为1
        public int ColumnSpan
        {
            get => _columnSpan;
            set => SetProperty(ref _columnSpan, value);
        }

        private Visibility _visibility = Visibility.Visible;
        public Visibility Visibility
        {
            get => _visibility;
            set => SetProperty(ref _visibility, value);
        }
        #endregion

        public ObservableCollection<CameraCommandViewModel> DynamicCommands { get; }
                = new ObservableCollection<CameraCommandViewModel>();

        private  CameraInfo _CurCamera;
        public CameraInfo CurCamera
        {
            get { return _CurCamera; }
            set=>SetProperty(ref _CurCamera, value);
        }

        public LedLightController _cameraLight { get; set; }
        MachineCoreService _CoreService;
        private readonly IDialogService _dialogService;
        private readonly SettingDialogService _settingdialogService;
        private float _currentGain = 12.5F;
        public float CurrentGain
        {
            get => _currentGain;
            set => SetProperty(ref _currentGain, value);
        }
        private float _currentExposure = 10000;
        public float CurrentExposure
        {
            get => _currentExposure;
            set => SetProperty(ref _currentExposure, value);
        }

        private int _currentLight ;
        public int CurrentLight
        {
            get => _currentLight;
            set => SetProperty(ref _currentLight, value);
        }


        private IContainerProvider _containerProvider;
        private IEventAggregator _eventAggregator;
       
        private ICNLog _logger;
        private bool is全屏SwitchVisiable;
        public bool Is全屏SwitchVisiable {  get=> is全屏SwitchVisiable; set=> SetProperty(ref is全屏SwitchVisiable,value); }
        #region 构造函数
        public DynamicCameraViewModel(CameraInfo cameraInfo, MachineCoreService machineCoreService, IEventAggregator eventAggregator, 
            SettingDialogService settingdialogService, IContainerProvider containerProvider, LedLightController cameraLight=null)
       
        {
            _CoreService = machineCoreService;
            _settingdialogService = settingdialogService;
           _containerProvider = containerProvider;
            _logger=_containerProvider.Resolve<ICNLog>();
            _eventAggregator = eventAggregator;
            _CurCamera = cameraInfo ?? throw new ArgumentNullException(nameof(cameraInfo));
            _cameraLight = cameraLight;

            Is全屏SwitchVisiable = true;
            if (_CurCamera.CameraName.Contains("旁轴")|| _CurCamera.CameraName.Contains("观墨"))
            {
                Is全屏SwitchVisiable = false;
            }
            

            _eventAggregator.GetEvent<HardwareStateUpdateEvent>().Subscribe(OnAlterCameraStates, ThreadOption.UIThread);
            eventAggregator.GetEvent<FrameUpdateEvent>().Subscribe(OnFrameReceived, ThreadOption.UIThread);

            // 1. 初始化基本命令（连接、断开、拍照等）
            InitializeCommands();


            // 2. 🔥 关键：根据CameraInfo的功能动态创建按钮
            InitializeDynamicCommands();
            ToggleFullScreenCommand = new DelegateCommand<bool?>(OnToggleFullScreen);

        }
        
             private bool _isFullScreenSwitch;
        public bool IsFullScreenSwitch
        {
            get => _isFullScreenSwitch;
            set => SetProperty(ref _isFullScreenSwitch, value);
        }
        public DelegateCommand<bool?> ToggleFullScreenCommand { get; set; }



        //private void OnToggleFullScreen()
        //{
        //    // 通过事件聚合器发布自身（通知父级切换全屏）
        //    _eventAggregator.GetEvent<ToggleFullScreenEvent>().Publish(this);
        //}
        private void OnToggleFullScreen(bool? isChecked)
        {
            if (!isChecked.HasValue)
                return;
            if (isChecked.Value)
            {

                _eventAggregator.GetEvent<ToggleFullScreenEvent>().Publish(this);
                IsFullScreenSwitch = false;


            }
            else
            {
                
                _eventAggregator.GetEvent<ToggleFullScreenEvent>().Publish(this);
                IsFullScreenSwitch = true;


            }

        }

        private void OnAlterCameraStates(ConnectStatusChangedEventArgs  args)
        {

            if (args.HardwareId == _CurCamera.HardwareId) {
                if (!args.IsConnected) {

                    _CurCamera.IsConnected = false;
                StatusText = "相机断开连接";
                }
            }
        }

        #endregion

        //当前图像帧---订阅帧事件
        private BitmapSource _currentFrame;
        public BitmapSource CurrentFrame
        {
            get => _currentFrame;
            set => SetProperty(ref _currentFrame, value);
        }

        private BitmapSource _lastFrame; // 缓存上一帧，避免重复创建
        private  async void OnFrameReceived(FrameCapturedEventArgs args)
        {
            
            if (args.HardwareId == _CurCamera.HardwareId)
            {
                var bitmap = CreateBitmapFromArgs(args);

                if (bitmap != null)
                {
                    BitmapSource finalFrame = bitmap;
                    if (_CurCamera.CameraName == "定位相机")
                    {

                        var frame = RotateBitmap90(bitmap);
                        CurrentFrame = RotateBitmap90(frame);


                    }
                    else
                    {
                        //CurrentFrame = RotateBitmapArbitrary(bitmap, 30);
                        CurrentFrame = bitmap;

                    }

                }
                _eventAggregator.GetEvent<SyncFrameEvent>().Publish(CurrentFrame);
            }
        }


        public BitmapSource RotateBitmapArbitrary(BitmapSource source, double angle)
        {
            DrawingVisual visual = new DrawingVisual();
            using (DrawingContext context = visual.RenderOpen())
            {
                context.PushTransform(new RotateTransform(angle, source.Width / 2, source.Height / 2));
                context.DrawImage(source, new System.Windows.Rect(0, 0,source.Width, source.Height));
            }
            RenderTargetBitmap target = new RenderTargetBitmap(
            (int)source.Width, (int)source.Height, 96, 96, PixelFormats.Pbgra32);
            target.Render(visual);
            return target;
        }
        #region 处理传递过来的相机采集帧


        private BitmapSource CreateBitmapFromArgs(FrameCapturedEventArgs args)
        {
            if (args.FrameDataPointer == IntPtr.Zero)
                return null;

            try
            {
                var bitmap = BitmapSource.Create(
                    args.Width,
                    args.Height,
                    96, 96,
                    args.PixelFormat,
                    null,
                    args.FrameDataPointer,
                    args.BufferSize,
                    args.Stride);
                bitmap.Freeze();


              

                return bitmap;
            }
            catch (Exception)
            {
                return null;
            }
        }


        //private BitmapSource CreateBitmapFromArgs(FrameCapturedEventArgs args)
        //{
        //    if (args.FrameDataPointer == IntPtr.Zero)
        //        return null;

        //    try
        //    {

        //        // 计算 stride
        //        int bitsPerPixel = args.PixelFormat.BitsPerPixel;
        //        int stride = args.Width * bitsPerPixel / 8;

        //        // 确保 stride 是4的倍数（32位对齐）
        //        if (stride % 4 != 0)
        //        {
        //            stride= stride + (4 - stride % 4);
        //        }

        //        // 计算缓冲区大小
        //        int bufferSize = stride * args.Height;
        //        var bitmap = BitmapSource.Create(
        //            args.Width,
        //            args.Height,
        //            96, 96,  
        //            args.PixelFormat,
        //            null,   
        //            args.FrameDataPointer,
        //            bufferSize,
        //            stride
        //           );
        //        bitmap.Freeze();



        //        return bitmap;
        //    }
        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //}

        private BitmapSource RotateBitmap90(BitmapSource source)
        {
            TransformedBitmap transformedBitmap = new TransformedBitmap();
            transformedBitmap.BeginInit();
            transformedBitmap.Source = source;
            transformedBitmap.Transform = new RotateTransform(90);
            transformedBitmap.EndInit();

            return transformedBitmap;
        }
        #endregion

        #region 根据功能是否可用来 一次性创建 动态按钮

        private void InitializeDynamicCommands()
        {
            DynamicCommands.Clear();

            // 拍照功能
            if (CurCamera.Functions.HasFunction(CameraFunction.CanTakePhoto))
            {
                DynamicCommands.Add(new CameraCommandViewModel
                {
                    Name = "拍照",
                    ButtonType = Help.ButtonType.PushButton,
                    StyleName = "PrimaryButtonStyle",
                    Command = TakePhotoCommand,
                    ToolTip = "单张采集" });
            }

            // 录像功能
            if (CurCamera.Functions.HasFunction(CameraFunction.CanRecord))
            {

                var toggleButton = new CameraCommandViewModel
                {
                    ButtonType = Help.ButtonType.ToggleButton,
                    StyleName = "TextToggleButton",
                    Tag = new Tuple<string, string>("录像关", "录像开"),
                    Command = RecordCommand,
                    Width = 85,
                    Height = 26
                };

                // 初始状态
                toggleButton.UpdateState(IsOpen录像);

                // 监听按钮状态变化
                toggleButton.StateChanged += (sender, state) =>
                {
                    IsOpen录像 = state;
                };

                // 监听IsOpen录像变化
                PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(IsOpen录像))
                    {
                        toggleButton.UpdateState(IsOpen录像);
                    }
                };

                DynamicCommands.Add(toggleButton);
                //DynamicCommands.Add(new CameraCommandViewModel
                //{
                //    ButtonType = Help.ButtonType.ToggleButton,
                //    StyleName = "TextToggleButton",
                //    Tag = new Tuple<string, string>("录像关", "录像开"),  // 🔥 传入文本
                //    Command = RecordCommand,
                //    IsChecked= IsOpen录像,
                //    Width = 85,   // 正常尺寸
                //    Height = 26
                //});
            }
            // 光源功能---中小曲面有区别
            if (CurCamera.Functions.HasFunction(CameraFunction.CanSetLight))
            {
                

                switch (_CoreService.GetMachineConfig().Type)
                {
                    case "5X_S":

                        var toggleButton = new CameraCommandViewModel
                        {
                            ButtonType = Help.ButtonType.ToggleButton,
                            StyleName = "TextToggleButton",
                            Tag = new Tuple<string, string>("光源关", "光源开"),
                            Command = LightCommand,
                            Width = 85,
                            Height = 26
                        };

                        // 初始状态
                        toggleButton.UpdateState(IsOpen光源);

                        // 监听按钮状态变化
                        toggleButton.StateChanged += (sender, state) =>
                        {
                            IsOpen光源 = state;
                        };

                        // 监听IsOpen录像变化
                        PropertyChanged += (s, e) =>
                        {
                            if (e.PropertyName == nameof(IsOpen光源))
                            {
                                toggleButton.UpdateState(IsOpen光源);
                            }
                        };

                        DynamicCommands.Add(toggleButton);
                      
                        break;

                    case "5X_M":
                    case "5X_L":
                    case "5X_29":
                        DynamicCommands.Add(new CameraCommandViewModel
                        {
                            ButtonType = Help.ButtonType.PushButton,
                            StyleName = "PrimaryButtonStyle",
                            Name = $"光强: {_currentLight} ",
                            Command = _settingdialogService.CreateLightSettingCommand(() => _currentLight, OnLightChanged),
                            ToolTip = "点击设置光强值",
                            //Width = 85, 
                            //Height = 26
                        });
                        break;

                }
                

            }

            // 十字线
            if (CurCamera.Functions.HasFunction(CameraFunction.CanSetCrossLine))
            {


                DynamicCommands.Add(new CameraCommandViewModel
                {
                    ButtonType = Help.ButtonType.ToggleButton,
                    StyleName = "TextToggleButton",
                    Tag = new Tuple<string, string>("十字线关", "十字线开"),
                    Command = CrossLineCommand,
                    Width = 100,
                    Height = 26
                });
            }

            // 增益功能
            if (CurCamera.Functions.HasFunction(CameraFunction.CanSetGain))
            {
                DynamicCommands.Add(new CameraCommandViewModel
                {
                    ButtonType = Help.ButtonType.PushButton,
                    StyleName = "PrimaryButtonStyle",
                    Name = $"增益: {_currentGain} dB",
                    Command = _settingdialogService.CreateGainSettingCommand(()=>CurrentGain, OnGainChanged),
                    ToolTip = "点击设置增益值",
                    //Width = 80,
                    //Height = 26
                });
            }

            //曝光功能
            if (CurCamera.Functions.HasFunction(CameraFunction.CanSetExposure))
            {
                DynamicCommands.Add(new CameraCommandViewModel
                {
                    ButtonType = Help.ButtonType.PushButton,
                    StyleName = "PrimaryButtonStyle",
                    Name = $"曝光: {_currentExposure} ms",
                    Command = _settingdialogService.CreateExposureSettingCommand(()=>CurrentExposure, OnExposureChanged),
                    ToolTip = "点击设置曝光值",
                    //Width = 80,
                    //Height = 26
                });


            }

            #region 缩放

            // 🔥 新增：缩放功能按钮
            if (CurCamera.Functions.HasFunction(CameraFunction.CanZoom)) // 可以添加CanZoom到CameraFunction枚举
            {
                // 放大按钮
                DynamicCommands.Add(new CameraCommandViewModel
                                {
                                    Name= "放大",
                                    ButtonType= Help.ButtonType.PushButton,
                                    StyleName = "PrimaryButtonStyle",
                                    Command = ZoomInCommand,
                                    ToolTip= "放大图像",
                                    //Width= 80,
                                    //Height= 26
                                });

                // 缩小按钮
                DynamicCommands.Add(new CameraCommandViewModel
                                {
                                    Name= "缩小",
                                    ButtonType= Help.ButtonType.PushButton,
                                    StyleName = "PrimaryButtonStyle",
                                    Command = ZoomOutCommand,
                                    ToolTip= "缩小图像",
                                    //Width= 80,
                                    //Height= 26
                                    });

                // 重置按钮
                DynamicCommands.Add(new CameraCommandViewModel
                                {
                                    Name = "重置",
                                    ButtonType = Help.ButtonType.PushButton,
                                    StyleName = "PrimaryButtonStyle",
                                    Command = ResetZoomCommand,
                                    ToolTip = "重置缩放",
                                    //Width = 80,
                                    //Height = 26
                                });


            }
            #endregion
            #region 处理图像
            if (CurCamera.Functions.HasFunction(CameraFunction.CanDealImage))
            {
                DynamicCommands.Add(new CameraCommandViewModel
                {
                    ButtonType = Help.ButtonType.PushButton,
                    StyleName = "PrimaryButtonStyle",
                    Name = $"处理图像",
                    Command = DealImageCommand,
                    ToolTip = "点击处理图像",
                    //Width = 80,
                    //Height = 26
                });

                DynamicCommands.Add(new CameraCommandViewModel
                {
                    ButtonType = Help.ButtonType.PushButton,
                    StyleName = "PrimaryButtonStyle",
                    Name = $"点测量",
                    Command = PointDealImageCommand,
                    ToolTip = "点击处理图像",
                    //Width = 80,
                    //Height = 26
                });
            }
            #endregion
        }



        #endregion


        // 状态文本
        private string _statusText;
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }





        #region 1. 私有字段

        private BitmapSource _previewImage;
        private bool _isPreviewing;
        private string _errorMessage;

        #endregion



        #region 命令--委托---初始化命令
        private void InitializeCommands()
        {
            // 基础命令
            ConnectCommand = new DelegateCommand(OnConnect);
            DisconnectCommand = new DelegateCommand(OnDisconnect);
            StartGrabCommand= new DelegateCommand(OnStartGrab);
            StopGrabCommand= new DelegateCommand(OnStopGrab);
            //特有功能
            TakePhotoCommand = new DelegateCommand(OnTakePhoto);
            RecordCommand = new DelegateCommand<bool?>(OnRecord);
            CrossLineCommand = new DelegateCommand<bool?>(OnCrossLine);
            LightCommand = new DelegateCommand<bool?>(OnLightChanged);

            //#region 缩放

            //ZoomInCommand= new DelegateCommand(OnZoomIn);
            //ZoomOutCommand= new DelegateCommand(OnZoomOut);
            //ResetZoomCommand= new DelegateCommand(OnResetZoom);

            //#endregion
            //DealImageCommand = new DelegateCommand(OnDealImage);
            //PointDealImageCommand = new DelegateCommand(OnPointDealImage);
        }

        #region 命令
        // 基础命令
        public DelegateCommand ConnectCommand { get; set; }//连接
        public DelegateCommand DisconnectCommand { get; set; }//断开连接
        public DelegateCommand StartGrabCommand { get; set; }//采集
        public DelegateCommand StopGrabCommand { get; set; }//停止采集

        //动态命令   特有功能（根据功能显示）
        public DelegateCommand TakePhotoCommand { get; set; }//拍照OR截图
        public DelegateCommand<bool?> RecordCommand { get; set; }//录像

        public DelegateCommand<bool?> CrossLineCommand { get; set; }//十字线

        //增益、增益、光源---设定值
        public DelegateCommand<bool?> LightCommand {  get; set; }
        //放大
        //缩小
        //重置大小

        //处理图像
        public DelegateCommand DealImageCommand { get; set; }
        public DelegateCommand PointDealImageCommand { get; set; }

        #endregion

        #region 委托


        #region 连接、采集

        private async void OnConnect()
        {


            var res = await _CoreService._CameraOperationService.ConnectCamera (_CurCamera.HardwareId);

            if (res)
            {
                CurCamera.IsConnected=true;
                Growl.Success("连接成功");
                StatusText = "相机已连接(可开始采集)";
            }
            else
            {
                
                Growl.Warning("连接失败");
                StatusText = "相机未连接";
            }
        }

       
        public async void OnDisconnect()
        {
            var res = await _CoreService._CameraOperationService.DisConnectCamera(_CurCamera.HardwareId);


            if (res)
            {
                CurCamera.IsConnected=false;
                
                Growl.Success("断连成功");
                StatusText = "相机已断开连接";
            }
            else
            {
                Growl.Warning("断连失败");
                StatusText = "相机断开连接失败/找不到相机";
            }

        }

        public async void OnStartGrab() 
        {


            var res =  _CoreService._CameraOperationService.StartGrab(_CurCamera.HardwareId, CurrentExposure,CurrentGain);

            if (res)
            {
                StatusText = "采集中...";
            }
            else
            {
                StatusText = "开启采集失败";
            }

        }
        public async void OnStopGrab()
        {

            var res = _CoreService._CameraOperationService.StopGrab(_CurCamera.HardwareId);

            if (res)
            {
                StatusText = "停止采集";
            }
            else
            {
                StatusText = "停止采集失败";
            }


        }
        #endregion

        #region 增益曝光

        
        private async void OnGainChanged(float newGain)
        {
         

            var res = _CoreService._CameraOperationService.SetGain(_CurCamera.HardwareId,newGain);

            if (res)
            {
                _currentGain = newGain;
                // 更新按钮显示
                var gainButton = DynamicCommands.First(c => c.Name != null && c.Name.Contains("增益"));
                gainButton.Name = $"增益: {_currentGain:F2} dB";
                Growl.Success("设置成功");
            }
            else
            {
                Growl.Warning("设置失败");
            }

        }

        private async void OnExposureChanged(float newVal)
        {
        

           
            var res = _CoreService._CameraOperationService.SetExposure(_CurCamera.HardwareId, newVal);
            if (res)
            {
                _currentExposure = newVal;
                // 更新按钮显示
                var gainButton = DynamicCommands.First(c => c.Name != null && c.Name.Contains("曝光"));
                gainButton.Name = $"曝光: {_currentExposure:F2} ms";
                Growl.Success("设置成功");
            }
            else
            {
                Growl.Warning("设置失败");
            }

        }
        #endregion

        //#region 拍照、录像

        private void OnTakePhoto()
        {
            string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos");

            // 确保目录存在
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            string filePath = Path.Combine(directoryPath, $"Photos_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.jpg");
            // 使用OpenCV保存
            if (CurrentFrame != null)
            {
                using (Mat mat = ConvertToMat(CurrentFrame))
                {
                    // 转换颜色格式
                    if (mat.Channels() == 4)
                        Cv2.CvtColor(mat, mat, ColorConversionCodes.BGRA2BGR);
                    else if (mat.Channels() == 3)
                        Cv2.CvtColor(mat, mat, ColorConversionCodes.RGB2BGR);

                    // 保存图片（高质量JPG）
                    bool success = Cv2.ImWrite(filePath, mat, new ImageEncodingParam(ImwriteFlags.JpegQuality, 95));
                    if (success)
                    {
                        Growl.Success("保存照片成功！");
                    }
                    else
                    {
                        Growl.Warning("保存照片失败！");
                    }
                }

            }
            else
            {
                Growl.Warning("未采集到图片！");
            }
        }
        private Mat ConvertToMat(BitmapSource bitmapSource)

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
            mat = OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);
            bitmap
        .Dispose();

            return mat;
        }

        private bool _isOpen录像;
        public bool IsOpen录像
        {
            get => _isOpen录像;
            set => SetProperty(ref _isOpen录像, value);
        }
        public void OnRecord(bool? isChecked)
        {
            if (isChecked.HasValue)
            {
                // 开启十字
                if (isChecked.Value)
                {
                    if (_CoreService._CameraOperationService.StartRecord(_CurCamera.HardwareId))
                    {
                        Growl.Success("正在录像中...");
                    }
                    else
                    {
                        IsOpen录像 = false;
                        Growl.Warning("开启录像失败");
                    }
                }
                else
                {
                    if (_CoreService._CameraOperationService.StopRecord(_CurCamera.HardwareId))
                    {
                        Growl.Success("已停止录像");
                    }
                    else
                    {
                        IsOpen录像 = true;
                        Growl.Warning("停止录像失败");
                    }

                }
            }
        }


        #endregion

        #region 十字线
        private bool _is十字线Visible;
        public bool Is十字线Visible
        {
            get => _is十字线Visible;
            set => SetProperty(ref _is十字线Visible, value);
        }


        private void OnCrossLine(bool? isChecked)
        {
            if (isChecked.HasValue)
            {
                // 开启十字
                if (isChecked.Value)
                {
                    Is十字线Visible = true;
                }
                else
                {
                    Is十字线Visible = false;
                }
            }
        }
        #endregion

        #region 光源
        private bool _isOpen光源;
        public bool IsOpen光源
        {
            get => _isOpen光源;
            set => SetProperty(ref _isOpen光源, value);
        }
        private void OnLightChanged(bool? isChecked)
        {
            if (_cameraLight != null)
            {
                if (isChecked.HasValue)
                {

                    if (isChecked.Value)
                    {
                        var res = _CoreService.SendData(_cameraLight.LightAddr, 1);
                        if (res)
                        {
                            IsOpen光源 = true;
                            Growl.Success("开启成功");
                        }
                        else
                        {
                            IsOpen光源 = false;
                            Growl.Warning("开启失败");
                        }
                    }
                    else
                    {
                        var res = _CoreService.SendData(_cameraLight.LightAddr, 0);
                        if (res)
                        {
                            IsOpen光源 = false;
                            Growl.Success("关闭成功");
                        }
                        else
                        {
                            IsOpen光源 = true;
                            Growl.Warning("关闭失败");
                        }
                    }
                }
            }
            else
            {
                Growl.Warning("光源为空");
            }

        }
        private void OnLightChanged(int newVal)
        {
            if(_cameraLight != null){
                if (_CoreService._LedLightOperationService.SetLightGrade(_cameraLight.HardwareId, _cameraLight.LightAddr, newVal))
                {
                    _currentLight = newVal;
                    // 更新按钮显示

                    var gainButton = DynamicCommands.First(c => c.Name != null && c.Name.Contains("光强"));
                    gainButton.Name = $"光强: {_currentLight} ";
                    Growl.Success("设置成功");
                }
                else
                {
                    Growl.Warning("设置失败");
                }
            }
            else
            {
                Growl.Warning("光源为空");
            }
        }
        #endregion

        #region 处理图像
        //private void OnPointDealImage()
        //{
        //    // 窗口
        //    var window = _containerProvider.Resolve<PointMeasureView>();
        //    // 视图模型
        //    var viewModel = _containerProvider.Resolve<PointMeasureViewModel>();
        //    //设置数据上下文
        //    window.DataContext = viewModel;

        //    if (CurrentFrame != null)
        //    {
        //        _eventAggregator.GetEvent<PointMeasureEvent>().Publish(CurrentFrame);
        //        window.Show();
        //    }
        //    else
        //    {
        //        Growl.Error("当前图像为空");
        //    }

        //}
        //private void OnDealImage()
        //{

        //    // 窗口
        //    var window = _containerProvider.Resolve<ROIMeasureView>();
        //    // 视图模型
        //    var viewModel = _containerProvider.Resolve<ROIMeasureViewModel>();
        //    //设置数据上下文
        //    window.DataContext = viewModel;

        //    if (CurrentFrame != null)
        //    {
        //        _eventAggregator.GetEvent<DealImageEvent>().Publish(CurrentFrame);
        //        window.Show();
        //    }
        //    else
        //    {
        //        Growl.Error("当前图像为空");
        //    }

        //}

        #endregion

        #endregion


        #region 缩放相关
        // 缩放委托
        public Action ResetZoomAction { get; set; }
        public Action ZoomInAction { get; set; }
        public Action ZoomOutAction { get; set; }
        public Func<BitmapSource> GetCurrentFrameFunc { get; set; }

        // 缩放命令
        public DelegateCommand ZoomInCommand { get; set; }
        public DelegateCommand ZoomOutCommand { get; set; }
        public DelegateCommand ResetZoomCommand { get; set; }

        private void OnZoomIn()
        {
            ZoomInAction?.Invoke();
        }

        private void OnZoomOut()
        {
            ZoomOutAction?.Invoke();
        }

        private void OnResetZoom()
        {
            ResetZoomAction?.Invoke();
        }
        #endregion
    }
}
