
using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Helper;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs.PiezoValveModels;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;
using System.Text;
using System.Text.RegularExpressions;



namespace CEPCSYS.PiezoValve.KPS2000
{
    [HardwareAdapter("PiezoValve_KPS2000")]
    public class KPS2000HardwareAdapter : IPiezoValveHardwareAdapter
    {
        public SerialPort serialPort;


        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public KPS2000HardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }


        public bool IsConnected;
        public object _Lock = new object();
        #region 连接、断开


        public async Task<bool> Connect()
        {
            if (serialPort == null)
            {
                serialPort = new SerialPort();
            }

            serialPort.PortName = _connectionString;
            serialPort.BaudRate = 115200;
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.Encoding = Encoding.ASCII;
            serialPort.Parity = Parity.None;
            try
            {
                serialPort.Open();

                //读取系统状态，测试是否真正连接
                if (SystemStatus())
                {
                    return serialPort.IsOpen;
                }
                else
                {
                    serialPort.Close();
                    return serialPort.IsOpen;
                }

            }
            catch (Exception ex)
            {
                _logger.Error("压电阀-KPS",ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                return serialPort.IsOpen;
            }
           
           
        }

        private bool SystemStatus()
        {

            lock (_Lock)
            {
                try
                {

                    byte[] commandbyte = new byte[6];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x03;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x00;
                    commandbyte[4] = 0x00;
                    commandbyte[5] = 0x02;
                    var s = CRC16.GetCRC16(commandbyte);

                    if (SendDataWithAck(serialPort, s))
                    {
                        //读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res.Length >= 1)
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
                      return false ;
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                    return false;
                }
            }
        }
        public bool TryOpenWithTimeout(SerialPort serialPort, int timeoutMilliseconds)
        {
            try
            {
                var openTask = Task.Run(() => {

                    try
                    {
                        serialPort.Open();
                    }
                    catch (Exception ex)
                    {
                        _logger.Error("压电阀-KPS", ex);
                        ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                    }
                });

                if (openTask.Wait(timeoutMilliseconds))
                {
                    return true; // 成功完成
                }
                else
                {
                    serialPort.Close(); // 关闭连接
                    return false; // 超时
                }
            }
            catch (Exception ex)
            {
                //serialPort.Close();//超时关闭
                _logger.Error("压电阀-KPS", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                return false;
            }

        }

        public async Task<bool> Disconnect()
        {
            if (!serialPort.IsOpen)
                return true;

            try
            {
                serialPort.Close();
                _logger.Info("压电阀-KPS", "KPS2000断开连接成功");
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                return true;
            }
            catch (Exception ex)
            {

                _logger.Error("压电阀-KPS", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                return false;
            }
        }
        #endregion

        #region 下载、查询波形
        public bool LoadWave(PiezoValveParameterModel wave)
        {
            lock (_Lock)
            {
                try
                {
                    
                    byte[] commandbyte = new byte[22];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x10;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x10;
                    commandbyte[4] = 0x00;
                    commandbyte[5] = 0x08;
                    commandbyte[6] = ToByteArray(wave.RisingTime*100).Item1;
                    commandbyte[7] = ToByteArray(wave.RisingTime*100).Item2;
                    commandbyte[8] = ToByteArray(wave.OpenTime*100).Item1;
                    commandbyte[9] = ToByteArray(wave.OpenTime*100).Item2;
                    commandbyte[10] = ToByteArray(wave.FallingTime*100).Item1;
                    commandbyte[11] = ToByteArray(wave.FallingTime * 100).Item2;
                    commandbyte[12] = ToByteArray(wave.DelayTime*10).Item1;
                    commandbyte[13] = ToByteArray(wave.DelayTime*10).Item2;
                    commandbyte[14] = ToByteArray(wave.NeedleLift * 100).Item1;
                    commandbyte[15] = ToByteArray(wave.NeedleLift * 100).Item2;
                    commandbyte[16] = ToByteArray(wave.PulsesNumber).Item1;
                    commandbyte[17] = ToByteArray(wave.PulsesNumber).Item2;
                    //commandbyte[18] = ToByteArray(wave.WorkingMode).Item1;
                    //commandbyte[19] = ToByteArray(wave.WorkingMode).Item2;
                    //commandbyte[20] = ToByteArray(wave.OutputVoltage).Item1;
                    //commandbyte[21] = ToByteArray(wave.OutputVoltage).Item2;

                    var s = CRC16.GetCRC16(commandbyte);
                    return SendDataWithAck(serialPort, s);
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                    return false;
                }
            }
        }

        public Tuple<bool,PiezoValveParameterModel>QueryWave()
        {
            lock (_Lock)
            {
                try
                {
                    
                    byte[] commandbyte = new byte[6];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x03;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x10;
                    commandbyte[4] = 0x00;
                    commandbyte[5] = 0x08;
                    var s = CRC16.GetCRC16(commandbyte);

                    if (SendDataWithAck(serialPort, s))
                    {
                        //读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res.Length >= 1)
                        {
                            
                            var wave= CovertByteArryToWaveModel(res);
                            return new Tuple<bool, PiezoValveParameterModel>(true, wave);
                        }
                        else
                        {

                            return new Tuple<bool, PiezoValveParameterModel>(false, new PiezoValveParameterModel()); 
                        }
                    }
                    else
                    {
                        return new Tuple<bool, PiezoValveParameterModel>(false, new PiezoValveParameterModel());
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                    return new Tuple<bool, PiezoValveParameterModel>(false, new PiezoValveParameterModel());
                }
            }
        }

        private PiezoValveParameterModel CovertByteArryToWaveModel(byte[] bytes)
        {
            lock (_Lock)
            {
                PiezoValveParameterModel pulseModel = new PiezoValveParameterModel();
                pulseModel.RisingTime =    Convert.ToDouble( (bytes[4] * 255 + bytes[5]))/100;
                pulseModel.OpenTime = Convert.ToDouble((bytes[6] * 255 + bytes[7]))/100;
                pulseModel.FallingTime = Convert.ToDouble((bytes[8] * 255 + bytes[9]))/100;
                pulseModel.DelayTime = Convert.ToDouble((bytes[10] * 255 + bytes[11]))/10;
                pulseModel.NeedleLift = Convert.ToDouble((bytes[12] * 255 + bytes[13]) )/ 100;
                pulseModel.PulsesNumber =   (bytes[14] * 255 + bytes[15]);
                //pulseModel.WorkingMode =    (bytes[16] * 255 + bytes[17]);
                //pulseModel.OutputVoltage =  (bytes[18] * 255 + bytes[19]);
                return pulseModel;          
            }
        }
        #endregion

        #region 加热
        //1、设置加热目标值
        public bool SetHeatValue(double value)
        {
            lock (_Lock)
            {
                try
                {
                  
                    byte[] commandbyte = new byte[6];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x06;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x44;
                    commandbyte[4] = ToByteArray(value*10).Item1;
                    commandbyte[5] = ToByteArray(value*10).Item2;

                    var s = CRC16.GetCRC16(commandbyte);
                    return SendDataWithAck(serialPort, s);
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                    return false;
                }
            }
        }
        //2、开启、暂停加热块
        public bool HeatSwitch(bool state)
        {
            lock (_Lock)
            {
                try
                {
                    
                    byte[] commandbyte = new byte[6];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x06;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x6C;
                    commandbyte[4] = 0x00;
                    if (state)
                    {
                        commandbyte[5] = 0x01;
                    }
                    else
                    {
                        commandbyte[5] = 0x00;
                    }
                    var s = CRC16.GetCRC16(commandbyte);

                    return SendDataWithAck(serialPort, s);
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                    return false;  
                }
            }
        }
        public Tuple<object, object> ReadHeatPara()
        {
            lock (_Lock)
            {
                try
                {
                    
                    byte[] commandbyte = new byte[6];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x03;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x44;
                    commandbyte[4] = 0x00;
                    commandbyte[5] = 0x02;
                    var s = CRC16.GetCRC16(commandbyte);
                    if (SendDataWithAck(serialPort, s))
                    {
                        //读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res.Length >= 1)
                        {
                            var s1 = BitConverter.ToInt16(res, 0);
                            var 设定值 =(res[4] * 255 + res[5] * 1)/10;
                            var 实际值 = (res[6] * 255 + res[7] * 1)/10;
                            // 转换为16位有符号整数（自动适配系统字节序）
                            return new Tuple<object, object>(设定值, 实际值);
                        }
                        else
                        {
                            return new Tuple<object, object>(-1, -1);
                        }
                    }
                    else
                    {
                        return new Tuple<object, object>(-1, -1);
                    }

                }
                catch (Exception ex)
                {
                    //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("KPS2000", ex.Message));
                    return new Tuple<object, object>(-1, -1);
                }
            }
        }
        #endregion

        #region 校准
        public bool Calibrat(bool state)
        {
            lock (_Lock)
            {
                try
                {
                    //Result result = new Result();
                    byte[] commandbyte = new byte[8];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x10;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x25;
                    commandbyte[4] = 0x00;
                    commandbyte[5] = 0x01;
                    if (state)
                    {
                        commandbyte[6] = 0xFF;
                    }
                    else
                    {
                        commandbyte[6] = 0x00;
                    }

                    commandbyte[7] = 0x01;
                    var s = CRC16.GetCRC16(commandbyte);
 
                    return SendDataWithAck(serialPort,s);


                }
                catch (Exception ex)
                {
                    //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("KPS2000", ex.Message));
                    return false;
                }
            }
        }
        //获取校准参数
        public  Tuple<bool,object> Calibratenumerber()
        {
            lock (_Lock)
            {
                try
                {
                    
                    byte[] commandbyte = new byte[6];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x03;
                    commandbyte[2] = 0x00;
                    commandbyte[3] = 0x24;
                    commandbyte[4] = 0x00;
                    commandbyte[5] = 0x01;
                    var s = CRC16.GetCRC16(commandbyte);
                    if(SendDataWithAck(serialPort, s))
                    {
                        //读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res.Length >=1)
                        {
                            var s1 = BitConverter.ToInt16(res, 0);
                            int value = res[4] * 255 + res[5] * 1;
                            // 转换为16位有符号整数（自动适配系统字节序）
                            return new Tuple<bool, object>(true, value);
                        }
                        else
                        {
                            return new Tuple<bool, object>(false,0);
                        }
                    }
                    else
                    {
                        return new Tuple<bool, object>(false, -1);
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                    return new Tuple<bool, object>(false, -1);
                }
            }
        }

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
                        _logger.Error("压电阀-KPS", "发送超时");
                        return false;
                    }
                        
                    //Thread.Sleep(10);
                }

                // 等待设备响应ACK (0x06)
                start= DateTime.Now;
                while (serialPort.BytesToRead < 1)
                {
                    if ((DateTime.Now - start).TotalMilliseconds > timeout)
                    {
                        _logger.Error("压电阀-KPS", "等待设备响应超时");
                        return false;
                    }
                    Thread.Sleep(10);
                }

                //int ack = serialPort.ReadByte(); 
                return true; // 返回是否收到ACK
            }
            catch (Exception ex)
            {
                _logger.Error("压电阀-KPS", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));
                return false;
            }
        }

        protected byte[] SerialPortRead(SerialPort serialPort)
        {
            //Thread.Sleep(200);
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

        //protected byte[] SerialPortRead(SerialPort serialPort)
        //{
        //    // 等待数据到达
        //    DateTime start = DateTime.Now;
        //    while (serialPort.BytesToRead == 0 &&
        //           (DateTime.Now - start) <= TimeSpan.FromMilliseconds(serialPort.ReadTimeout))
        //    {
        //        Thread.Sleep(10);
        //    }

        //    // 如果没有数据到达且超时，返回空数组
        //    if (serialPort.BytesToRead == 0)
        //    {
        //        return Array.Empty<byte>();
        //    }

        //    // 读取可用数据
        //    byte[] buffer = new byte[serialPort.BytesToRead];
        //    int totalBytesRead = 0;

        //    while (totalBytesRead < buffer.Length)
        //    {
        //        int bytesRead = serialPort.Read(buffer, totalBytesRead, buffer.Length - totalBytesRead);
        //        if (bytesRead == 0) // 连接可能已断开
        //        {
        //            return Array.Empty<byte>();
        //        }
        //        totalBytesRead += bytesRead;
        //    }

        //    return buffer;
        //}

        #endregion
        #region 数据转化


        private byte[] IntToHexBytes(int num)
        {
            if (num < 1 || num > 9999)
            {
                throw new ArgumentOutOfRangeException("输入的数值不在有效范围内（1 到 9999）");
            }

            byte[] bytes = new byte[2];
            bytes[0] = (byte)(num >> 8);
            bytes[1] = (byte)(num & 0xFF);

            return bytes;
        }

        public Tuple<byte, byte> ToByteArray(double values)
        {
            byte Hi = 0x00, Lo = 0x00;
            byte[] results = new byte[4];
            results = IntToHexBytes(Convert.ToInt16(values));
            if (Convert.ToInt16(values) <= 255)
            {
                Hi = 0x00;
                Lo = results[1];
            }
            else
            {
                Hi = results[0];
                Lo = results[1];
            }
            return new Tuple<byte, byte>(Hi, Lo);
        }

        /// <summary>
        /// 字符串转16进制字节数组 
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] StringToHexByteArray(string hexString)
        {
            hexString = CheakHexString(hexString);
            hexString = hexString.Replace(" ", "");
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }
        /// <summary>
        /// 校验16进制字符串
        /// </summary>
        /// <param name="strBuffHex">16进制字符串</param>
        /// <returns></returns>
        private static string CheakHexString(string strBuffHex)
        {
            strBuffHex = strBuffHex.Trim();     //去除前后空字符
            strBuffHex = strBuffHex.Replace(',', ' ');  //去掉英文逗号
            strBuffHex = strBuffHex.Replace('，', ' '); //去掉中文逗号
            strBuffHex = strBuffHex.Replace("0x", "");  //去掉0x
            strBuffHex = strBuffHex.Replace("0X", "");  //去掉0X
            strBuffHex = Regex.Replace(Regex.Replace(strBuffHex, @"(?i)[^a-f\d\s]+", ""), "\\w{3,}", m => string.Join(" ", Regex.Split(m.Value, @"(?<=\G\w{2})(?!$)").Select(x => x.PadLeft(2, '0')).ToArray())).ToUpper();
            return strBuffHex;
        }

        #endregion


        public string GetErrorMessage()
        {
            lock (_Lock)
            {
                try
                {
                    string command = "01 03 00 10 00 08";
                    var command1 = StringToHexByteArray(command);
                    var s = CRC16.GetCRC16(command1);

                    if (SendDataWithAck(serialPort, s))
                    {
                        //读取
                        byte[] res = SerialPortRead(serialPort);
                        if (res.Length >= 1)
                        {
                            //成功返回值
                            return System.Text.Encoding.Default.GetString(res);
                        }
                        else
                        {
                            return "";
                        }
                    }
                    else
                    {
                        return "KPS2000读取错误信息失败";
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-KPS", ex.Message));

                    return ex.Message;
                }
            }
        }
        public void Dispose()
        {
            throw new NotImplementedException();
        }
        
    }
}
