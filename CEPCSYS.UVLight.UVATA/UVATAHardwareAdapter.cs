

using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;
using System.Text;

namespace CEPCSYS.UVLight.UVATA
{
    [HardwareAdapter("UVLight_UVATA")]
    public class UVATAHardwareAdapter : IUVLightHardwareAdapter
    {

        public SerialPort serialPort;

        public object _Lock = new object();
        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public UVATAHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }

        public async Task<bool> Connect()
        {
            if (serialPort == null)
            {
                serialPort = new SerialPort();
            }

            serialPort.PortName = _connectionString;
            serialPort.BaudRate = 9600;
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.Encoding = Encoding.ASCII;
            serialPort.Parity = Parity.None;

            try
            {
                serialPort.Open();

                //读取系统状态，测试是否真正连接
                if (ConnectUV())
                {

                    SetChannelMode(2);

                    _logger.Info("UVLight连接成功");


                    return serialPort.IsOpen;
                }
                else
                {
                    _logger.Info("UVLight连接失败，请检查是否真正连接设备");

                    serialPort.Close();
                    return serialPort.IsOpen;
                }

            }
            catch (Exception ex)
            {
                //_logger.Error("UVLight连接异常,请检查设备");


                _logger.Error(ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                return serialPort.IsOpen;
            }

        }

        public async Task<bool> Disconnect()
        {
            throw new NotImplementedException();
        }
        private bool ConnectUV()
        {

            lock (_Lock)
            {
                try
                {

                    byte[] commandbyte = new byte[10];
                    commandbyte[0] = 0xA5;
                    commandbyte[1] = 0x5A;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x04;
                    commandbyte[4] = 0x01;
                    commandbyte[5] = 0x00;
                    commandbyte[6] = 0xCC;
                    commandbyte[7] = 0x00;
                    commandbyte[8] = 0xCE;
                    commandbyte[9] = 0xEC;


                    if (SendDataWithAck(serialPort, commandbyte))
                    {
                        //发送成功后 读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res[7] == 0x01)
                        {

                            return true;

                        }
                        else
                        {
                            return false;

                        }
                    }
                    else
                    {
                        serialPort.Close();
                        ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                        return false;
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                    return false;
                }
            }
        }


        private bool OpenLight()
        {

            lock (_Lock)
            {
                try
                {

                    byte[] commandbyte = new byte[10];
                    commandbyte[0] = 0xA5;
                    commandbyte[1] = 0x5A;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x04;
                    commandbyte[4] = 0x02;
                    commandbyte[5] = 0x00;
                    commandbyte[6] = 0x01;
                    commandbyte[7] = 0x00;
                    commandbyte[8] = 0xCE;
                    commandbyte[9] = 0xEC;


                    if (SendDataWithAck(serialPort, commandbyte))
                    {
                        //发送成功后 读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res[7] == 0x01)
                        { return true; }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                    return false;
                }
            }
        }

        private bool CloseLight()
        {

            lock (_Lock)
            {
                try
                {

                    byte[] commandbyte = new byte[10];
                    commandbyte[0] = 0xA5;
                    commandbyte[1] = 0x5A;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x04;
                    commandbyte[4] = 0x02;
                    commandbyte[5] = 0x03;
                    commandbyte[6] = 0x00;
                    commandbyte[7] = 0x00;
                    commandbyte[8] = 0xCE;
                    commandbyte[9] = 0xEC;


                    if (SendDataWithAck(serialPort, commandbyte))
                    {
                        //发送成功后 读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res[7] == 0x01)
                        {

                            return true;

                        }
                        else
                        {
                            return false;

                        }
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                    return false;
                }
            }
        }

        #region 设置通道相关
        private static int CurMode { get; set; }
        //设置通道模式
        private bool SetChannelMode(int mode)
        {
            //1 Time  2 Level 3Advance
            lock (_Lock)
            {
                try
                {

                    byte[] commandbyte = new byte[10];
                    commandbyte[0] = 0xA5;
                    commandbyte[1] = 0x5A;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x04;
                    commandbyte[4] = 0x80;
                    commandbyte[5] = 0x00;
                    commandbyte[6] = Convert.ToByte(mode);
                    commandbyte[7] = 0x00;
                    commandbyte[8] = 0xCE;
                    commandbyte[9] = 0xEC;


                    if (SendDataWithAck(serialPort, commandbyte))
                    {
                        //发送成功后 读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res[7] == 0x01)
                        {

                            return true;
                        }
                        else
                        {
                            return false;
                        }

                    }
                    else
                    {
                        serialPort.Close();
                        ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                    return false;
                }
            }
        }


        //设置光强
        public bool SetLightGrade(int channelNum, int lightGrade)
        {

            return SetLightGradeOnLevelMode(0, lightGrade);
            //return SetLightGradeOnTimeMode(0, lightGrade);



        }
        private bool SetLightGradeOnTimeMode(int channel, int grade)
        {
            lock (_Lock)
            {
                try
                {

                    byte[] commandbyte = new byte[10];
                    commandbyte[0] = 0xA5;
                    commandbyte[1] = 0x5A;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x04;
                    commandbyte[4] = 0x81;
                    commandbyte[5] = Convert.ToByte(channel);
                    commandbyte[6] = Convert.ToByte(grade);
                    commandbyte[7] = 0x00;
                    commandbyte[8] = 0xCE;
                    commandbyte[9] = 0xEC;


                    if (SendDataWithAck(serialPort, commandbyte))
                    {
                        //发送成功后 读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res[7] == 0x01)
                        {

                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                    return false;
                }
            }
        }
        private bool SetLightGradeOnLevelMode(int channel, int grade)
        {
            lock (_Lock)
            {
                try
                {

                    byte[] commandbyte = new byte[10];
                    commandbyte[0] = 0xA5;
                    commandbyte[1] = 0x5A;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x04;
                    commandbyte[4] = 0x82;
                    commandbyte[5] = Convert.ToByte(channel);
                    commandbyte[6] = Convert.ToByte(grade);
                    commandbyte[7] = 0x00;
                    commandbyte[8] = 0xCE;
                    commandbyte[9] = 0xEC;


                    if (SendDataWithAck(serialPort, commandbyte))
                    {
                        //发送成功后 读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res[7] == 0x01)
                        {

                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        serialPort.Close();
                        ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                    return false;
                }
            }
        }


        //设置时间
        #endregion
        #region private 发送、读取命令


        public bool SendDataWithAck(SerialPort serialPort, byte[] data, int timeout = 1000)
        {
            try
            {
                if (!serialPort.IsOpen)
                {
                    serialPort.Open();
                }

                // 清空接收缓冲区
                serialPort.DiscardInBuffer();

                // 发送数据
                serialPort.Write(data, 0, data.Length);

                // 等待发送完成
                DateTime start = DateTime.Now;
                while (serialPort.BytesToWrite > 0)
                {
                    if ((DateTime.Now - start).TotalMilliseconds > timeout)
                    {
                        _logger.Error("发送超时");
                        return false;
                    }

                    Thread.Sleep(10);
                }

                // 等待设备响应
                start = DateTime.Now;
                while (serialPort.BytesToRead < 1)
                {
                    if ((DateTime.Now - start).TotalMilliseconds > timeout)
                    {
                        _logger.Error("等待设备响应超时");
                        return false;
                    }
                    Thread.Sleep(10);
                }


                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                return false;
            }
        }






        protected byte[] SerialPortRead(SerialPort serialPort)
        {
            Thread.Sleep(200);
            try
            {
                DateTime start = DateTime.Now;
                int lastBytesCount = serialPort.BytesToRead;

                // 等待数据稳定（数据长度不再变化）
                while ((serialPort.BytesToRead == 0 || lastBytesCount != serialPort.BytesToRead) &&
                       (DateTime.Now - start).TotalMilliseconds <= serialPort.ReadTimeout)
                {
                    lastBytesCount = serialPort.BytesToRead;
                    Thread.Sleep(20); // 使用更短的休眠时间
                }

                if (serialPort.BytesToRead == 0)
                    return Array.Empty<byte>();

                // 读取所有可用数据
                byte[] buffer = new byte[serialPort.BytesToRead];
                int totalBytesRead = 0;

                while (totalBytesRead < buffer.Length)
                {
                    int bytesRead = serialPort.Read(buffer, totalBytesRead, buffer.Length - totalBytesRead);// 目标字节数组   偏移量（已经读取的字节数）  剩余要读取的字节数 
                    if (bytesRead == 0)
                        return Array.Empty<byte>();

                    totalBytesRead += bytesRead;
                }

                return buffer;
            }
            catch (Exception)
            {
                return Array.Empty<byte>();
            }
        }
        #endregion
        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
