using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using S7.Net;
using System.Text.RegularExpressions;


namespace CEPCSYS.PLC.Siemens
{

    [HardwareAdapter("PLC_S7")]
    public class S7HardwareAdapter : IPLCHardwareAdapter
    {

        private Plc _plc; // 使用S7.Net库的西门子PLC连接对象

        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        public string _hardwareId;
        public string _connectionString;
        private IHardwareLogger _logger;
        public S7HardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger hardwareLogger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = hardwareLogger;
        }
        #region 连接/断开

        public async Task<bool> Connect()
        {

            _plc = new Plc(CpuType.S71200, _connectionString, 0, 1);

            if (!TryOpenWithTimeout(_plc, 500)) // 4秒超时
            {
                return false;
            }
            else
            {
                return _plc.IsConnected;
            }

        }


        public bool TryOpenWithTimeout(Plc plc, int timeoutMilliseconds)
        {
            try
            {
                var openTask = Task.Run(() => {

                    try
                    {
                        plc.Open();
                    }
                    catch (Exception ex)
                    {
                        _logger.Error("西门子", ex);
                        ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));

                    }
                });

                if (openTask.Wait(timeoutMilliseconds))
                {
                    return true; // 成功完成
                }
                else
                {
                    plc.Close(); // 关闭连接
                    return false; // 超时
                }
            }
            catch (Exception ex)
            {
                //_plc.Close();//超时关闭
                _logger.Error("西门子", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));

                return false;
            }

        }


        public async Task<bool> Disconnect()
        {
            if (!_plc.IsConnected)
                return true;

            try
            {
                _plc.Close();
                _logger.Info("西门子", "PLC断开连接成功");
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error("西门子", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                return false;
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        #endregion





        #region ReadDB

        public object ReadDB(string dBname, DataTypeEnum dataType)
        {
            // 1. 检查连接状态
            if (!_plc.IsConnected)
            {
                // 1、发布断开事件---adapter.Isconnected=false，更新UI；停止监控
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                return GetDefaultValue(dataType);
            }
            else
            {
                //2、硬件连接
                try
                {
                    switch (dataType)
                    {
                        case DataTypeEnum.Bool:
                            try
                            {
                                //var res = (0,0,0);
                                if (ExtractPlcAddressNumbers(dBname, out var res))
                                {
                                    var res1 = _plc.Read(S7.Net.DataType.DataBlock, res.dbNumber, res.byteOffset, VarType.Bit, 1, (byte)res.bitOffset);
                                    //return (bool)_plc.Read(dBname);
                                    return Convert.ToBoolean(res1);
                                }
                                else
                                {
                                    //返回默认值
                                    return false;
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);
                                //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("西门子", ex.Message));
                                return GetDefaultValue(dataType);
                            }
                        case DataTypeEnum.Int:
                            try
                            {
                                //"DB4.DBW4.0"
                                //var res2 = _plc.Read(S7.Net.DataType.DataBlock, 4, 4, VarType.Int, 1, (byte)0);
                                //var x=Convert.ToInt16(res2);
                                if (ExtractPlcAddressNumbers(dBname, out var res))
                                {
                                    var res1 = _plc.Read(S7.Net.DataType.DataBlock, res.dbNumber, res.byteOffset, VarType.Int, 1, (byte)res.bitOffset);
                                    return Convert.ToInt16(res1);
                                }
                                else
                                {
                                    return 0;
                                }

                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);
                                ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                                return GetDefaultValue(dataType);

                            }
                        case DataTypeEnum.Real:
                            try
                            {
                                if (ExtractPlcAddressNumbers(dBname, out var res))
                                {
                                    var res1 = _plc.Read(S7.Net.DataType.DataBlock, res.dbNumber, res.byteOffset, VarType.Real, 1, (byte)res.bitOffset);
                                    //DB编号=12, 字节偏移=8, 位偏移=0
                                    //var res = _plc.Read(S7.Net.DataType.DataBlock, 12, 8, VarType.Real, 1,0);
                                    //_plc.Read("DB12.DBD8.0");

                                    return Convert.ToSingle(res1);
                                }
                                else
                                {
                                    return 0;
                                }

                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);

                                return GetDefaultValue(dataType);
                            }
                        case DataTypeEnum.Word:

                            try
                            {
                                if (ExtractPlcAddressNumbers(dBname, out var res))
                                {
                                    var res1 = _plc.Read(S7.Net.DataType.DataBlock, res.dbNumber, res.byteOffset, VarType.Word, 1, (byte)res.bitOffset);
                                    return Convert.ToUInt16(res1);
                                }
                                else
                                {
                                    return 0;
                                }

                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);

                                return GetDefaultValue(dataType);
                            }
                        default:
                            _logger.Error("西门子", $"s7不支持数据类型: {dataType}");
                            return GetDefaultValue(dataType);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("西门子", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                    return GetDefaultValue(dataType);
                }


            }



        }
        #endregion

        #region WriteDB
        public bool WriteDB(string dBname, object value, DataTypeEnum dataType)
        {

            if (!_plc.IsConnected)
            {

                // 发布断开事件---停止监控，删除adapter
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return false;
            }
            else
            {
                try
                {
                    switch (dataType)
                    {
                        case DataTypeEnum.Bool:
                            try
                            {
                                _plc.Write(dBname, Convert.ToBoolean(value));
                                return true;
                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);
                                ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                                return false;
                            }
                        case DataTypeEnum.Int:
                            try
                            {
                                _plc.Write(dBname, Convert.ToInt16(value));
                                return true;
                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);
                                ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                                return false;
                            }
                        case DataTypeEnum.Real:
                            try
                            {
                                _plc.Write(dBname, Convert.ToSingle(value));
                                return true;
                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);
                                ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                                return false;
                            }
                        case DataTypeEnum.DInt:
                            try
                            {
                                _plc.Write(dBname, Convert.ToInt32(value));
                                return true;
                            }
                            catch (Exception ex)
                            {
                                _logger.Error("西门子", ex);
                                ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                                return false;
                            }
                        default:
                            _logger.Error("西门子", $"s7不支持写入的数据类型: {dataType}");
                            return false;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("西门子", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("西门子", ex.Message));
                    return false;
                }
            }



        }
        #endregion
        #region Helper

        public static bool ExtractPlcAddressNumbers(string address, out (int dbNumber, int byteOffset, int bitOffset) result)
        {

            // 正则表达式匹配格式：DBX.Y.Z 或 DBX.ABCY.Z
            var match = Regex.Match(address, @"DB(\d+)\.([A-Za-z]*)(\d+)\.(\d+)");

            if (!match.Success || match.Groups.Count < 5)
            {
                //throw new ArgumentException($"无效的PLC地址格式: {address}");
                result = default;
                return false;
            }
            else
            {

                int dbNumber = int.Parse(match.Groups[1].Value);      // 第一个数字：DB编号
                int byteOffset = int.Parse(match.Groups[3].Value);    // 第二个数字：字节偏移
                int bitOffset = int.Parse(match.Groups[4].Value);     // 第三个数字：位偏移

                result = (dbNumber, byteOffset, bitOffset);
                return true;
            }
        }

        // 根据数据类型返回对应的默认值
        private object GetDefaultValue(DataTypeEnum dataType)
        {
            return dataType switch
            {
                DataTypeEnum.Bool => false,     // bool类型默认false
                DataTypeEnum.Int => 0,          // int类型默认0
                DataTypeEnum.Real => 0.0,       // float/double默认0.0
                DataTypeEnum.Word => 0,
                _ => null                       // 其他类型返回null
            };
        }


        #endregion
    }
}