using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Events;
using tscmcnet;

namespace CEPCSYS.LaserRanger.CCS
{
    [HardwareAdapter("LaserRanger_CCS")]
    public class CCSHardwareAdapter : ILaserRangerHardwareAdapter
    {


        public event EventHandler<ExMsgEventArgs> ExMsg;
        public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
        public string _hardwareId;
        public string _connectionString;
        public IHardwareLogger _logger;
        public CCSHardwareAdapter(string HardwareId, string ConnectionString, IHardwareLogger logger)
        {
            _hardwareId = HardwareId;
            _connectionString = ConnectionString;
            _logger = logger;
        }

        // 初始化参数
        TSCMCAPINET tscm = new TSCMCAPINET();
        const int controllerId = 0;
        const int sensorId = 1;
        string deviceIp = "192.168.0.10"; // 设备IP
        int destPort = 8001;
        bool ret = false;

        public async Task<bool> Connect()
        {
            try
            {
                tscm.SetConnectionType(CONNECTION_TYPE.ETHERNET);
                int localPort = 8001;
                tscm.SetUdpPort(localPort);
                ret = tscm.SetDestUdpEndPoint(_connectionString, destPort);
                tscm.OpenConnectionPort();
                ERRCODE err = tscm.SetConnectionOn(controllerId);
                if (err == ERRCODE.OK)
                {
                    ret = true;
                }
                else
                {
                    ret = false;
                }

                return ret;

            }
            catch (Exception ex)
            {
                _logger.Error("激光-CCS", $"CCSHardwareAdapter连接异常：{ex.Message}");
                return false;
            }

        }

        public Task<bool> Disconnect()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 配置峰值检测核心参数(峰高阈值、锐度阈值)
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="sensor">传感器ID</param>
        /// <param name="peak_Detection">峰值检测参数结构体</param>
        /// <returns></returns>
        public ERRCODE SetConfigPeakDetection(PeakDetection peak_Detection)
        {
            return tscm.SetConfigPeakDetection(controllerId, sensorId, peak_Detection);
        }




        /// <summary>
        /// 读取当前峰值检测配置（验证是否设置成功）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="sensor">传感器ID</param>
        /// <param name="peak_Detection">峰值检测参数结构体</param>
        /// <returns></returns>
        public ERRCODE GetConfigPeakDetection(ref PeakDetection peak_Detection)
        {

            return tscm.GetConfigPeakDetection(controllerId, sensorId, ref peak_Detection);

        }


        /// <summary>
        /// 配置峰值位置选择规则（如选第一个峰值、最大峰值等）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="sensor">传感器ID</param>
        /// <param name="peak_Selection">峰值选择枚举</param>
        /// <returns></returns>
        public ERRCODE SetConfigPeakSelection(PeakSelection peak_Selection)
        {

            return tscm.SetConfigPeakSelection(controllerId, sensorId, peak_Selection);
        }

        /// <summary>
        /// 读取峰值位置选择配置
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="sensor">传感器ID</param>
        /// <param name="peak_Selection">峰值选择枚举</param>
        /// <returns></returns>
        public ERRCODE GetConfigPeakSelection(ref PeakSelection peak_Selection)
        {

            return tscm.GetConfigPeakSelection(controllerId, sensorId, ref peak_Selection);

        }


        /// <summary>
        /// 读取峰值位置选择配置
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="sensor">传感器ID</param>
        /// <param name="peak_Selection">峰值选择枚举</param>
        /// <returns></returns>
        public ERRCODE TransferAllData(ref double[] data, int maxLength)
        {

            return tscm.TransferAllData(ref data, maxLength);

        }



        /// <summary>
        /// 实时获取峰值位置（像素坐标，可选验证用）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="sensor">传感器ID</param>
        /// <param name="peakPosBuf">峰值位置数组</param>
        /// <returns></returns>
        public ERRCODE GetExposurePeakPosition(ref int[] peakPosBuf)
        {
            return tscm.GetExposurePeakPosition(controllerId, sensorId, ref peakPosBuf);
        }


        /// <summary>
        /// 设置测量模式（如距离 / 厚度 / 双峰值测量等）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="measure_mode">测量模式枚举</param>
        /// <returns></returns>
        public ERRCODE SetConfigMeasurementMode(MEASUREMODE measure_mode)
        {
            return tscm.SetConfigMeasurementMode(controllerId, measure_mode);

        }

        /// <summary>
        /// 读取当前测量模式（验证配置）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="measure_mode">测量模式枚举</param>
        /// <returns></returns>
        public ERRCODE GetConfigMeasurementMode(ref MEASUREMODE measure_mode)
        {
            return tscm.GetConfigMeasurementMode(controllerId, ref measure_mode);
        }



        /// <summary>
        /// 启动数据输出（测量前必须调用）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <returns></returns>
        public ERRCODE SetDataOutputOn()
        {
            return tscm.SetDataOutputOn(controllerId);
        }



        public ERRCODE SetConfigExternalTrigger(ExternalTrigger et)
        {

            return tscm.SetConfigExternalTrigger(controllerId, et);
        }



        /// <summary>
        /// 	停止数据输出（程序结束时调用）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <returns></returns>
        public ERRCODE SETDataOutputOff()
        {
            return tscm.SetDataOutputOff(controllerId);
        }




        /// <summary>
        /// 同步获取核心测量值（推荐优先使用）
        /// </summary>
        /// <param name="controller">控制器ID</param>
        /// <param name="sensor">传感器ID</param>
        /// <param name="distance">距离</param>
        /// <param name="thinkness">厚度</param>
        /// <param name="peak_height">实时峰高</param>
        /// <param name="intensity">光强</param>
        /// <param name="exptim">曝光时间</param>
        /// <returns></returns>
        public ERRCODE GetCurrentSensorDataValue(ref double distance, ref double thinkness, ref double peak_height, ref double intensity, ref double exptim)
        {

            return tscm.GetCurrentSensorDataValue(controllerId, sensorId, ref distance, ref thinkness, ref peak_height, ref intensity, ref exptim);
        }


        public ERRCODE SetZero()
        {

            return tscm.ResetZero(controllerId, sensorId);
        }

        internal ERRCODE ResetTimeStamp()
        {
            return tscm.ResetTimeStamp(controllerId);
        }
    }

    // 辅助工具类：IP地址转换为IPAddr结构体
    public static class IpHelper
    {
        public static IPAddr ConvertToIpAddr(string ip)
        {
            string[] parts = ip.Split('.');
            if (parts.Length != 4)
                throw new ArgumentException("无效IP地址");

            IPAddr ipAddr = new IPAddr();
            ipAddr.c1 = byte.Parse(parts[0]);
            ipAddr.c2 = byte.Parse(parts[1]);
            ipAddr.c3 = byte.Parse(parts[2]);
            ipAddr.c4 = byte.Parse(parts[3]);
            return ipAddr;
        }

    }







}