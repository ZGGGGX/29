
using CEPCSYS.Camera.Hikvision;
using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using MvCamCtrl.NET;
using OpenCvSharp;

using System.ComponentModel;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Media;
using PixelFormat = System.Windows.Media.PixelFormat;



namespace CEPCSYS.Camera.Hkivison
{
    [HardwareAdapter("Camera_HK")]
    public class HKCameraHardwareAdapter : ICameraHardwareAdapter, IROICapable,INotifyPropertyChanged
    {
        #region 异常消息类型
        /// <summary>
        /// 设备断开连接
        /// </summary>
        public const Int32 MV_EXCEPTION_DEV_DISCONNECT = 0x00008001;

        /// <summary>
        /// SDK与驱动版本不匹配
        /// </summary>
        public const Int32 MV_EXCEPTION_VERSION_CHECK = 0x00008002;
        #endregion
        #region 属性变化通知
        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged(string name)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }
        #endregion

        #region 字段

        PixelFormat pixelFormats12;
        /// <summary>
        /// 枚举到的相机列表
        /// </summary>
        private MyCamera.MV_CC_DEVICE_INFO_LIST m_pDeviceList = new MyCamera.MV_CC_DEVICE_INFO_LIST();

        /// <summary>
        /// 相机操作句柄
        /// </summary>
        private CameraOperator m_pOperator;// = new CameraOperator();

        /// <summary>
        /// 一帧图像获取完毕(采集到一帧图像)
        /// </summary>
        private bool frameDone = false;

        /// <summary>
        /// 触发源(-1表示工作在连续模式，无需触发源; 0表示工作在软触发模式; 1表示硬触发)
        /// </summary>
        private int triggerSource = -1;

        /// <summary>
        /// 采图超时时间
        /// </summary>
        private int timeOut = 500;   //ms 
        #endregion
        #region 属性
        /// <summary>
        /// 相机名称(作为查询的标识，只能在XML中手动修改)
        /// </summary>
        public string _camNameStr;
        public string CamNameStr
        {
            get { return _camNameStr; }
            set
            {
                if (_camNameStr != value)
                {
                    _camNameStr = value;
                    OnPropertyChanged("CamNameStr");
                }
            }
        }

        /// <summary>
        /// 相机序列号
        /// </summary>
        public string _camSerialStr;
        public string CamSerialStr
        {
            get { return _camSerialStr; }
            set
            {
                if (_camSerialStr != value)
                {
                    _camSerialStr = value;
                    OnPropertyChanged("CamSerialStr");
                }
            }
        }

        /// <summary>
        /// 相机显示名称
        /// </summary>
        public string _camDisplayNameStr;
        public string CamDisplayNameStr
        {
            get { return _camDisplayNameStr; }
            set
            {
                if (_camDisplayNameStr != value)
                {
                    _camDisplayNameStr = value;
                    OnPropertyChanged("CamDisplayNameStr");
                }
            }
        }

        /// <summary>
        /// 相机曝光
        /// </summary>
        public float _camExposureF;
        public float CamExposureF
        {
            get { return _camExposureF; }
            set
            {
                if (_camExposureF != value)
                {
                    _camExposureF = value;
                    OnPropertyChanged("CamExposureF");
                }
            }
        }

        /// <summary>
        /// 相机曝光默认值
        /// </summary>
        public float _camExposureDefaultF;
        public float CamExposureDefaultF
        {
            get { return _camExposureDefaultF; }
            set
            {
                if (_camExposureDefaultF != value)
                {
                    _camExposureDefaultF = value;
                    OnPropertyChanged("CamExposureDefaultF");
                }
            }
        }

        /// <summary>
        /// 相机增益
        /// </summary>
        public float _camGainF;
        public float CamGainF
        {
            get { return _camGainF; }
            set
            {
                if (_camGainF != value)
                {
                    _camGainF = value;
                    OnPropertyChanged("CamGainF");
                }
            }
        }

