
using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;


namespace CEPCSYS.LedLight.TSD
{
    [HardwareAdapter("LedLight_TSD")]
    public class TSDLedLightHardwareAdapter : ILedLightHardwareAdapter
    {


        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public TSDLedLightHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }


        //非标准Modbus



        //头(标识符) 长度 设备COde  设备ID   命令（命令 通道  亮度） 校验码
        //0x40   ?   0x01 0x00  ? ? ?  校验码
        private SerialPort _serialPort;
        private readonly object _lock = new object();
        private const byte Header = 0x40;
        private const byte DeviceCode = 0x01; // PDM2系列设备CODE

        public bool IsConnected => _serialPort?.IsOpen == true;


        public async Task<bool> Connect()
        {

            try
            {
                lock (_lock)
                {
                    if (IsConnected) return true;

                    _serialPort = new SerialPort(_connectionString, 9600, Parity.None, 8, StopBits.One);
                    _serialPort.Open();
                    bool res = CloseLight(1);
                    if (res)
                    {
                        return true;
                    }
                    else
                    {
                        _serialPort?.Close();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex);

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

                    return true;
                }

            }
            catch (Exception ex)
            {
                //_logger.Error(ex);
                //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("旁轴光源", ex.Message));
                return false;
            }
        }


        #region TSD---光源控制器

        //特征字（$）+指令（1）打开通道  + 通道号（json指定）+ 数据（光强）+校验码
        //特征字（$）+指令（3）设置通道亮度
        //特征字（$）+指令（2）关闭通道
        public bool CloseLight(byte channelNum)
        {
            var cmd1 = BuildFrame(2, channelNum, 0);
            string response = SendCommand(cmd1);
            bool success = ParseResponse(response, 3, out _);

            var cmd = BuildFrame(3, channelNum, 0);
            string res = SendCommand(cmd);
            bool res1 = ParseResponse(res, 3, out _);

            return success;
        }
        public bool SetChannelBrightness(byte channelNum, byte lightGrade)
        {
            //1、打开通道
            var cmd1 = BuildFrame(1, channelNum, lightGrade);
            string response = SendCommand(cmd1);
            // 指令为 1 2 3 7 8 9 --返回$为发送成功   ，接受失败&
            //指令为 4 ，返回亮度参数为成功，  接受失败为&
            bool success = ParseResponse(response, 3, out _);

            if (success)
            {//2、设置亮度
                var cmd2 = BuildFrame(3, channelNum, lightGrade);
                string res = SendCommand(cmd2);
                if (ParseResponse(res, 3, out _))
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
        #region private 发送、读取命令
        /// <summary>
        /// 发送指令并获取响应
        /// </summary>
        public string SendCommand(string cmd)
        {
            try
            {
                if (!_serialPort.IsOpen)
                    _serialPort.Open();

                // 构建帧
                string frame = cmd;

                // 清空缓冲区
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();

                // 发送ASCII字符串
                _serialPort.Write(frame);

                //_logger.Info($"发送: {frame}");

                // 等待并读取响应
                Thread.Sleep(100); // 根据协议等待响应
                string response = _serialPort.ReadExisting();

                //_logger.Info($"接收: {response}");

                return response;
            }
            catch (Exception ex)
            {
                //_logger.Error($"通信错误: {ex.Message}");
                return "&"; // 失败返回&
            }
        }

        /// <summary>
        /// 解析响应
        /// </summary>
        public static bool ParseResponse(string response, byte expectedCommand, out string data)
        {
            data = null;

            if (response == "&")
                return false; // 失败响应

            if (response.Length == 1 && response[0] == '$')
                return true; // 成功响应（特征字）

            // 对于读取指令（指令字4），返回完整帧
            if (response.Length >= 8 && response[0] == '$')
            {
                data = response.Substring(3, 3); // 提取数据部分
                return true;
            }

            return false;
        }

        /// <summary>
        /// 从数据字符串解析数值
        /// </summary>
        public static byte ParseDataValue(string dataString)
        {
            if (dataString.Length == 3 && dataString[0] == '0')
            {
                // 去掉前面的'0'，解析后两位16进制
                return Convert.ToByte(dataString.Substring(1, 2), 16);
            }
            return 0;
        }
        #endregion

        #region 组装命令帧



        // 特征字固定
        private const char FeatureChar = '$';

        /// <summary>
        /// 构建通信帧
        /// </summary>
        /// <param name="command">指令字 (1-9)</param>
        /// <param name="channel">通道字 (1-4)</param>
        /// <param name="dataValue">数据值 (0-255)，对于某些指令可忽略</param>
        /// <returns>ASCII字符串格式的帧</returns>
        public static string BuildFrame(byte command, byte channel, byte dataValue = 0)
        {
            // 验证参数
            if (command < 1 || command > 9)
                throw new ArgumentException("指令字必须在1-9之间");
            if (channel < 1 || channel > 4)
                throw new ArgumentException("通道字必须在1-4之间");

            // 转换为ASCII字符
            char commandChar = (char)('0' + command);
            char channelChar = (char)('0' + channel);

            // 格式化数据为"0XX" (3字节ASCII)
            string dataString = dataValue.ToString("X2"); // 转为16进制字符串
            dataString = "0" + dataString; // 前面加0

            // 计算异或校验和
            byte xorChecksum = CalculateXorChecksum(commandChar, channelChar, dataString);

            // 格式化校验和为2字节ASCII
            string checksumString = FormatChecksum(xorChecksum);

            // 组装完整帧
            return $"{FeatureChar}{commandChar}{channelChar}{dataString}{checksumString}";
        }

        /// <summary>
        /// 计算异或校验和
        /// </summary>
        private static byte CalculateXorChecksum(char commandChar, char channelChar, string dataString)
        {
            byte checksum = 0;

            // 异或特征字
            checksum ^= (byte)FeatureChar;

            // 异或指令字
            checksum ^= (byte)commandChar;

            // 异或通道字
            checksum ^= (byte)channelChar;

            // 异或数据字节（3个ASCII字符）
            foreach (char c in dataString)
            {
                checksum ^= (byte)c;
            }

            return checksum;
        }

        /// <summary>
        /// 格式化校验和为2字节ASCII
        /// </summary>
        private static string FormatChecksum(byte checksum)
        {
            // 取高4位和低4位
            byte highNibble = (byte)((checksum >> 4) & 0x0F);
            byte lowNibble = (byte)(checksum & 0x0F);

            // 转换为ASCII字符
            char highChar = NibbleToAscii(highNibble);
            char lowChar = NibbleToAscii(lowNibble);

            return $"{highChar}{lowChar}";
        }

        /// <summary>
        /// 4位数据转ASCII字符
        /// </summary>
        private static char NibbleToAscii(byte nibble)
        {
            if (nibble < 10)
                return (char)('0' + nibble);
            else
                return (char)('A' + (nibble - 10));
        }

        #endregion

        #endregion

        public void Dispose() => Disconnect();
    }
}
