
using CEPCSYS.SharedKernel.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    /// <summary>
    /// 硬件适配器接口---连接硬件设备并提供通信能力
    /// </summary>
    public interface IHardwareAdapter : IDisposable      //IDisposable用于资源释放
    {
        //连接、断开连接方法
        Task<bool> Connect();
        Task<bool> Disconnect();
        event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;
    }
}
