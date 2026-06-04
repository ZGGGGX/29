
using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs.PiezoValveModels;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;
using System.Text;



namespace CEPCSYS.PiezoValve.APJ1500
{
    [HardwareAdapter("PiezoValve_APJ1500")]
    public class APJ1500HardwareAdapter:IPiezoValveHardwareAdapter
    {

        private SerialPort _serialPort;


        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public APJ1500HardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }


        public bool IsConnected;//=> _serialPort?.IsOpen == true;
        private readonly object _lock = new object();
        /// <summary>
        /// 打开/连接压电阀
        /// </summary>
        /// <returns></returns>
        public async Task<bool> Connect()
        {
            if (_serialPort == null)
            {
                _serialPort = new SerialPort();
            }
            _serialPort.PortName = _connectionString;
            _serialPort.BaudRate = 9600;
            _serialPort.DataBits = 8;
            _serialPort.StopBits = StopBits.One;
            _serialPort.Encoding = Encoding.ASCII;
            _serialPort.Parity = Parity.None;

            _serialPort.ReadTimeout = 1500;
            _serialPort.WriteTimeout = 1500;
            try
            {
                _serialPort.Open();
                
                return _serialPort.IsOpen;
            }
            catch (Exception ex)
            {
                _logger.Error("压电阀-APJ", "APJ1500压电阀连接异常,请检查设备");

               
                _logger.Error("压电阀-APJ", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                return _serialPort.IsOpen;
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
                        _logger.Error("压电阀-APJ", ex);
                        ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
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
                serialPort.Close();//超时关闭
                _logger.Error("压电阀-APJ", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                return false;
            }

        }


        public async Task<bool> Disconnect()
        {
            if (!IsConnected)
                return true;
            try
            {
                lock (_lock)
                {
                    _serialPort?.Close();
                    _serialPort?.Dispose();
                    _serialPort = null;
                    _logger.Info("压电阀-APJ", "APJ1500压电阀断开连接成功");
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                    return true;
                }
            }
            catch (Exception ex)
            {

                _logger.Error("压电阀-APJ", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                return false;
            }
            
        }

        #region 下载、查询波形
        public bool LoadWave(PiezoValveParameterModel wave)
        {
            
            string command = APJ1500Command.修改正常模式点胶周期参数 +
                            $"{wave.RisingTime * 10}," +
                            $"{wave.OpenTime * 10}," +
                            $"{wave.FallingTime * 100}," +
                            $"{wave.NeedleLift}," +
                            $"{wave.PulsesNumber}," +
                            $"{wave.DelayTime * 10} " + "\r\n";
            byte[] command1 = System.Text.Encoding.Default.GetBytes(command);
            return SendDataWithAck(_serialPort, command1);
        }
        public Tuple<bool, PiezoValveParameterModel> QueryWave()
        {
            lock (_lock)
            {
                try
                {

                    byte[] command1 = System.Text.Encoding.Default.GetBytes(APJ1500Command.查询正常模式触发点胶参数);
                    if (SendDataWithAck(_serialPort, command1))
                    {
                        //读取
                        byte[] res = SerialPortRead(_serialPort);
                        if (res.Length >= 1)  
                        {
                            PiezoValveParameterModel wave = new PiezoValveParameterModel();
                            wave.OpenTime = Convert.ToDouble(res[1]) / 10;
                            wave.DelayTime = Convert.ToDouble(res[5]) / 10;
                            wave.RisingTime = Convert.ToDouble(res[0]) / 10;
                            wave.FallingTime = Convert.ToDouble(res[2]) / 100;
                            wave.NeedleLift = Convert.ToDouble(res[3]);
                            wave.PulsesNumber = Convert.ToDouble(res[4]);
                            return new Tuple<bool, PiezoValveParameterModel>(true, wave);
                        }
                        else
                        {
                            return new Tuple<bool, PiezoValveParameterModel>(false, new PiezoValveParameterModel());
                        }
                    }
                    else
                    {
                        //发送失败，返回空
                        return new Tuple<bool, PiezoValveParameterModel>(false, new PiezoValveParameterModel());
                    }

                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                    return new Tuple<bool, PiezoValveParameterModel>(false, new PiezoValveParameterModel());
                }
            }
        }
        #endregion

        #region 加热
        //1、设置加热目标值
        public bool SetHeatValue(double value)
        {
            lock (_lock)
            {
                try
                {
                    //1获取命令 command
                    byte[] command = System.Text.Encoding.Default
                .GetBytes(APJ1500Command.设置加热块新的目标加热值 + value.ToString() + "\r\n");
                    return SendDataWithAck(_serialPort, command);
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                    return false;
                }
            }
        }
        //2、开启、暂停加热块
        public bool HeatSwitch(bool state)
        {
            lock (_lock)
            {
                try
                {
                    byte[] command1 = System.Text.Encoding.Default.GetBytes(APJ1500Command.加热块开启);
                    byte[] command2 = System.Text.Encoding.Default.GetBytes(APJ1500Command.加热块关闭);
                    if (state)
                    {
                        return SendDataWithAck(_serialPort, command1);
                    }
                    else
                    {
                        return SendDataWithAck(_serialPort, command2);
                    }
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                    return false;
                }
            }
        }
        #endregion

        #region 校准
        public bool Calibrat(bool state)//开启OR关闭
        {
            lock (_lock)
            {
                try
                {
                    //1获取命令 command
                    byte[] command1 = System.Text.Encoding.Default.GetBytes(APJ1500Command.喷嘴校准开始);
                    byte[] command2 = System.Text.Encoding.Default.GetBytes(APJ1500Command.喷嘴校准);
                    byte[] command = System.Text.Encoding.Default.GetBytes(APJ1500Command.喷嘴校准结束);

                    if (state) {
                        if(SendDataWithAck(_serialPort, command1))
                        {
                            return SendDataWithAck(_serialPort,command2);
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else{
                        return SendDataWithAck(_serialPort,command);
                    }
           
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                    return false ;
                }
            }
        }
        //获取校准参数
        public Tuple<bool, object> Calibratenumerber()
        {
            lock (_lock)
            {
                try
                {
                    //1、获取命令
                    byte[] command = System.Text.Encoding.Default.GetBytes("450");
                    //2、发送
                    //2.1发送成功，读取数据
                    //2.2发送失败
                    if (SendDataWithAck(_serialPort, command))
                    {
                        //读取
                        byte[] res = SerialPortRead(_serialPort);
                        if (res.Length >= 1)
                        {
                            //成功返回值
                            return new Tuple<bool, object>(true, System.Text.Encoding.Default.GetString(res));
                        }
                        else
                        {
                            return new Tuple<bool, object>(false, 0);
                        }
                    }
                    else
                    {
                        return new Tuple<bool, object>(false, -1);
                    }
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));

                    return new Tuple<bool, object>(false, -1);
                }
            
            

            }
        }

        #endregion



        public string GetErrorMessage()
        {
            lock (_lock)
            {
                try
                {
                 

                byte[] command = System.Text.Encoding.Default.GetBytes(APJ1500Command.查询错误代码);
                    if (SendDataWithAck(_serialPort, command))
                    {
                        //读取
                        byte[] res = SerialPortRead(_serialPort);
                        if (res.Length >= 1)
                        {
                            //成功返回值
                            return  System.Text.Encoding.Default.GetString(res);
                        }
                        else
                        {
                            return "";
                        }
                    }
                    else
                    {
                        return "APJ1500读取错误信息失败";
                    }
                       
                }
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                    return ex.Message;
                }
            }
        }


        #region private 发送、读取命令

        //发送命令，判断是否发送成功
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
                        _logger.Error("压电阀-APJ", "发送超时");
                        return false;
                    }

                    Thread.Sleep(10);
                }

