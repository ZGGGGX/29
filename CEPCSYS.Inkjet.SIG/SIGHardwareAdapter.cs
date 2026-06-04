
using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.SIG;
using CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;
using System.Management;
using System.Windows.Threading;

namespace CEPCSYS.Inkjet.SIG
{
    [HardwareAdapter("Inkjet_SIG")]
    public class SIGHardwareAdapter : IInkjetHardwareAdapter
    {


        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public SIGHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
            trapezoid = new TrapezoidWave();
            waveCmd = new List<byte[]>();
            keyPoint = new TrapKeyPoint();
            m_job = new WaveJob();
            writeEvent = new AutoResetEvent(false);
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(500);
            _timer.Tick += _timer_Tick;
            _timer.Start();
        }



        #region 字段


        TrapezoidWave trapezoid = null;
        List<byte[]> waveCmd = null;
        TrapKeyPoint keyPoint = null;
        private Object manualLock = new Object();
        #endregion
        #region
        private int resendError;
        private bool connected = false;

        SerialPort serial = null;
        string port = "COM1";
        private int baudRate = 9600;
        private Parity parity = Parity.None;
        public StopBits stopbits = StopBits.One;
        private int databits = 8;
        private int comErrorsReceived;

        private Thread writeThread = null;

        private CancellationTokenSource taskCancel = new CancellationTokenSource();
        LinkedList<WaveCode> injectCommands = new LinkedList<WaveCode>();

        WaveJob m_job = null;
        private AutoResetEvent writeEvent;
        private object history = new Object();
        private long lastCommandSend;
        private int currentIndex;
        private long lastReceived;
        public static bool IsSendMode = false;
        public static bool IsReceivedMode = false;
        #endregion
        #region 定时