        /// <summary>
        /// 相机增益默认值
        /// </summary>
        public float _camGainDefaultF;
        public float CamGainDefaultF
        {
            get { return _camGainDefaultF; }
            set
            {
                if (_camGainDefaultF != value)
                {
                    _camGainDefaultF = value;
                    OnPropertyChanged("CamGainDefaultF");
                }
            }
        }

        /// <summary>
        /// 相机打开成功或者失败
        /// </summary>
        private bool m_camOpenSuccess = false;
        public bool CamOpenSuccess
        {
            get { return m_camOpenSuccess; }
            set
            {
                //if (m_camOpenSuccess != value)
                //{
                m_camOpenSuccess = value;
                OnPropertyChanged("CamOpenSuccess");
                //}
            }
        }

        /// <summary>
        /// 采集状态(标志是否进入连续采集状态)
        /// </summary>
        private bool m_bGrabbing = false;
        public bool CamGrabState
        {
            get { return m_bGrabbing; }
            set
            {
                if (m_bGrabbing != value)
                {
                    m_bGrabbing = value;
                    OnPropertyChanged("CamGrabState");
                }
            }
        }
        #endregion

        #region 委托
        /// <summary>
        /// 相机回调函数
        /// </summary>
        MyCamera.cbOutputdelegate ImageCallback;
        MyCamera.cbExceptiondelegate ExceptionCallBack;


        #endregion
        public event EventHandler<FrameCapturedEventArgs> FrameCaptured;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public HKCameraHardwareAdapter(string HardwareId,string ConnectionString,IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }
      

        #region 录像功能

        #region 属性

        // 添加这些字段

        private bool _isRecording = false;

        // 添加这些属性
        public bool IsRecording
        {
            get => _isRecording;
            private set
            {
                if (_isRecording != value)
                {
                    _isRecording= value;
                    OnPropertyChanged(nameof(IsRecording));
                }
            }
        }
        #endregion
        public bool StartRecording()
        {
            try
            {
                if (IsRecording)
                {
                   
                    return false;
                }

                if (!CamOpenSuccess || !m_bGrabbing)
                {
                   
                    return false;
                }
                string directoryPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recordings");
                if (!Directory.Exists(directoryPath)) { 
                    Directory.CreateDirectory(directoryPath);
                }
                string filePath = Path.Combine(directoryPath,$"Recording_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.avi");
                int isSuccess = m_pOperator.StartRecord(filePath);
                if (isSuccess == 0) {

                    IsRecording = true;

                   
                    return true;
                }
                return  false;
              
               
            }
            catch (Exception ex)
            {
               
                return false;
            }
        }

        public bool StopRecording()
        {
            if (m_pOperator.StopRecord() == 0)
            {
                IsRecording = false;
                return true;
            }
            else
            {
                return false ;
            }
        }


        #endregion

        
        public async Task<bool> Connect()
        {
            m_pOperator = new CameraOperator();
            CamSerialStr = _connectionString;

            Init();

            if (CamOpenSuccess)
            {
            
                return true;
            }
            else
            {
               
                return false;
            }
        }
        public async Task<bool> Disconnect()
        {
            Close();
            return !CamOpenSuccess;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
            // 实际释放资源（如关闭所有相机）
        }

        #region 资源管理---Init()  Close()
        /// <summary>
        /// 初始化相机
        /// </summary>
        /// <returns></returns>
        public bool Init()
        {
            if (CamOpenSuccess)
            {
                return true;
            }
            int nRet;

            // 设置相机打开标志
            CamOpenSuccess = false;

            // 枚举可用设备
            DeviceListAcq();
            if (m_pDeviceList.nDeviceNum <= 0)
                return false;

            // 判断相机标识是否为空
            if (CamSerialStr == "")
                return false;

            // 在窗体列表中显示设备名
            for (int i = 0; i < m_pDeviceList.nDeviceNum; i++)
            {
                MyCamera.MV_CC_DEVICE_INFO device =
                    (MyCamera.MV_CC_DEVICE_INFO)
                    Marshal.PtrToStructure(m_pDeviceList.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO));
                //1、如果是网口相机
                if (device.nTLayerType == MyCamera.MV_GIGE_DEVICE)
                {
                    // 获取指定数组中指定索引处的元素的地址。
                    IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stGigEInfo, 0);

                    //// 将数据从非托管内存块封送到新分配的指定类型的托管对象。
                    MyCamera.MV_GIGE_DEVICE_INFO gigeInfo =
                        (MyCamera.MV_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_GIGE_DEVICE_INFO));
                    // 转换GigE设备专用信息结构体
                    //MyCamera.MV_GIGE_DEVICE_INFO_EX gigeInfo = (MyCamera.MV_GIGE_DEVICE_INFO_EX)
                    //    MyCamera.ByteToStruct(device.SpecialInfo.stGigEInfo, typeof(MyCamera.MV_GIGE_DEVICE_INFO_EX));