                // 等待设备响应ACK (0x06)
                start = DateTime.Now;
                while (serialPort.BytesToRead < 1)
                {
                    if ((DateTime.Now - start).TotalMilliseconds > timeout)
                    {
                        _logger.Error("压电阀-APJ", "等待ACK超时");
                        return false;
                    }
                    Thread.Sleep(10);
                }

                //int ack = serialPort.ReadByte();
                return true; // 返回是否收到ACK
            }
            catch (Exception ex)
            {
                _logger.Error("压电阀-APJ",  ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("压电阀-APJ", ex.Message));
                return false;
            }
        }


        //发送命令成功后，从串口读取数据
        protected byte[] SerialPortRead(SerialPort serialPort)
        {
            // 等待数据到达
            DateTime start = DateTime.Now;
            while (serialPort.BytesToRead == 0 &&
                   (DateTime.Now - start) <= TimeSpan.FromMilliseconds(serialPort.ReadTimeout))
            {
                Thread.Sleep(10);
            }

            // 如果没有数据到达且超时，返回空数组
            if (serialPort.BytesToRead == 0)
            {
                return Array.Empty<byte>();
            }

            // 读取可用数据
            byte[] buffer = new byte[serialPort.BytesToRead];
            int totalBytesRead = 0;

            while (totalBytesRead < buffer.Length)
            {
                int bytesRead = serialPort.Read(buffer, totalBytesRead, buffer.Length - totalBytesRead);
                if (bytesRead == 0) // 连接可能已断开
                {
                    return Array.Empty<byte>();
                }
                totalBytesRead += bytesRead;
            }

            return buffer;
        }


        #endregion

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public Tuple<object, object> ReadHeatPara()
        {
            throw new NotImplementedException();
        }
    }
}