        private DispatcherTimer _timer;
        private void _timer_Tick(object? sender, EventArgs e)
        {
            if (IsSendMode)
            {
                
                
                if (IsReceivedMode)
                {
                    //扔事件--
                    IsSendMode = false;
                    IsReceivedMode = false;
                    _logger.Info("喷墨-SIG", "喷墨盒连接成功");
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, true));

                }
                else
                {
                    //扔事件
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                        //serial.Close();
                    
                }

            }
            
        }
        #endregion

        #region 连接/断开
        public async Task<bool> Connect()
        {
            port = _connectionString;

            resendError = 0;
            if (connected) return true;
            try
            {

                serial = new ProtectedSerialPort();
                serial.PortName = port;
                serial.BaudRate = baudRate;
                serial.Parity = parity;
                serial.DataBits = databits;
                serial.StopBits = stopbits;

                serial.DataReceived += DataReceived;
                serial.ErrorReceived += ErrorReceive; 

                serial.Open();
                connected = true;



                if (writeThread == null)
                {
                    writeThread = new Thread(new ThreadStart(this.WriteLoop));
                    writeThread.Start();
                }
                bool res =ModeChanged(ModeType.NORMAL);
                if (res)
                {
                   
                    return true;
                }
                else
                {
                    connected = false;
                    serial.Close();
                    serial.Dispose();
                    return false;
                }
                //connected = true;



                //if (writeThread == null)
                //{
                //    writeThread = new Thread(new ThreadStart(this.WriteLoop));
                //    writeThread.Start();
                //}


                //Thread.Sleep(1000);


                //ModeChanged(ModeType.NORMAL);


                //_logger.Info("喷墨-SIG", "喷墨盒连接成功");

                //return true;
            }
            catch (IOException ex)
            {
                if (writeThread != null)
                {
                    writeThread.Abort();
                    writeThread = null;
                }

                if (serial != null)
                {

                    serial.DataReceived -= DataReceived;
                    serial.ErrorReceived -= ErrorReceive;
                }
                serial = null;
                connected = false;
                _logger.Error("喷墨-SIG", ex);


                //Disconnect();
                ExMsg?.Invoke(this, new ExMsgEventArgs("喷墨-SIG", ex.Message));
                ;
                return false;
            }
            catch (System.UnauthorizedAccessException ex)
            {
                if (writeThread != null)
                {
                    writeThread.Abort();
                    writeThread = null;
                }

                if (serial != null)
                {
                    serial.DataReceived -= DataReceived;
                    serial.ErrorReceived -= ErrorReceive;
                }
                serial = null;
                connected = false;
                _logger.Error("喷墨-SIG", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("喷墨-SIG", ex.Message));
                //Disconnect();
                return false;
            }
        }

        public async Task<bool> Disconnect()
        {
            if (serial == null) { return true; }

            serial.DataReceived -= DataReceived;
            serial.ErrorReceived -= ErrorReceive;

            connected = false;
            if (writeThread != null)
            {
                writeThread.Join();
                writeThread = null;
            }

            Thread.Sleep(1000);

            try
            {
                if (serial != null)
                {
                    serial.Close();
                    serial.Dispose();
                    _logger.Info("喷墨-SIG", "喷墨盒断开连接成功");
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.Error("喷墨-SIG", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("喷墨-SIG", ex.Message));
            }
            serial = null;
            comErrorsReceived = 0;
            return true;
        }

        #region 连接、断开相关函数


        private void WriteLoop()
        {
            bool abort = false;
            do
            {
                try
                {
                    while (true)
                    {
                        writeEvent.WaitOne(2);
                        while (TrySendCMD())
                        {
                        }
                    }
                }
                catch (ThreadAbortException ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("喷墨-SIG", ex.Message));
                    abort = true;
                }
                catch (Exception ex)
                {
                    //Console.WriteLine(ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("喷墨-SIG", ex.Message));
                }
            } while (abort == false);
        }

        private bool TrySendCMD()
        {
            WaveCode historygc = null;
            bool lineInc = false;

            byte[] cmd = null;
            try
            {
                lock (manualLock)
                {
                    if (serial == null)
                    {
                        //LDebug.Out("串口为空");
                        return false;
                    }
                    if (!serial.IsOpen) // 
                    {
                        Disconnect();
                        return false;
                    }
                    WaveCode gc = null;
                    try
                    {

                        // 3-- check for manual commands
                        if (injectCommands.Count > 0 && m_job.JobFinished)
                        {
                            lock (history)
                            {
                                gc = injectCommands.First.Value;
                                cmd = gc.Cmdtext;
                                injectCommands.RemoveFirst();
                            }

                            serial.Write(cmd, 0, gc.SendByteNum());

                            //LDebug.Out("发送手动命令" + gc.toString());
                            lastCommandSend = DateTime.Now.Ticks;
                            historygc = gc;
                            return true;
                        }
                        // 4-- do we have a printing job?
                        if (m_job.dataReady)
                        {
                            lock (history)
                            {
                                gc = m_job.PeekData();
                                currentIndex = gc.GetIndex();
                                lineInc = true;
                                cmd = gc.Cmdtext;
                                historygc = gc;
                                m_job.PopData();
                            }
                            //LDebug.Out("发送手动命令" + gc.toString());
                            //**************************************************************
                            serial.Write(cmd, 0, gc.SendByteNum());
                            lastCommandSend = DateTime.Now.Ticks;
                            return true;
                        }
                    }
                    catch (InvalidOperationException ex)
                    {
                        ExMsg?.Invoke(this, new ExMsgEventArgs("喷墨-SIG", ex.Message));
                        //LDebug.Out("L_ERROR_SENDING_DATA:" + ex); // "Error sending data:" + ex;
                    }
                }
            }
            finally
            {


            }
            return false;
        }



        /// <summary>
        /// ErrorReceive
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ErrorReceive(object sender, SerialErrorReceivedEventArgs e)
        {
            comErrorsReceived++;
            //con.log(Trans.T("L_SERIAL_COM_ERROR") + e.ToString(), false, 2); // "Serial com error:"
            if (comErrorsReceived == 10)
                CloseSIG();
        }

        /// <summary>
        /// CloseSIG
        /// </summary>
        /// <param name="force"></param>
        /// <returns></returns>
        public async Task<bool> CloseSIG()
        {
            bool ret = await Disconnect();
            if (ret)
            {
                try
                {
                    // 通知串口关闭了
                    // FireConnectionChange(Trans.T("L_DISCONNECTED"));
                }
                catch { } // Closing the app can cause an exception, if event comes after Main handle is destroyed
                          //复位当前状态
                          //firePrinterAction(Trans.T("L_IDLE"));
            }
            return ret;
        }
        public Tuple<List<string>, bool> FindPorts()
        {
            List<string> comlist = new List<string>();
            using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("select * from Win32_PnPEntity where Name like '%(COM%'"))
            {
                var hardInfos = searcher.Get();

                foreach (var hardInfo in hardInfos)
                {
                    if (hardInfo.Properties["Name"].Value != null)
                    {
                        comlist.Add(hardInfo.Properties["Name"].Value.ToString());
                    }
                }
            }
            return new Tuple<List<string>, bool>(comlist, true);

        }
        /// <summary>
        /// 数据接收
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (serial == null) return;


            int bytes = serial.BytesToRead;

            //do
            //{
            if (serial == null) return;
            if (bytes <= 0) return;
            byte[] buffer = new byte[bytes]; // 声明一个临时数组存储当前来的串口数据
            try
            {
                serial.Read(buffer, 0, bytes); // 读取缓冲数据
            }
            catch (Exception)
            {

                return;
            }
            bool over = AnalyzeResponse(buffer);

            if (over)
            {
                TrySendNextLine();//释放阻塞
            }
            //} while (true);

            // lastReceived = DateTime.Now.Ticks / 10000;

            //TrySendNextLine();

        }

        int i = 0;

        private bool AnalyzeResponse(byte[] res)
        {
            //if (lastGcode == null) return true;
            i++;
            int iNum = res.Count();
            Console.WriteLine(((int)res[0]).ToString() + i.ToString());
            if ((int)res[0] == 200)
            {
                if (IsSendMode)
                {
                    IsReceivedMode = true;
                }

                return true;
            }
            if (iNum < 2) return true;
            return false;
            //con.log(res[0].ToString(), true, 3);
        }

        public void TrySendNextLine()
        {
            writeEvent.Set(); // Reactivate write loop
        }

        #endregion
        #endregion
        #region 喷墨盒模式、启动

        public bool ModeChanged(ModeType mode)
        {
            if (!connected)
            {
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return false;
            }

            byte[] cmdLine;

            cmdLine = new byte[8];
            cmdLine[0] = ProtocolCmdV3.WRDATA;
            cmdLine[1] = ProtocolCmdV3.ADDRMODE;
            cmdLine[2] = ProtocolCmdV3.MODENUM;
            switch (mode)
            {
                case ModeType.NORMAL:
                    cmdLine[3] = ProtocolCmdV3.MNORMAL;
                    break;
                case ModeType.CONTINUE:
                    cmdLine[3] = ProtocolCmdV3.MMCODE;
                    break;
                case ModeType.BRUST:
                    cmdLine[3] = ProtocolCmdV3.MBURST;
                    break;
                case ModeType.TTL:
                    cmdLine[3] = ProtocolCmdV3.MTTL;
                    break;
            }
            //模式命令添加
            bool res = InjectManualCommand(cmdLine);
            if (res)
            {
                IsSendMode = true;
            }

            return res;
        }
        public bool CmdTrigger(ModeType mode, bool state)
        {
            if (!connected)
            {
                //log("单孔未连接", true, 2);
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return false;
            }

            byte[] cmdLine = new byte[8];
            if (true)
            {
                cmdLine[0] = ProtocolCmdV3.WRDATA;
                cmdLine[1] = ProtocolCmdV3.ADDRCMD;
                cmdLine[2] = ProtocolCmdV3.CMDNUM;
                switch (mode)
                {
                    case ModeType.NORMAL:
                        if (state)
                            cmdLine[3] = ProtocolCmdV3.JETSTART;
                        else
                            cmdLine[3] = ProtocolCmdV3.JETSTOP;
                        //log("普通触发命令", false, 3);
                        break;
                    case ModeType.BRUST:
                        if (state)
                            cmdLine[3] = ProtocolCmdV3.BURSTART;
                        else
                            cmdLine[3] = ProtocolCmdV3.BURSTOP;
                        //log("定量触发命令", false, 3);
                        break;
                    case ModeType.PWM:
                        if (state)
                            cmdLine[3] = ProtocolCmdV3.PWMSTART;
                        else
                            cmdLine[3] = ProtocolCmdV3.PWMSTOP;
                        //log("电压触发命令", false, 3);
                        break;
                    case ModeType.LED:
                        if (state)
                            cmdLine[3] = ProtocolCmdV3.LEDSTART;
                        else
                            cmdLine[3] = ProtocolCmdV3.LEDSTOP;
                        //log("电压触发命令", false, 3);
                        break;
                    default:
                        break;
                }
            }
            return InjectManualCommand(cmdLine);
        }
        #endregion


        #region 目前使用的功能


        /// <summary>
        /// 下载波形数据到控制板中
        /// </summary>
        public bool LoadWave(TrapKeyPoint keyPoints)
        {
            keyPoint = keyPoints;
            if (keyPoint == null) { return false; }
            else
            {
                waveCmd.Clear();
                int[] points = new int[]{
                                         keyPoint.RiseTime1,
                                         keyPoint.DwellTimeUp,
                                         keyPoint.DownTime,
                                         keyPoint.DwellTimeDown ,
                                         keyPoint.RiseTime2 ,

                                         keyPoint.IdleV,
                                         keyPoint.UpV,
                                         keyPoint.DownV};
                waveCmd = trapezoid.calculateTrapWaveData(points);
                m_job.Push(waveCmd);
                return true;
            }

        }



        /// <summary>
        /// 设置参数
        /// </summary>
        public bool SetParaments(DataType dataType, int value)
        {
            if (!connected)
            {
                // 发布断开事件---停止监控，删除adapter
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return false;
            }
            Int32 dd = 0;
            byte[] freqCnt = new byte[2];
            byte[] cmdLine = new byte[8];

            cmdLine[0] = ProtocolCmdV3.WRDATA;
            switch (dataType)
            {
                case DataType.FREQUENCY:
                    cmdLine[1] = ProtocolCmdV3.ADDRFREQ;
                    cmdLine[2] = ProtocolCmdV3.FREQNUM;

                    dd = (Int32)Math.Round(1000000 / (double)value);
                    freqCnt = BitConverter.GetBytes(dd);
                    cmdLine[3] = freqCnt[1];
                    cmdLine[4] = freqCnt[0];
                    //log("发送修改频率命令", false, 3);
                    break;
                case DataType.BURST:
                    cmdLine[1] = ProtocolCmdV3.ADDRBRUST;
                    cmdLine[2] = ProtocolCmdV3.BURSTNUM;

                    dd = (Int32)Math.Round((double)value);
                    freqCnt = BitConverter.GetBytes(dd);
                    cmdLine[3] = freqCnt[1];
                    cmdLine[4] = freqCnt[0];
                    //log("发送修改定量命令", false, 3);
                    break;
                case DataType.LEDHIGH:
                    cmdLine[1] = ProtocolCmdV3.ADDRLHIGH;
                    cmdLine[2] = ProtocolCmdV3.LHIGHNUM;

                    dd = (Int32)Math.Round((double)value);
                    freqCnt = BitConverter.GetBytes(dd);
                    cmdLine[3] = freqCnt[1];
                    cmdLine[4] = freqCnt[0];
                    //log("发送修改灯亮命令", false, 3);
                    break;
                case DataType.LEDDELAY:
                    cmdLine[1] = ProtocolCmdV3.ADDRLDELAY;
                    cmdLine[2] = ProtocolCmdV3.LDELAYNUM;

                    dd = (Int32)Math.Round((double)value * 50);
                    freqCnt = BitConverter.GetBytes(dd);
                    cmdLine[3] = freqCnt[1];
                    cmdLine[4] = freqCnt[0];
                    //log("发送修改灯延迟命令", false, 3);
                    break;
                case DataType.PWMHIGH:
                    cmdLine[1] = ProtocolCmdV3.ADDRLDELAY;
                    cmdLine[2] = ProtocolCmdV3.LDELAYNUM;

                    dd = (Int32)Math.Round((double)value * 50);
                    freqCnt = BitConverter.GetBytes(dd);
                    cmdLine[3] = freqCnt[1];
                    cmdLine[4] = freqCnt[0];
                    //log("发送修改灯延迟命令", false, 3);
                    break;
                default:

                    break;
            }
            //模式命令添加
            return InjectManualCommand(cmdLine);
        }




        /// <summary>
        /// 添加命令
        /// </summary>
        /// <param name="txt"></param>
        private bool InjectManualCommand(byte[] txt)
        {
            if (!connected)
            {
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return false;
            }
            if (!m_job.JobFinished) return false;

            WaveCode gc = new WaveCode(txt);
            if (gc.SendByteNum() == 0)
                return false;
            lock (manualLock)
            {
                injectCommands.AddLast(gc);
                return true;
            }

        }


        #endregion

        public bool GetConnectState()
        {
            return connected;
        }

        public bool SoftHeart()
        {
            return connected;
        }

        public string ReadSerialPort()
        {
            throw new NotImplementedException();
        }
        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
