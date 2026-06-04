using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using NModbus;

using System.IO.Ports;


namespace CEPCSYS.Heat.THKA
{
    [HardwareAdapter("Heat_THKA")]
    public class THKAHardwareAdapter : IHeatHardwareAdapter
    {

        //标准Modbus
        private IModbusMaster _modbusMaster;
        private SerialPort _serialPort;
        private ModbusFactory _modbusFactory;
        private readonly byte _slaveId;


        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public THKAHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
            _modbusFactory = new ModbusFactory();
            _slaveId = 1;
        }


        public bool IsConnected => _serialPort?.IsOpen == true;
        #region 连接/断开


        public async Task<bool> Connect()
        {
            try
            {
                _serialPort = new SerialPort()
                {
                    PortName = _connectionString,
                    BaudRate = 9600,
                    Parity = Parity.None,
                    StopBits = StopBits.One,
                    DataBits = 8,
                    //设置超时时间
                    ReadTimeout = 2000,
                    WriteTimeout = 1000
                };
                _serialPort.Open();
                NModbus.Serial.SerialPortAdapter serialPortAdapter = new NModbus.Serial.SerialPortAdapter(_serialPort);
                _modbusMaster = _modbusFactory.CreateRtuMaster(serialPortAdapter);
                return IsConnected;
                //try
                //{
                //    _modbusMaster.ReadHoldingRegisters(_slaveId, 0, (ushort)0);
                //    return IsConnected;
                //}
                //catch (Exception ex)
                //{
                //    _serialPort.Close();
                //    return IsConnected;
                //}

            }
            catch (Exception ex)
            {
                _logger.Error("加热-THAK", ex);
                //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("多路温控仪", ex.Message));
                return false;
            }
        }

        public async Task<bool> Disconnect()
        {
            if (!IsConnected)
                return true;
            try
            {
                _serialPort?.Close();
                _modbusMaster = null;
                _logger.Info("加热-THAK", "多路温控仪断开连接成功");
                //_eventAggregator.GetEvent<HardwareStateUpdateEvent>().Publish(new StateArgs(false, _hardwareModule));
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error("加热-THAK", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("加热-THAK", ex.Message));
                return false;
            }

        }

        #endregion

        //根据功能码选择具体的操作

        public async Task<ushort[]> ReadAsync(ushort Channel, byte functionCode)
        {
            ushort[] res = Array.Empty<ushort>();
            if (!IsConnected)
            {

                // 发布断开事件---停止监控，删除adapter
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return res;
            }
            else
            {
                try
                {
                    switch (functionCode)
                    {
                        case 3: //读取（多个）保持寄存器
                            return await ReadHoldingRegistersAsync(Channel, 1);
                        case 4:// 读取（多个）输入寄存器
                            return await ReadInputRegistersAsync(Channel, 1);
                        default:
                            _logger.Error("加热-THAK", $"不支持的读功能码: {functionCode}");
                            return res;
                    }
                }
                catch (Exception ex)
                {

                    _logger.Error("加热-THAK", ex);
                    //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("多路温控仪", ex.Message));

                    return res;
                }

            }


        }
        public async Task<bool> WriteAsync(ushort Channel, ushort[] value, byte functionCode)
        {
            if (!IsConnected)
            {

                // 发布断开事件---停止监控，删除adapter
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                return false;
            }
            else
            {
                try
                {
                    switch (functionCode)
                    {
                        case 6: //写单个寄存器
                            return await WriteSingleRegisterAsync(Channel, value[0]);
                        default:
                            _logger.Error("加热-THAK", $"不支持的写功能码: {functionCode}");
                            return false;
                    }
                }
                catch (Exception ex)
                {

                    _logger.Error("加热-THAK", "WriteAsync函数异常");
                    //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("多路温控仪", ex.Message));
                    return false;
                }

            }

        }

        #region 读操作
        //------------------------ 读操作 ------------------------

        /// <summary>
        /// 读取保持寄存器（功能码0x03）
        /// </summary>
        /// <param name="startAddress">起始地址（通道的起始地址 0 1 2 3 4 5）</param>
        /// <param name="numberOfPoints">读取几个寄存器</param>
        public async Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort numberOfPoints)
        {
            ushort[] res = Array.Empty<ushort>();
            try
            {

                return await _modbusMaster.ReadHoldingRegistersAsync(_slaveId, startAddress, numberOfPoints);
            }
            catch (Exception ex)
            {
                _logger.Error("加热-THAK", "ReadHoldingRegistersAsync 03 函数异常");
                _logger.Error("加热-THAK", ex);
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();
                //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("多路温控仪", ex.Message));
                return res;
            }
        }


        /// <summary>
        /// 读取输入寄存器（功能码0x04）
        /// </summary>
        public async Task<ushort[]> ReadInputRegistersAsync(ushort startAddress, ushort numberOfPoints)
        {
            ushort[] res = Array.Empty<ushort>();
            try
            {
                return await _modbusMaster.ReadInputRegistersAsync(_slaveId, startAddress, numberOfPoints);
            }
            catch (Exception ex)
            {
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();
                _logger.Error("加热-THAK", "ReadHoldingRegistersAsync 04 函数异常");
                _logger.Error("加热-THAK", ex);
                return res;
            }
        }




        #endregion

        #region 写操作
        /// <summary>
        /// 写入单个寄存器（功能码0x06）
        /// </summary>
        public async Task<bool> WriteSingleRegisterAsync(ushort registerAddress, ushort value)
        {
            try
            {
                //await _modbusMaster.WriteSingleRegisterAsync(_slaveId, registerAddress, (ushort)1070);
                await _modbusMaster.WriteSingleRegisterAsync(_slaveId, registerAddress, (ushort)value);
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error("加热-THAK", "WriteSingleRegisterAsync 06 函数异常");
                _logger.Error("加热-THAK", ex);
                //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("多路温控仪", ex.Message));
                return false;
            }
        }
        #endregion



        public void Dispose()
        {
            _modbusMaster?.Dispose();
            _serialPort?.Dispose();
        }
    }
}