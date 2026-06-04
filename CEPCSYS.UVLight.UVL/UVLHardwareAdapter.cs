

using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Helper;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using System.IO.Ports;
using System.Text;

namespace CEPCSYS.UVLight.UVL
{
    [HardwareAdapter("UVLight_UVL")]
    public class UVLHardwareAdapter : IUVLightHardwareAdapter
    {

        public SerialPort serialPort;

        public object _Lock = new object();
        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public UVLHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }

        

        public async Task<bool> Disconnect()
        {
            throw new NotImplementedException();
        }
        public async Task<  bool> Connect()
        {

            lock (_Lock)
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

             
                    #region 首次连接的连接码

                   
                    byte[] commandbyte = new byte[15];
                    commandbyte[0] = 0x01;
                    commandbyte[1] = 0x10;
                    commandbyte[2] = 0x03;
                    commandbyte[3] = 0x00;
                    commandbyte[4] = 0x00;
                    commandbyte[5] = 0x03;
                    commandbyte[6] = 0x06;
                    commandbyte[7] = 0x00;
                    commandbyte[8] = 0x68;
                    commandbyte[9] = 0x00;
                    commandbyte[10] = 0x73;
                    commandbyte[11] = 0x00;
                    commandbyte[12] = 0x62;
                    commandbyte[13] = 0xF8;
                    commandbyte[14] = 0x3F;

                    #endregion
                    // 连续两次发送并验证响应
                    for (int attempt = 0; attempt < 2; attempt++)
                    {
                        if (!SendDataWithAck(serialPort, commandbyte))
                        {
                            _logger.Error($"第{attempt + 1}次发送链接码失败");
                            return false;
                        }

                        byte[] res = SerialPortRead(serialPort);
                        if (!IsValidResponse(res))
                        {
                            _logger.Error($"第{attempt + 1}次响应无效");
                            return false;
                        }
                    }

                    // 两次都成功
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVATA", ex.Message));
                    return false;
                }
            }
        }
        /// <summary>
        /// 验证 Modbus 响应是否有效
        /// </summary>
        private bool IsValidResponse(byte[] res)
        {
            if (res == null || res.Length < 8)
                return false;

            // 1. 检查地址、功能码、起始地址、寄存器数量
            bool headerOk = res[0] == 0x01 &&        // 从机地址
                            res[1] == 0x10 &&        // 功能码 0x10（写多个寄存器）
                            res[2] == 0x03 && res[3] == 0x00 &&  // 起始地址 0x0300
                            res[4] == 0x00 && res[5] == 0x03;    // 寄存器数量 3
            if (!headerOk)
                return false;

            // 2. CRC 校验
            byte[] dataPart = new byte[6]; // 前6个字节（地址、功能码、起始地址、寄存器数量）
            Array.Copy(res, 0, dataPart, 0, 6);
            byte[] dataWithCrc = CRC16.GetCRC16(dataPart); // 返回原始数据+CRC
            byte expectedCrcLow = dataWithCrc[dataWithCrc.Length - 2]; // 低字节
            byte expectedCrcHigh = dataWithCrc[dataWithCrc.Length - 1]; // 高字节

            return res[6] == expectedCrcLow && res[7] == expectedCrcHigh;
        }

    
        public bool SetLightGrade(int channelNum, int power)
        {
            lock (_Lock)
            {
                try
                {
                    // 1. 构造 Modbus 写单个寄存器命令（功能码 0x06）
                    // 从机地址: 0x01
                    // 功能码: 0x06
                    // 寄存器地址: 0x0020 (32)
                    // 数据: 将 double 转换为 ushort，注意范围
                    ushort powerValue = (ushort)power; // 根据实际范围转换，可能需要映射
                    byte[] command = new byte[8];
                    command[0] = 0x01;               // 地址
                    command[1] = 0x06;               // 功能码
                    command[2] = 0x00;                // 寄存器高字节
                    command[3] = 0x20;                // 寄存器低字节 (0x20)
                    command[4] = (byte)((powerValue >> 8) & 0xFF); // 数据高字节
                    command[5] = (byte)(powerValue & 0xFF);        // 数据低字节

                    // 计算 CRC
                    byte[] crcBytes = CRC16.GetCRC16(command.Take(6).ToArray());
                    command[6] = crcBytes[crcBytes.Length - 2]; // CRC 低字节
                    command[7] = crcBytes[crcBytes.Length - 1]; // CRC 高字节

                    // 2. 发送命令
                    if (!SendDataWithAck(serialPort, command))
                    {
                        _logger.Error("发送功率设置命令失败");
                        return false;
                    }

                    // 3. 读取响应
                    byte[] response = SerialPortRead(serialPort);
                    if (response == null || response.Length < 8)
                    {
                        _logger.Error("功率设置响应长度不足");
                        return false;
                    }

                    // 4. 验证响应
                    // 4.1 检查地址、功能码、寄存器地址、数据是否与发送一致
                    bool headerOk = response[0] == 0x01 &&
                                    response[1] == 0x06 &&
                                    response[2] == 0x00 &&
                                    response[3] == 0x20 &&
                                    response[4] == command[4] &&
                                    response[5] == command[5];

                    if (!headerOk)
                    {
                        _logger.Error("功率设置响应内容不匹配");
                        return false;
                    }

                    // 4.2 CRC 校验
                    byte[] respDataPart = response.Take(6).ToArray();
                    byte[] expectedCrc = CRC16.GetCRC16(respDataPart);
                    if (response[6] != expectedCrc[expectedCrc.Length - 2] ||
                        response[7] != expectedCrc[expectedCrc.Length - 1])
                    {
                        _logger.Error("功率设置响应 CRC 校验失败");
                        return false;
                    }

                    // 所有验证通过
                    return true;
                }
               
                catch (Exception ex)
                {
                    ExMsg?.Invoke(this, new ExMsgEventArgs("UV灯-UVL", ex.Message));
                    return false;
                }
            }
        }
       


        //设置时间
      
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
