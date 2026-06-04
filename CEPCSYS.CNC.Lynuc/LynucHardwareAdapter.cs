using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.CNC.Lynuc
{
    [HardwareAdapter("CNC_Lynuc")]
    public class LynucHardwareAdapter : LynucDriveBase, ICNCHardwareAdapter
    {

        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

        private static readonly object _Lock = new object();
        public bool IsConnected { get; set; }
        public int nHandle { get; set; } = -999;


        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public LynucHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }



        #region 连接/断开
        public async Task<bool> Connect()
        {

            try
            {
                var result = remote_new_connect(_connectionString);//ip
                nHandle = result;
                string state = Enum.GetName(typeof(LynucState), result);
                if (state == "成功")
                {
                    IsConnected = true;
                    return true;
                }
                else
                {
                    IsConnected = false;
                    return false;
                }

            }
            catch (Exception ex)
            {
                _logger.Error("Lynuc", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                IsConnected = false;
                return false;
            }

        }

        public async Task<bool> Disconnect()
        {
            try
            {

                if (nHandle != 0)
                {
                    //异常
                    var state = Enum.GetName(typeof(LynucState), -3);
                    _logger.Error("Lynuc", "Lynuc断开连接失败");
                    return false;

                }
                remote_close(nHandle);
                _logger.Info("Lynuc", "Lynuc断开连接成功");
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                return true;

            }
            catch (Exception ex)
            {
                _logger.Error("Lynuc", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                return false;
            }
        }

        #endregion



        public void Dispose()
        {
            throw new NotImplementedException();
        }


        #region 文件处理
        public async Task<bool> UpLoadFile(string filePath)
        {
            try
            {
                if (!HeartBeat())
                {
                    return false;
                }


                if (remote_connect_status(nHandle) == 0)
                {
                    //0 连接且返回 ，-1无错误 ，-2未建立连接 ，-6发送失败，-7接受失败s
                    Task<int> task = Task.Run(() =>
                    {
                        var res = remote_upload_file(nHandle, filePath, 1005);
                        return res;
                    });

                    var res = await task;

                    if (res == 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.Error("Lynuc", ex);
                ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                return false;
            }


        }
        #endregion
        public bool HeartBeat()
        {
            lock (_Lock)
            {
                try
                {
                    if (remote_connect_status(nHandle) == 0)
                    {
                        return true;
                    }
                    _logger.Error("Lynuc", "Lynuc已经断开连接");
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return false;
                }
                catch (Exception ex)
                {
                    _logger.Error("Lynuc", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                    return false;
                }

            }

        }

        /// 获得错误信息
        public string GetErrormessage()
        {
            lock (_Lock)
            {
                try
                {
                    if (!HeartBeat())
                    {
                        return "CNC未连接";
                    }
                    StringBuilder strValue = new StringBuilder(1024);
                    string message = "";

                    if (remote_connect_status(nHandle) == 0)
                    {
                        //0 连接且返回 ，-1无错误 ，-2未建立连接 ，-6发送失败，-7接受失败s
                        var s = remote_get_errormessage(nHandle, strValue);


                        message = strValue.ToString();
                        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                        byte[] gbkBytes = Encoding.GetEncoding("GBK").GetBytes(message);

                        //Encoding gbkEncoding = Encoding.GetEncoding("GBK");
                        //byte[] gbkBytes = gbkEncoding.GetBytes(message);
                        Encoding utf8Encoding = Encoding.UTF8;
                        string utf8String = utf8Encoding.GetString(gbkBytes);
                        return utf8String;

                    }
                    return message;
                }
                catch (Exception ex)
                {
                    _logger.Error("Lynuc", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                    return "获取Lynuc错误信息异常";
                }

            }
        }

        public bool SelectMode(LynucModeEnum modeEnum)
        {
            lock (_Lock)
            {
                try
                {
                    if (!HeartBeat())
                    {
                        _logger.Error("Lynuc", "Lynuc未连接");
                        return false;
                    }
                    if (WriteMacro("1060", ((double)modeEnum)))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    _logger.Error("Lynuc", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                    return false;
                }

            }
        }
        public double GetMode()
        {
            lock (_Lock)
            {
                try
                {
                    if (!HeartBeat())
                    {
                        _logger.Error("Lynuc", "Lynuc未连接");
                        return -1;
                    }
                    else
                    {
                        return ReadMacro("1061");
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("Lynuc", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                    return -1;
                }
            }

        }



        //读取宏地址的值
        public double ReadMacro(string adress)
        {
            if (IsConnected)
            {
                lock (_Lock)
                {
                    try
                    {

                        adress = adress.Replace("#", "");
                        double value = 0;
                        remote_read_macro_p(nHandle, Convert.ToInt32(adress), ref value);
                        return value;
                    }
                    catch (Exception ex)
                    {
                        _logger.Error("Lynuc", ex);
                        ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                        throw new Exception(ex.Message);
                    }

                }
            }
            else
            {
                ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));

                return -1;
            }

        }



        //往宏地址写入值
        public bool WriteMacro(string adress, double value)
        {
            lock (_Lock)
            {
                try
                {
                    adress = adress.Replace("#", "");
                    var res = remote_write_macro(nHandle, Convert.ToInt32(adress), value);
                    if (res == 0)
                    {
                        return true;
                    }
                    else
                    {
                        _logger.Error("Lynuc", GetErrorMsg(res));
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("Lynuc", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                    return false;
                }
            }
        }


        public bool WriteStr(string gcode)
        {
            lock (_Lock)
            {
                try
                {

                    int res = remote_run_string(nHandle, 1, gcode);
                    if (res == 0)
                    {
                        return true;
                    }
                    else
                    {
                        _logger.Error("Lynuc", GetErrorMsg(res));
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error("Lynuc", ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs("Lynuc", ex.Message));
                    return false;
                }
            }
        }
        private string GetErrorMsg(int n)
        {
            switch (n)
            {
                case 0:

                    return "成功";
                case -1:
                    return "断开连接";

                case -2:
                    return "未建立连接";
                case -6:
                    return "发送失败";
                case -7:
                    return "接收失败";
                case -8:
                    return "通道错误";
                case -9:
                    return "数据长度超过缓存大小";
                default:
                    return "未知";
            }
        }
    }
}