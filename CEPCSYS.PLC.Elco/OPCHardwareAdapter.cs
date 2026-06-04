
using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using OpcUaHelper;


namespace CEPCSYS.PLC.Elco
{
    [HardwareAdapter("PLC_OPC")]
    public class OPCHardwareAdapter : IPLCHardwareAdapter
    {

        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public OPCHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }

       
        private OpcUaClient opcUaClient;
        private bool IsConnected { get; set; }
        public string Prefix = "|var|Elco Cortex Linux.Application.";


        public async Task<bool> Connect()
        {
            opcUaClient = new OpcUaClient();

            //if(TryOpenWithTimeout(opcUaClient, _hardwareModule.ConnectionString, 5000))
            //{
            //    IsConnected = true;
            //    return true;
            //}
            //else
            //{
            //    //_logger.Error(ex.Message);
            //    //_eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("PLC", ex.Message));
            //    IsConnected = false;
            //    return false;
            //}
            try
            {
                opcUaClient.AppConfig.TransportQuotas.OperationTimeout = 300; // 3秒操作超时
                opcUaClient.AppConfig.TransportQuotas.ChannelLifetime = 1000;  // 60秒通道生命周期
                opcUaClient.AppConfig.TransportQuotas.SecurityTokenLifetime = 1000; // 120秒安全令牌生命周期
                //await opcUaClient.ConnectServer("opc.tcp://192.168.0.30:4840");
                await opcUaClient.ConnectServer(_connectionString);

                IsConnected = true;
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message);
                ExMsg?.Invoke(this, new ExMsgEventArgs("OPC", ex.Message));
                IsConnected = false;
                return false;
            }
        }
        //public bool TryOpenWithTimeout(OpcUaClient opc,string serverUrl, int timeoutMilliseconds)
        //{
        //    try
        //    {
        //        var openTask = Task.Run(async() => {

        //            try
        //            {
        //                await opcUaClient.ConnectServer(serverUrl);
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.Error(ex);
        //                _eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("OPC", ex.Message));
        //            }
        //        });

        //        if (openTask.Wait(timeoutMilliseconds))
        //        {
        //            return true; // 成功完成
        //        }
        //        else
        //        {
        //            opcUaClient.Disconnect(); // 关闭连接
        //            return false; // 超时
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        _logger.Error(ex);
        //        _eventAggregator.GetEvent<ExceptionMessageEvent>().Publish(new ExceptionMessageEventArgs("OPC", ex.Message));
        //        return false;
        //    }

        //}

        public async Task<bool> Disconnect()
        {
            try
            {
                opcUaClient.Disconnect();
                IsConnected = false;
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("OPC", ex.Message));
                return false;
            }


        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public object ReadDB(string dBname, DataTypeEnum dataType)
        {
            // 1. 检查连接状态
            if (!IsConnected)
            {
                // 1、发布断开事件---adapter.Isconnected=false，更新UI；停止监控
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                return GetDefaultValue(dataType);
            }
            else
            {
                if (dBname != " ")
                {
                    try
                    {



                        string s = "|var|Elco Cortex Linux.Application." + dBname;
                        switch (dataType)
                        {

                            case DataTypeEnum.Bool:
                                //var val = opcUaClient.ReadNode<bool>($"ns=1;s={dBname}");
                                //var res1 = opcUaClient.ReadNode<bool>($"ns=1;s={Prefix}+{dBname}");
                                var res1 = opcUaClient.ReadNode<bool>($"ns=1;s={s}");
                                return Convert.ToBoolean(res1);


                            case DataTypeEnum.Int:
                                //var res2 = opcUaClient.ReadNode<short>($"ns=1;s={Prefix} +{dBname}");
                                var res2 = opcUaClient.ReadNode<short>($"ns=1;s={s}");
                                return Convert.ToInt16(res2);

                            case DataTypeEnum.Real:

                                //var res3 = opcUaClient.ReadNode<float>($"ns=1;s={Prefix}+{dBname}");
                                var res3 = opcUaClient.ReadNode<float>($"ns=1;s={s}");
                                return Convert.ToSingle(res3);

                            case DataTypeEnum.Word:
                                //var res4 = opcUaClient.ReadNode<ushort>($"ns=1;s={Prefix}+{dBname}");

                                var res4 = opcUaClient.ReadNode<ushort>($"ns=1;s={s}");
                                return Convert.ToUInt16(res4);

                            default:
                                _logger.Error($"opc不支持数据类型: {dataType}");
                                return GetDefaultValue(dataType);
                        }
                    }
                    catch (Exception ex)
                    {
                        //_logger.Error(ex.Message);
                        return GetDefaultValue(dataType);
                        //return -1;
                    }
                }
                else
                {
                    return GetDefaultValue(dataType);
                }
            }

            }
      


        public bool WriteDB(string dBname, object value, DataTypeEnum dataType)
        {
            // 1. 检查连接状态
            if (!IsConnected)
            {
                // 1、发布断开事件---adapter.Isconnected=false，更新UI；停止监控
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                return false;
            }
            else
            {
                try
                {
                    string s = "|var|Elco Cortex Linux.Application." + dBname;
                    switch (dataType)
                    {
                        case DataTypeEnum.Bool:
                            return opcUaClient.WriteNode<bool>($"ns=1;s={s}", Convert.ToBoolean(value));

                        case DataTypeEnum.Int:
                            return opcUaClient.WriteNode<short>($"ns=1;s={s}", Convert.ToInt16(value));

                        case DataTypeEnum.Real:
                            return opcUaClient.WriteNode<float>($"ns=1;s={s}", Convert.ToSingle(value));

                        case DataTypeEnum.Word:
                            return opcUaClient.WriteNode<ushort>($"ns=1;s={s}", Convert.ToUInt16(value));

                        default:
                            _logger.Error($"s7不支持数据类型: {dataType}");
                            return false;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(ex.Message);
                    return false;
                }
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
                _ => null                       // 其他类型返回null
            };
        }
    }
}
