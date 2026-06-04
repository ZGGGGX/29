using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace CEPCSYS.Generator.DG1022Z
{

    [HardwareAdapter("ElectroFluid_DG1022Z")]
    public class DG1022ZHardwareAdapter : IGeneratorHardwareAdapter
    {
        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;


        #region 属性、字段

        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private readonly string _ip;
        private readonly int _port = 5555;
        private bool _isConnected = false;

        private int _channel = 1;

        public bool IsConnected => _isConnected &&
                                      (_tcpClient?.Connected ?? false);

        /// <summary>最后一条错误信息</summary>
        public string LastError { get; private set; }

        /// <summary>最后收到的响应</summary>
        public string LastResponse { get; private set; }
        #endregion

        public string _hardwareId;
        public string _connectionString;//IP  192.168.1.100
        public IHardwareLogger _logger;
        public DG1022ZHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }


        public async Task<bool> Connect()
        {
            int timeoutMs = 3000;
            try
            {
                if (IsConnected)
                {
                    Console.WriteLine("已经连接，无需重复连接");
                    return true;
                }

                _tcpClient = new TcpClient();
                var connectTask = _tcpClient.ConnectAsync(_connectionString, _port);

                if (!connectTask.Wait(timeoutMs))
                {
                    Console.WriteLine("连接超时");
                    throw new TimeoutException($"连接超时 ({timeoutMs}ms)");

                }

                _stream = _tcpClient.GetStream();
                _tcpClient.ReceiveTimeout = 2000;
                _tcpClient.SendTimeout = 2000;
                _isConnected = true;

                // 测试连接是否真的可用
                string idn = Query("*IDN?");
                if (!string.IsNullOrEmpty(idn) && !idn.Contains("ERROR"))
                {
                    Console.WriteLine($"✓ 已连接到 {_ip}:{_port}");
                    Console.WriteLine($"  设备: {idn}");
                    LastError = null;
                    return true;
                }

                Disconnect();
                LastError = "连接测试失败，设备无响应";
                return false;
            }
            catch (Exception ex)
            {
                //LastError = ex.Message;
                //Console.WriteLine($"✗ 连接失败: {ex.Message}");
                _logger.Error("发生器", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("发生器", ex.Message));
                Disconnect();
                return false;
            }
        }

        public async Task<bool> Disconnect()
        {
            try
            {
                _stream?.Close();
                _tcpClient?.Close();
                _isConnected = false;
                Console.WriteLine("连接已关闭");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error("发生器", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("发生器", ex.Message));
                return false;
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        #region 通信方法 


        //发送SCPI命令并获取响应
        public string Query(string command, int timeoutMs = 2000)
        {
            if (!IsConnected)
            {
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                LastError = "未连接到设备";
                return "ERROR: NOT_CONNECTED";
            }

            try
            {
                // 1. 发送命令（必须加换行）
                string cmdWithNewLine = command.EndsWith("\n") ? command : command + "\n";
                byte[] sendData = Encoding.ASCII.GetBytes(cmdWithNewLine);
                _stream.Write(sendData, 0, sendData.Length);

                // 2. 如果是查询命令（以?结尾），读取响应
                if (command.Trim().EndsWith("?"))
                {
                    string response = ReadResponse(timeoutMs);
                    LastResponse = response;

                    // 如果是错误响应，记录到LastError
                    if (response.Contains("ERROR") || response.Contains("TIMEOUT"))
                        LastError = response;
                    else
                        LastError = null;

                    return response;
                }

                LastResponse = "OK";
                LastError = null;
                return "OK";
            }
            catch (Exception ex)
            {
                _logger.Error("发生器", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("发生器", ex.Message));
                //LastError = $"发送命令失败: {ex.Message}";
                //LastResponse = null;
                return $"ERROR: {ex.Message}";
            }
        }



        // 读取设备响应（私有方法）
        private string ReadResponse(int timeoutMs)
        {
            byte[] buffer = new byte[4096];
            StringBuilder response = new StringBuilder();
            DateTime start = DateTime.Now;

            try
            {
                while ((DateTime.Now - start).TotalMilliseconds < timeoutMs)
                {
                    if (_stream.DataAvailable)
                    {
                        int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            string chunk = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                            response.Append(chunk);

                            // SCPI响应通常以换行结束
                            if (chunk.EndsWith("\n"))
                                break;
                        }
                    }
                    else
                    {
                        Thread.Sleep(10);
                    }
                }

                string result = response.ToString().Trim();

                if (string.IsNullOrEmpty(result) &&
                    (DateTime.Now - start).TotalMilliseconds >= timeoutMs)
                {
                    return "TIMEOUT: 设备未响应";
                }

                return result;
            }
            catch (Exception ex)
            {
                return $"READ_ERROR: {ex.Message}";
            }
        }

        public bool Write(string command)
        {
            var res = Query(command); // 内部会判断是否需要读取响应

            if (res.Contains("OK"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        //打开/关闭 指定通道的输出

        public bool SetOutput(int channel, bool on)
        {
            return Write($"OUTP{channel} {(on ? "ON" : "OFF")}");
        }

        //查询通道输出状态

        public string GetOutputState(int channel)
        {
            return Query($"OUTP{channel}?");
        }

        //设置 正弦波SIN     ：  波形名  频率  幅度 偏移电压  起始相位  
        public bool SetSinWave(int channel, double freqHz, double ampVpp, double offsetV = 0)
        {
            return Write($"SOUR{channel}:APPL:SIN {freqHz},{ampVpp},{offsetV}");
        }

        public bool SetSQUWave(int channel, double freq_Hz, double ampVpp, double offsetV = 0)
        {
            return Write($"SOUR{channel}:APPL:SQU {freq_Hz},{ampVpp},{offsetV}");
        }

        //锯齿波(RAMP) – 不对称锯齿波
        public void SetRampWave(int channel, double freqHz, double ampVpp, double offsetV = 0, double phaseDeg = 0)
        {
            Write($"SOUR{channel}:APPL:RAMP {freqHz},{ampVpp},{offsetV},{phaseDeg}");
        }

        //三角波(TRIangle) – 对称性50%的锯齿波
        public void SetTriangleWave(int channel, double freqHz, double ampVpp, double offsetV = 0, double phaseDeg = 0)
        {
            Write($"SOUR{channel}:APPL:TRI {freqHz},{ampVpp},{offsetV},{phaseDeg}");
        }

        //脉冲波(PULSe)  脉冲的占空比、上升/下降沿等额外参数需通过其他命令单独设置（如 :SOUR{channel}:PULS:DCYC）。
        public void SetPulseWave(int channel, double freqHz, double ampVpp, double offsetV = 0, double phaseDeg = 0)
        {
            Write($"SOUR{channel}:APPL:PULS {freqHz},{ampVpp},{offsetV},{phaseDeg}");
        }


        //直流(DC)  只有偏移有效，频率和幅度占位（建议填1）。
        public bool SetDC(int channel, double offsetV)
        {
            return Write($"SOUR{channel}:APPL:DC 1,1,{offsetV}");  // 前两个参数占位，可任意
        }


        //任意波 – 频率输出模式(USER)   该模式通过频率控制波形输出，适合固定频率的任意波。
        public void SetArbFreqMode(int channel, double freqHz, double ampVpp, double offsetV = 0, double phaseDeg = 0)
        {
            Write($"SOUR{channel}:APPL:USER {freqHz},{ampVpp},{offsetV},{phaseDeg}");
        }

        //任意波 – 采样率输出模式(ARBitrary)  
        //采样率单位：Sa/s，不可同时设置频率。
        //波形数据需预先通过 :SOUR{ channel }:TRACE:DATA 命令下载到易失存储器。


        public void SetArbSampleMode(int channel, double sampleRate, double ampVpp, double offsetV = 0)
        {
            Write($"SOUR{channel}:APPL:ARB {sampleRate},{ampVpp},{offsetV}");
        }
        //谐波输出(HARMonic)  基波为正弦波，谐波次数、幅度、相位等需通过 :SOUR{channel}:HARMonic 子命令进一步配置。
        public void SetHarmonic(int channel, double baseFreqHz, double baseAmpVpp, double baseOffsetV = 0, double basePhaseDeg = 0)
        {
            Write($"SOUR{channel}:APPL:HARM {baseFreqHz},{baseAmpVpp},{baseOffsetV},{basePhaseDeg}");
        }

    }
}