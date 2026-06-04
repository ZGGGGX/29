using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;
using System.Text;

namespace CEPCSYS.PressureSensor.Omega
{

    [HardwareAdapter("Aerosol_Omega")]
    public class OmegaHardwareAdapter : IOmegaHardwareAdapter
    {
        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        private SerialPort _serialPort;

        private bool _isDisposed;
        private readonly object _lock = new object();
        private IHardwareLogger _logger;
        private string _hardwareId;


        public bool IsConnected => _serialPort?.IsOpen == true;

        public string LastError { get; private set; }
        public string LastResponse { get; private set; }
        public string _ConnectionString;

        private bool _isStreaming;
        public event EventHandler<float> ContinuousPressureReceived;

        public OmegaHardwareAdapter(string hardwareId, string connectionString, IHardwareLogger logger)
        {
            _hardwareId = hardwareId;
            _logger = logger;
            _ConnectionString = connectionString;

        }

        public async Task<bool> Connect()
        {
            try
            {
                if (IsConnected)
                    return true;

                _serialPort = new SerialPort()
                {
                    PortName = _ConnectionString,
                    BaudRate = 115200,
                    Parity = Parity.None,
                    DataBits = 8,
                    StopBits = StopBits.One,

                    Encoding = Encoding.ASCII,
                };





                _serialPort.Open();


                // 测试连接：发送 ENQ 或 P 命令，检查是否有合理响应
                _serialPort.WriteLine("PS\r\n");

                string testResponse = Query("ENQ\r");
                if (!string.IsNullOrEmpty(testResponse) && testResponse.Contains("USBPX"))
                {
                    _logger.Info("Omega 压力传感器", $"成功连接到 ");
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, true));
                    //StartStreaming();
                    return true;
                }
                else
                {
                    _serialPort.Close();
                    LastError = "设备无响应或识别失败";
                    _logger.Error("Omega 压力传感器", new Exception(LastError));
                    return false;
                }
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                _logger.Error("Omega 压力传感器", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("Omega 压力传感器", ex.Message));
                return false;
            }
        }

        public async Task<bool> Disconnect()
        {
            lock (_lock)
            {
                try
                {
                    if (_serialPort?.IsOpen == true)
                    {
                        // 如果有连续流，先停止
                        StopStreaming();
                        _serialPort.Close();
                        _logger.Info("Omega 压力传感器", "已断开连接");
                    }
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.Error("Omega 压力传感器", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Omega 压力传感器", ex.Message));
                    return false;
                }
            }
        }

        public void Dispose()
        {
            if (!_isDisposed)
            {
                Disconnect().Wait();
                _serialPort?.Dispose();
                _isDisposed = true;
            }
        }

        #region 连续流
        public void StartStreaming()
        {
            if (_isStreaming)
                return;

            // 发送 PC 命令，开始连续流
            _serialPort.WriteLine("PC\r\n");
            _isStreaming = true;
            // 启动读取线程
            Thread readThread = new Thread(ReadLoop);
            readThread.IsBackground = true;
            readThread.Start();
        }


        private string ReadAllResponse(int timeoutMs = 3000)
        {
            var sb = new StringBuilder();
            var start = DateTime.Now;
            while ((DateTime.Now - start).TotalMilliseconds < timeoutMs)
            {
                if (_serialPort.BytesToRead > 0)
                {
                    byte[] buffer = new byte[_serialPort.BytesToRead];
                    int read = _serialPort.Read(buffer, 0, buffer.Length);
                    sb.Append(Encoding.ASCII.GetString(buffer, 0, read));
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
            return sb.ToString();
        }
        public void StopStreaming()
        {
            _isStreaming = false;
            // 发送 PS 命令停止流
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.WriteLine("PS\r\n");
                Thread.Sleep(50);
                _serialPort.Close();
            }
        }
        private void ReadLoop()
        {
            while (_isStreaming && _serialPort.IsOpen)
            {
                try
                {
                    // 1. 等待同步字节 0xAA
                    byte sync = ReadByteWithTimeout();
                    if (sync != 0xAA) continue;
                    // 2. 检查包类型是否为 0x3B
                    byte type = ReadByteWithTimeout();
                    if (type != 0x3B) continue;
                    // 3. 读取浮点数的 4 个字节（可能含转义）
                    byte[] floatBytes = new byte[4];
                    int index = 0;
                    while (index < 4)
                    {
                        byte b = ReadByteWithTimeout();
                        if (b == 0xAA)
                        {
                            // 转义：下一个字节应该是 0xAA
                            byte next = ReadByteWithTimeout();
                            if (next == 0xAA)
                            {
                                // 数据字节就是 0xAA
                                floatBytes[index++] = 0xAA;
                            }
                            else
                            {
                                // 协议错误，丢弃该帧
                                break;
                            }
                        }
                        else
                        {
                            floatBytes[index++] = b;
                        }
                    }
                    if (index == 4)
                    {
                        // 4. 小端序转换
                        float pressure = BitConverter.ToSingle(floatBytes, 0);
                        ContinuousPressureReceived?.Invoke(this, pressure);
                    }
                }
                catch (TimeoutException)
                {
                    // 超时可能表示流结束或通信中断
                    break;
                }
                catch (Exception ex)
                {
                    // 记录错误，继续尝试
                    Console.WriteLine($"解析错误: {ex.Message}");
                }
            }
        }
        private byte ReadByteWithTimeout(int timeoutMs = 200)
        {
            DateTime start = DateTime.Now;
            while ((DateTime.Now - start).TotalMilliseconds < timeoutMs)
            {
                if (_serialPort.BytesToRead > 0)
                {
                    return (byte)_serialPort.ReadByte();
                }
                Thread.Sleep(1);
            }
            throw new TimeoutException();
        }
        #endregion



        public float ReadPressure()
        {
            string response = Query("P\r\n");
            return ParsePressureResponse(response);
        }


        public bool SetRate(int val)
        {
            string response = Query($"RATE {val}\r\n");

            if (response.Contains("Error"))
            {
                return false;
            }
            else
            {
                return true;
            }
        }


        public int GetRate()
        {
            string response = Query("RATE\r\n");
            return int.Parse(response);
        }
        private string Query(string command)
        {
            if (!IsConnected)
                throw new InvalidOperationException("设备未连接");

            lock (_lock)
            {
                try
                {
                    _serialPort.DiscardInBuffer();
                    _serialPort.Write(command);
                    //string response = ReadResponse();
                    string response = ReadAllResponse();

                    LastResponse = response;
                    return response;
                }
                catch (TimeoutException)
                {
                    LastError = "设备响应超时";
                    return "ERROR: TIMEOUT";
                }
                catch (Exception ex)
                {
                    LastError = ex.Message;
                    return $"ERROR: {ex.Message}";
                }
            }
        }
        private string ReadResponse(int timeoutMs = 2000)
        {
            try
            {
                StringBuilder response = new StringBuilder();
                DateTime startTime = DateTime.Now;

                while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
                {
                    if (_serialPort.BytesToRead > 0)
                    {
                        byte[] buffer = new byte[_serialPort.BytesToRead];
                        int bytesRead = _serialPort.Read(buffer, 0, buffer.Length);
                        string chunk = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        response.Append(chunk);

                        // 检查是否收到以 \r 结尾的数据（协议规定命令结束符为 \r）
                        // 注意：返回的数据可能以 \r\n 结尾，这里我们判断最后一个字符是否为 \r
                        if (chunk.EndsWith("\r") || chunk.EndsWith("\r\n"))
                            break;
                    }
                    else
                    {
                        Thread.Sleep(10);
                    }
                }

                string result = response.ToString().TrimEnd('\r', '\n');
                if (string.IsNullOrEmpty(result))
                    return "TIMEOUT";
                return result;
            }
            catch (Exception ex)
            {
                return $"READ_ERROR: {ex.Message}";
            }
        }
        private float ParsePressureResponse(string response)
        {
            // 典型响应: "-0.016 PSI G" 或 "+14.10 PSI"
            var parts = response.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                throw new FormatException("空响应");

            if (float.TryParse(parts[0], out float value))
                return value;

            throw new FormatException($"无法解析压力值: {response}");
        }
    }
}
