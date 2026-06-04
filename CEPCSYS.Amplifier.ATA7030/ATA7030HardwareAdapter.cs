using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;

using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CEPCSYS.Amplifier.ATA7030
{
    [HardwareAdapter("ElectroFluid_ATA7030")]
    public class ATA7030HardwareAdapter : IAmplifierHardwareAdapter
    {
        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        private SerialPort _serialPort;

        private bool _isDisposed = false;
        private object _lock = new object();
        private bool IsConnected => _serialPort?.IsOpen == true;


        /// <summary>最后错误信息</summary>
        public string LastError { get; private set; }

        /// <summary>最后响应</summary>
        public string LastResponse { get; private set; }


        private string _hardwareId;
        private string _connectionString;
        private IHardwareLogger _logger;


        public ATA7030HardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;

        }

        public async Task<bool> Connect()
        {
            try
            {
                _serialPort = new SerialPort()
                {
                    PortName = _connectionString,
                    BaudRate = 9600,
                    //Parity = Parity.None,
                    //StopBits = StopBits.One,
                    //DataBits = 8,
                    //ReadTimeout = 1000,
                    //Encoding = Encoding.ASCII
                    ReadTimeout = 2000,
                    WriteTimeout = 2000
                };

                _serialPort.Open();
                _serialPort.Write("\r\n\r\n");
                Console.WriteLine("串口打开成功！");

                return _serialPort.IsOpen;



            }
            catch (Exception ex)
            {
                _logger.Error("放大器ATA7030", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("放大器ATA7030", ex.Message));
                //Console.WriteLine(ex.Message);
                //LastError = ex.Message;
                return false;
            }
        }




        public async Task<bool> Disconnect()
        {
            lock (_lock)
            {
                try
                {
                    if (_serialPort.IsOpen)
                    {
                        // 先关闭输出，确保安全
                        OutputClose();
                        Thread.Sleep(100);

                        _serialPort.Close();
                        //Console.WriteLine("连接已关闭");
                        _logger.Info("放大器ATA7030", "断开连接成功");
                        ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine($"断开连接时出错: {ex.Message}");
                    _logger.Error("放大器ATA7030", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("放大器ATA7030", ex.Message));
                    return false;
                }
            }
        }


        public void Dispose()
        {
            throw new NotImplementedException();
        }


        public bool OutputOpen()
        {


            try
            {
                if (_serialPort.IsOpen)
                {

                    string command = "ATA,SET,AON,0000;\r\n";
                    //_serialPort.Write(command);
                    //Console.WriteLine("输出打开成功！");
                    //return true;
                    string response = SendCommandRaw(command);
                    bool success = response.Contains("SET DONE");

                    return success;
                }
                else
                {
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return false;
                }
            }
            catch (Exception ex)
            {

                //Console.WriteLine(ex.Message);
                _logger.Error("放大器ATA7030", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("放大器ATA7030", ex.Message));
                return false;
            }
        }
        public bool OutputClose()
        {

            try
            {
                if (_serialPort.IsOpen)
                {
                    string command = "ATA,SET,AOF,0000;\r\n";
                    //_serialPort.Write(command);
                    //Console.WriteLine("输出关闭成功！");
                    //return true;
                    string response = SendCommandRaw(command);
                    bool success = response.Contains("SET DONE");
                    return success;
                }
                else
                {
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return false;
                }
            }
            catch (Exception ex)
            {

                //Console.WriteLine(ex.Message);
                _logger.Error("放大器ATA7030", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("放大器ATA7030", ex.Message));
                return false;
            }

        }

        public bool Save()
        {


            try
            {
                if (_serialPort.IsOpen)
                {
                    string command = "ATA,SET,SAV,0000";
                    //_serialPort.Write(command);
                    //return true;
                    string response = SendCommandRaw(command);
                    bool success = response.Contains("SET DONE");

                    return success;
                }
                else
                {
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return false;
                }
            }
            catch (Exception ex)
            {

                //Console.WriteLine(ex.Message);
                _logger.Error("放大器ATA7030", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("放大器ATA7030", ex.Message));
                return false;
            }
        }
        //设置放大倍数
        public bool MagnifyMultiple(int num)
        {


            try
            {
                if (_serialPort.IsOpen)
                {
                    if (num < 1 || num > 1000)
                    {
                        LastError = "倍数必须在1-1000之间";
                        return false;
                    }

                    string str = num.ToString("D4");
                    string command = $"ATA,SET,AMP,{str};\r\n";
                    //Console.WriteLine("设置放大倍数成功成功！");
                    //_serialPort.Write(command);
                    //return true;
                    string response = SendCommandRaw(command);

                    bool success = response.Contains("SET DONE");
                    if (!success)
                    {
                        LastError = "设置放大倍数失败";
                    }
                    return success;
                }
                else
                {
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return false;
                }
            }
            catch (Exception ex)
            {

                //Console.WriteLine(ex.Message);
                _logger.Error("放大器ATA7030", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("放大器ATA7030", ex.Message));
                return false;
            }

        }


        #region 基础通信


        #region 写
        private string SendCommandRaw(string command, bool expectResponse = true)
        {
            if (_isDisposed) throw new ObjectDisposedException(nameof(ATA7030));
            if (!IsConnected) throw new InvalidOperationException("设备未连接");

            lock (_lock)
            {
                try
                {
                    // 1. 清空缓冲区
                    _serialPort.DiscardInBuffer();
                    _serialPort.DiscardOutBuffer();

                    // 2. 确保命令以分号结束
                    //string fullCommand = command.EndsWith(";") ? command : command + ";";

                    // 3. 发送命令
                    _serialPort.Write(command);
                    Console.WriteLine($"发送: {command}");

                    // 4. 如果需要响应，读取响应
                    if (expectResponse)
                    {
                        Thread.Sleep(50); // 等待设备响应
                        string response = ReadResponse();
                        LastResponse = response;

                        // 解析响应
                        if (response.Contains("SET ERROR!"))
                            LastError = "命令错误";
                        else if (response.Contains("OVER RANGE ERROR!"))
                            LastError = "参数超出范围";
                        else if (response.Contains("SET DONE!"))
                            LastError = null;
                        else
                            LastError = "未知响应";

                        return response;
                    }

                    LastResponse = "OK";
                    LastError = null;
                    return "OK";
                }
                catch (Exception ex)
                {
                    LastError = ex.Message;
                    LastResponse = null;
                    Console.WriteLine($"发送命令失败: {ex.Message}");
                    return $"ERROR: {ex.Message}";
                }
            }
        }
        #endregion

        #region 读

        private string ReadResponse(int timeoutMs = 1000)
        {
            try
            {
                StringBuilder response = new StringBuilder();
                DateTime startTime = DateTime.Now;

                while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
                {
                    if (_serialPort.BytesToRead > 0)
                    {
                        // 读取所有可用数据
                        byte[] buffer = new byte[_serialPort.BytesToRead];
                        int bytesRead = _serialPort.Read(buffer, 0, buffer.Length);
                        string chunk = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        response.Append(chunk);

                        // ATA-7030响应通常以!结束
                        if (chunk.Contains("!") || chunk.Contains("\n") || chunk.Contains("\r"))
                            break;
                    }

                    Thread.Sleep(10);
                }

                string result = response.ToString().Trim();

                if (string.IsNullOrEmpty(result))
                    return "TIMEOUT";

                return result;
            }
            catch (Exception ex)
            {
                return $"READ_ERROR: {ex.Message}";
            }
        }
        #endregion
        #endregion




    }
}