                    if (gigeInfo.chSerialNumber.Contains(CamSerialStr))
                    {
                        Thread.Sleep(500);

                        //打开设备
                        nRet = m_pOperator.Open(ref device);
                        if (MyCamera.MV_OK != nRet)
                        {
                         
                        }

                        //////注册相机异常回调函数
                        //ExceptionCallBack = new MyCamera.cbExceptiondelegate(CameraExceptionHandle);
                        //nRet = m_pOperator.RegisterExceptionCallBack(ExceptionCallBack, IntPtr.Zero);
                        //if (CameraOperator.CO_OK != nRet)
                        //{
                        //    return false;
                        //}
                        //打开并连接成功
                        //设置采集连续模式
                        SetAcquisitionMode(2);          // 工作在持续模式
                                                        //SetTriggerMode(0);            // 关闭触发

                        //注册采集回调函数
                        ImageCallback = new MyCamera.cbOutputdelegate(StreamGrabber_ImageGrabbed);
                        nRet = m_pOperator.RegisterImageCallBack(ImageCallback, IntPtr.Zero);
                         if (CameraOperator.CO_OK != nRet)
                        {
                           
                            return false;
                        }



                        CamOpenSuccess = true;
                        //心跳超时 释放相机
                        m_pOperator.SetIntValue("GevHeartbeatTimeout", 500);
                        break;
                    }
                }//2、如果是USB相机
                else if (device.nTLayerType == MyCamera.MV_USB_DEVICE)
                {
                    // 获取指定数组中指定索引处的元素的地址。
                    IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stUsb3VInfo, 0);

                    //// 将数据从非托管内存块封送到新分配的指定类型的托管对象。
                    MyCamera.MV_USB3_DEVICE_INFO usbInfo =
                        (MyCamera.MV_USB3_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_USB3_DEVICE_INFO));

                    // 转换USB3.0设备专用信息结构体
                    //MyCamera.MV_USB3_DEVICE_INFO_EX usbInfo = (MyCamera.MV_USB3_DEVICE_INFO_EX)
                    //MyCamera.ByteToStruct(device.SpecialInfo.stUsb3VInfo, typeof(MyCamera.MV_USB3_DEVICE_INFO_EX));
                    if (usbInfo.chSerialNumber.Contains(CamSerialStr))
                    {
                        //Thread.Sleep(500);
                        //打开设备
                        nRet = m_pOperator.Open(ref device);
                        if (MyCamera.MV_OK != nRet)
                        {
                            return false;
                        }
                        ExceptionCallBack = new MyCamera.cbExceptiondelegate(CameraExceptionHandle);
                        nRet = m_pOperator.RegisterExceptionCallBack(ExceptionCallBack, IntPtr.Zero);
                        if (CameraOperator.CO_OK != nRet)
                        {
                          
                            return false;
                        }

                        //设置采集连续模式
                        SetAcquisitionMode(2);          // 工作在持续模式
                                                        //SetTriggerMode(0);              // 关闭触发

                        //注册回调函数

                        ImageCallback = new MyCamera.cbOutputdelegate(StreamGrabber_ImageGrabbed);
                        nRet = m_pOperator.RegisterImageCallBack(ImageCallback, IntPtr.Zero);
                        if (CameraOperator.CO_OK != nRet)
                        {
                            return false;
                        }


                        // 设置相机打开标志
                        CamOpenSuccess = true;
                        ////心跳超时 释放相机
                        m_pOperator.SetIntValue("GevHeartbeatTimeout", 500);
                        break;
                    }
                }

            }
            // 开始采集
            //nRet = m_pOperator.StartGrabbing();
            //if (MyCamera.MV_OK != nRet)
            //{
            //    return false;
            //}

            // 3. 设置其他重连相关参数
            SetReconnectionParameters();
            return true;

        }
        private void SetReconnectionParameters()
        {
            try
            {
                // 设置重连尝试次数（如果SDK支持）
                m_pOperator.SetIntValue("ReconnectTryCount", 5);

                // 设置重连间隔（如果SDK支持）
                m_pOperator.SetIntValue("ReconnectInterval", 1000); // 5秒

                // 启用自动重连功能
                m_pOperator.SetBoolValue("AutoReconnect", true);

            }
            catch (Exception ex)
            {
                // 某些参数可能不被所有相机支持，忽略错误
                Console.WriteLine($"设置重连参数警告: {ex.Message}");
            }
        }
        /// <summary>
        /// 关闭相机
        /// </summary>
        public void Close()
        {
            // 停止采集
            int nRet = m_pOperator.StopGrabbing();
            if (nRet != CameraOperator.CO_OK)
            {
            }

            //标志位设为false
            //m_bGrabbing = false;

            //关闭设备
            m_pOperator.Close();

            // 设置相机打开标志
            CamOpenSuccess = false;
           
        }
        #endregion
        #region 采集
        public bool StartGrabbing(float exposure, float gain)
         {
            // 开始采集
            var nRet = m_pOperator.StartGrabbing();
            if (MyCamera.MV_OK != nRet)
            {
                m_pOperator.Close();
                m_pOperator = null;
                CamOpenSuccess = false;
              
                return false;
            }
            m_bGrabbing = true;
            SetExposure(exposure);
            SetGain(gain);
            return true;
        }

        public bool StopGrabbing()
        {
          
            int ret = m_pOperator.StopGrabbing();
            if (ret != MyCamera.MV_OK)
            {
                m_pOperator.Close();
                m_pOperator = null;
                CamOpenSuccess = false;
                
                return false;
            }
            m_bGrabbing = false;
            return true;
        }
        #endregion
        #region 相机--采集模式，触发模式等
        /// <summary>
        /// 设置相机的采集模式(0表示单帧模式，1表示多帧模式，2表示持续采集模式)
        /// MyCamera.MV_CAM_ACQUISITION_MODE.MV_ACQ_MODE_CONTINUOUS
        /// </summary>
        /// <param name="multiOrSingle"></param>
        public bool SetAcquisitionMode(int acquisitionMode)
        {
            try
            {
                int nRet = m_pOperator.SetEnumValue("AcquisitionMode", (uint)acquisitionMode);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 设置相机的触发模式(0表示关闭触发，1表示打开触发)
        /// (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_OFF
        /// </summary>
        /// <param name="multiOrSingle"></param>
        public bool SetTriggerMode(int triggerMode)
        {
            try
            {
                int nRet = m_pOperator.SetEnumValue("TriggerMode", (uint)triggerMode);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
                if (triggerMode == 0)
                    triggerSource = -1;
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 设置相机的触发源(0表示软触发，1表示硬触发)
        /// </summary>
        /// <param name="softOrHard"></param>
        public bool SetTriggerSource(int softOrHard)
        {
            //触发源选择:0 - Line0;
            //           1 - Line1;
            //           2 - Line2;
            //           3 - Line3;
            //           4 - Counter;
            //           7 - Software;
            try
            {
                int nRet = 0;
                if (softOrHard == 0)
                {
                    nRet = m_pOperator.SetEnumValue("TriggerSource", 7);
                }
                else
                {
                    nRet = m_pOperator.SetEnumValue("TriggerSource", 0);
                }
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
                triggerSource = softOrHard;
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 软触发一次
        /// </summary>
        public bool SoftTriggerOnce()
        {
            //如果相机的链接是异步的，会导致采集一会之后软件连接相机掉线吗？
            try
            {
                int nRet = m_pOperator.CommandExecute("TriggerSoftware");
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
        #endregion
        
        #region 增益、曝光、帧率
        /// <summary>
        /// 设置相机增益
        /// </summary>
        /// <param name="gain"></param>
        /// <returns></returns>
        public bool SetGain(float gain)
        {
            try
            {
                m_pOperator.SetEnumValue("GainAuto", 0);
                int nRet = m_pOperator.SetFloatValue("Gain", gain);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 获取相机增益
        /// </summary>
        /// <param name="gain"></param>
        /// <returns></returns>
        public bool GetGain(ref float gain)
        {
            try
            {
                int nRet = m_pOperator.GetFloatValue("Gain", ref gain);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
        /// <summary>
        /// 设置相机曝光时间
        /// </summary>
        /// <param name="exposure"></param>
        /// <returns></returns>
        public bool SetExposure(float exposure)
        {
            try
            {
                m_pOperator.SetEnumValue("ExposureAuto", 0);
                int nRet = m_pOperator.SetFloatValue("ExposureTime", exposure);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        } 
        
        /// <summary>
          /// 获取相机曝光时间
          /// </summary>
          /// <param name="exposure"></param>
          /// <returns></returns>
        public bool GetExposure(ref float exposure)
        {
            try
            {
                int nRet = m_pOperator.GetFloatValue("ExposureTime", ref exposure);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
        /// <summary>
        /// 设置相机的帧率
        /// </summary>
        /// <param name="rate"></param>
        public bool SetFrameRate(float rate)
        {
            try
            {
                int nRet = m_pOperator.SetFloatValue("AcquisitionFrameRate", rate);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 获取相机的帧率
        /// </summary>
        /// <param name="rate"></param>
        public bool GetFrameRate(ref float rate)
        {
            try
            {
                int nRet = m_pOperator.GetFloatValue("AcquisitionFrameRate", ref rate);
                if (nRet != CameraOperator.CO_OK)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }
        #endregion
        #region 采集回调函数
        /// <summary>
        /// 相机回调函数-----直接从IntPtr创建BitmapSource，零内存拷贝
        /// </summary>
        /// <param name="pData">指针，指向存放图像数据的内存块的起始地址。 回调函数中处理--
        /// 把数据拷贝到自己的地方（ 一个 byte[] 数组或 Bitmap 对象）进行处理</param>
        /// <param name="pFrameInfo">结构体，包含了这张图片的元数据：宽、高、图片数据总长度（字节数）、像素格式、时间戳 </param>
        /// <param name="pUser">“用户参数”，注册回调函数时传进来的一个值。 eg:传窗体的this，可在回调函数中操作控件来显示图片
        /// eg:多个相机，访问某个特定对象  传参指针---修改原始值，带回去</param>

       
        private void StreamGrabber_ImageGrabbed(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO pFrameInfo, IntPtr pUser)
        {

            try
            {
                // 确定像素格式
                PixelFormat pixelFormat;
                if (pFrameInfo.enPixelType == MyCamera.MvGvspPixelType.PixelType_Gvsp_Mono8)
                {
                    pixelFormat = PixelFormats.Gray8;
                    pixelFormats12 = PixelFormats.Gray8;
                }
                else
                {
                    pixelFormat = PixelFormats.Rgb24;
                    pixelFormats12 = PixelFormats.Rgb24;
                }

                //// 每行字节数
                int bytesPerPixel = pixelFormat.BitsPerPixel / 8;
                int stride = pFrameInfo.nWidth * bytesPerPixel;

                int bufferSize = (int)pFrameInfo.nFrameLen;


                FrameCaptured?.Invoke(this, new FrameCapturedEventArgs
                (
                                    _hardwareId, 
                                    pData, 
                                    (int)pFrameInfo.nWidth,
                                    (int)pFrameInfo.nHeight,
                                    pixelFormat,
                                    stride,
                                    bufferSize,
                                    DateTime.UtcNow.Ticks
                                ));
                


               
                if (IsRecording)
                {
                    //正在录像，添加当前帧
                    //创建帧输出结构 输入帧到录像流
                   
                    m_pOperator.InputOneFrame(pData, ref pFrameInfo);
                }
               
            }
            catch (Exception ex)
            {
                
                // 不要直接throw，避免影响SDK的回调机制
            }
        }
       
     
        #endregion
        #region 异常回调函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nMsgType">异常消息类型，通常包含连接断开、重连成功等状态码</param>
        /// <param name="pUser">用户自定义参数</param>
        public void CameraExceptionHandle(uint nMsgType, IntPtr pUser)
        {
            // 关闭设备 ,释放句柄和其他资源
            
            m_pOperator.Close();
            m_pOperator = null;
            CamOpenSuccess = false;
         

            try
            {
                switch (nMsgType)
                {
                    case MV_EXCEPTION_DEV_DISCONNECT: //  设备断开 8001
                       
                        HandleDeviceDisconnected();
                        break;

                    case MV_EXCEPTION_VERSION_CHECK: //  SDK与驱动版本不匹配 8002
                       
                        break;
                    default:
                      

                        break;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private async void HandleDeviceDisconnected()
        {
            int flags = 0;
            while (flags < 3)
            {
                // SDK检测到设备断开，会自动开始重连
                // 我们只需要更新UI状态，不需要手动重连
                //_logger.Info($"{_hardwareModule.Name}断开连接，正在尝试重连");
                ////_hardwareModule.IsConnected= false;
                //_eventAggregator.GetEvent<HardwareDisConnectEvent>().Publish(_hardwareModule);
                //CamOpenSuccess = false;
                bool res = await Connect();
                if (res)
                {//3、向Monitor界面发布硬件状态更新事件  红/绿
                   
                    //重连上了
                    if (StartGrabbing(800, 15))
                    {
                       
                    }
                    else
                    {
                        
                    }
                    return;
                }
                else
                {
                    m_pOperator = null;
                    flags++;
                }
            }

           
            return;
        }
        #endregion

       
        #region 私有方法(相机列表枚举)
        /// <summary>
        /// 相机列表获取
        /// </summary>
        private void DeviceListAcq()
        {

            // 第一步：先清理之前的SDK资源（避免残留）
           
            //初始化SDK
            int ret1 = MyCamera.MV_CC_Initialize_NET();

            if (ret1 != MyCamera.MV_OK)
            {
                
                Console.WriteLine($"SDK初始化失败，错误码: 0x{ret1:X8}");
            }
            // 创建设备列表
            System.GC.Collect();

            // 枚举可连接设备
            int nRet = CameraOperator.EnumDevices(MyCamera.MV_GIGE_DEVICE | MyCamera.MV_USB_DEVICE, ref m_pDeviceList);
            if (0 != nRet)
            {
                return;
            }

            //// 在窗体列表中显示设备名
            //for (int i = 0; i < m_pDeviceList.nDeviceNum; i++)
            //{
            //    MyCamera.MV_CC_DEVICE_INFO device = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_pDeviceList.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO));
            //    if (device.nTLayerType == MyCamera.MV_GIGE_DEVICE)
            //    {
            //        // 获取指定数组中指定索引处的元素的地址。
            //        IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stGigEInfo, 0);
            //        // 将数据从非托管内存块封送到新分配的指定类型的托管对象。
            //        MyCamera.MV_GIGE_DEVICE_INFO gigeInfo = (MyCamera.MV_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_GIGE_DEVICE_INFO));
            //    }
            //    else if (device.nTLayerType == MyCamera.MV_USB_DEVICE)
            //    {
            //        // 获取指定数组中指定索引处的元素的地址。
            //        IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stUsb3VInfo, 0);
            //        // 将数据从非托管内存块封送到新分配的指定类型的托管对象。
            //        MyCamera.MV_USB3_DEVICE_INFO usbInfo = (MyCamera.MV_USB3_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_USB3_DEVICE_INFO));
            //    }
            //}
        }

        public Task<bool> SetRoi()
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
