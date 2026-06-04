
using AForge.Video;
using AForge.Video.DirectShow;

using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PixelFormat = System.Windows.Media.PixelFormat;


namespace CEPCSYS.Camera.USB
{
    public class USBCameraHardwareAdapter : ICameraHardwareAdapter
    {

        private FilterInfoCollection _videoDevices;
        private VideoCaptureDevice _currentCamera;
        private bool _isConnected;
        private bool _isGrabbing;
        private int _frameCount;
        private const int SkipFrames = 1;

        public event EventHandler<FrameCapturedEventArgs> FrameCaptured;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public USBCameraHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }


        public Task<bool> Connect()
        {

            try
            {

                // 创建视频输入设备集合，FilterCategory.VideoInputDevice 是指定只枚举视频输入设备
                // 这行代码会扫描系统中所有的摄像头、采集卡等视频输入设备
                _videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish($"初始化完成，发现 {_videoDevices.Count} 个视频设备");

            }
            catch (Exception ex)
            {
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish($"初始化失败：{ex.Message}");
                // 错误时也需传入类别创建空集合
                _videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                return Task.FromResult(false);
            }

            try
            {
                if (_videoDevices.Count == 0)
                {

                    //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("无可用视频设备，无法连接");
                    return Task.FromResult(false);
                }

                var targetDevice = _videoDevices.Cast<FilterInfo>()
                    .FirstOrDefault(device => device.Name.Equals(_connectionString, StringComparison.OrdinalIgnoreCase));

                if (targetDevice == null)
                {
                    //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("未找到名称为「{_hardwareModule.ConnectionString}」的相机");
                    return Task.FromResult(false);
                }

                _currentCamera = new VideoCaptureDevice(targetDevice.MonikerString);
                _currentCamera.NewFrame += CurrentCamera_NewFrame;
                _isConnected = true;

                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish($"相机「{_hardwareModule.ConnectionString}」连接成功");
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {

                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish($"连接失败：{ex.Message}");
                _isConnected = false;
                _currentCamera = null;
                return Task.FromResult(false);
            }
        }


        #region 采集、停止采集


        public bool StartGrabbing(float exposure =0, float gain =0)
        {
            if (_currentCamera == null || !_isConnected)
            {
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("未连接相机");
                return false;
            }
            if (_isGrabbing)
            {
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("已在采集状态");
                return true;
            }
            try
            {
                _currentCamera.Start();
                _isGrabbing = true;
                _frameCount = 0;

                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("图像采集已启动");
                return true;
            }
            catch (Exception ex)
            {

                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish($"采集启动失败：{ex.Message}");
                _isGrabbing = false;
                return false;
            }
        }

        public bool StopGrabbing()
        {
            if (!_isGrabbing || _currentCamera == null)
            {

                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("未在采集状态");
                return false;
            }

            try
            {
                _currentCamera.SignalToStop();
                _currentCamera.WaitForStop();
                _isGrabbing = false;

                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("图像采集已停止");
                return true;
            }
            catch (Exception ex)
            {
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish($"采集停止失败：{ex.Message}");
                return false;
            }
        }
        #endregion

        public async Task<bool> Disconnect()
        {
            if (_currentCamera == null)
            {
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("相机已断开连接");
                return true;
            }
            if (!_isGrabbing)
            {
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("相机已断开连接");
                return true;
            }
            if (StopGrabbing())
            {
                _currentCamera.NewFrame -= CurrentCamera_NewFrame;
                //停止采集成功
                //关闭相机
                if (_currentCamera.IsRunning)
                {
                    _currentCamera.Stop();
                }
                _currentCamera = null;
                _isConnected = false;
                _isGrabbing = false;
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("相机已断开连接");
                return true;
            }
            else
            {
                //_eventAggregator.GetEvent<USBCameraStatusChangedEvent>().Publish("相机断开连接失败");
                return false;
            }

        }



        private void CurrentCamera_NewFrame(object sender, NewFrameEventArgs e)
        {
            _frameCount++;
            if (_frameCount % (SkipFrames + 1) != 0) return;
           
            try
            {
                using (var bitmap = (Bitmap)e.Frame.Clone())
                {
                    // 锁定Bitmap获取数据指针
                    var bitmapData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        ImageLockMode.ReadOnly,
                        bitmap. PixelFormat
                    );
                    try
                    {
                        // 转换像素格式
                        PixelFormat pixelFormat; 
                        if (bitmap.PixelFormat == System.Drawing.Imaging.PixelFormat.Format8bppIndexed)
                        {
                            pixelFormat = PixelFormats.Gray8;
                            
                        }
                        else
                        {
                            pixelFormat = PixelFormats.Rgb24;
                           
                        }

                        int bytesPerPixel = pixelFormat.BitsPerPixel / 8;
                        int stride = bitmapData.Stride;
                        int bufferSize = stride * bitmap.Height;

                        // 触发事件 - 传递锁定的指针
                        FrameCaptured ?.Invoke(this, new FrameCapturedEventArgs(
                            _hardwareId,
                            bitmapData.Scan0,  // 这里是指针
                            bitmap.Width,
                            bitmap.Height,
                            pixelFormat,
                            stride,
                            bufferSize,
                            DateTime.UtcNow.Ticks
                        ));
                    }
                    finally
                    {
                        bitmap.UnlockBits(bitmapData);
                    }
                    //wpfBitmap = cloneFrame.ToWpfBitmapSource();
                    //wpfBitmap.Freeze();
                    //// 根据相机名称发布不同的事件


                    //wpfBitmap = null;
                }
            }
            catch (Exception ex)
            {


                _logger?.Error($"NewFrame异常: {ex.Message}");


            }



        }

        public void Dispose()
        {
            Disconnect();
        }

        public bool StartRecording()
        {
            throw new NotImplementedException();
        }

        public bool StopRecording()
        {
            throw new NotImplementedException();
        }

        public bool SetGain(float gain)
        {
            throw new NotImplementedException();
        }

        public bool SetExposure(float exposure)
        {
            throw new NotImplementedException();
        }
    }
}
