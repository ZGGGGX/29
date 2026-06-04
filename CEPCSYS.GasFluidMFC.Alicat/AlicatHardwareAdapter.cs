using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;
using System.Text;
using System.Xml.Linq;

namespace CEPCSYS.GasFluidMFC.Alicat
{

    [HardwareAdapter("Aerosol_Alicat")]
    public class IAlicatHardwareAdapter : IAlicatHardwaraAdapter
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
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="hardwareId">设备标识</param>
        /// <param name="connectionString">串口名</param>
        /// <param name="logger">日志记录器</param>
        /// 
        private string _connectionString;
        public IAlicatHardwareAdapter(string hardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = hardwareId;
            _connectionString = ConnectionString;
            _logger = logger;

        }
        public async Task<bool> Connect()
        {
            try
            {
                if (IsConnected)
                    return true;


                _serialPort = new SerialPort()
                {
                    PortName = _connectionString,
                    BaudRate = 19200,
                    Parity = Parity.None,
                    DataBits = 8,
                    StopBits = StopBits.One,
                    Encoding = Encoding.ASCII
                };

                _serialPort.Open();


                _serialPort.Write("\r\r\r");
                // 测试连接：发送设备ID读取命令
                string testResponse = Query($"A\r");
                if (testResponse.StartsWith("A"))
                {
                    _logger.Info("Alicat MFC", $"成功连接到 {_connectionString} (ID = A)");
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, true));
                    return true;
                }
                else
                {
                    _serialPort.Close();
                    LastError = "设备无响应或ID不匹配";
                    _logger.Error("Alicat MFC", new Exception(LastError));
                    return false;
                }
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                _logger.Error("Alicat MFC", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("Alicat MFC", ex.Message));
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
                        _serialPort.Close();
                        _logger.Info("Alicat MFC", "已断开连接");
                    }
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.Error("Alicat MFC", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Alicat MFC", ex.Message));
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
        // ********** 业务方法 **********
        /// <summary>
        /// 读取当前MFC数据
        /// </summary>
        public string ReadData(string deviceId)
        {
            return Query($"{deviceId}\r");
        }
        /// <summary>
        /// 设置流量（SCCM）
        /// </summary>
        public bool SetFlowRate(string deviceId, float sccm)
        {
            if (sccm < 0 || sccm > 200) // 根据实际量程调整
                throw new ArgumentOutOfRangeException(nameof(sccm), "流量超出范围 (0-200 SCCM)");
            string cmd = $"{deviceId} S{sccm:F2}\r";
            string resp = Query(cmd);
            // 成功时设备通常会返回新设定值，或者无响应；我们简单检查是否有错误
            bool success = !resp.StartsWith("ERROR");
            if (!success) LastError = resp;
            return success;
        }
        /// <summary>
        /// 切换气体（通过气体编号）
        /// </summary>
        public bool SelectGas(string deviceId, int gasCode)
        {
            string cmd = $"{deviceId}G{gasCode}\r";
            string resp = Query(cmd);
            bool success = !resp.StartsWith("ERROR");
            if (!success) LastError = resp;
            return success;
        }
        /// <summary>
        /// 归零流量
        /// </summary>
        public bool ZeroFlow(string deviceId)
        {
            return SetFlowRate(deviceId, 0);
        }
        /// <summary>
        /// 保存当前设定点至EEPROM
        /// </summary>
        public bool SaveSetpoint(string deviceId)
        {
            string cmd = $"{deviceId} S\r";  // 某些型号用此命令保存，实际请查阅手册
            string resp = Query(cmd);
            return !resp.StartsWith("ERROR");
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

                    Thread.Sleep(500);
                    string response = ReadResponse(3000);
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

    }

}