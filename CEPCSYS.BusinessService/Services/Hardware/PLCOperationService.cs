using CEPCSYS.BusinessService.Interfaces.Hardware;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Enums;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Services.Hardware
{
    public class PLCOperationService:IPLCOperationService
    {

        IHardwareFactory _hardwareFactory;
        public IEventAggregator _eventAggregator;
        public PLCOperationService(IHardwareFactory hardwareFactory, IEventAggregator eventAggregator)
        {
            _hardwareFactory = hardwareFactory;
            _eventAggregator = eventAggregator;
        }
        public bool SendDB(string HardwareId,string hardwareAddrCode, object value, DataTypeEnum dataTypeEnum)
        {
            var adapter = _hardwareFactory.GetPLC(HardwareId);
            if (adapter != null)
            {
                try
                {
                    return adapter.WriteDB(hardwareAddrCode, value, dataTypeEnum);
                }
                catch (Exception)
                {
                    return false;
                }
            }
            return false;
        }

        public async Task<object> ReadDB(string HardwareId, string hardwareAddrCode, DataTypeEnum dataType, CancellationToken cancellationToken)
        {
            var adapter = _hardwareFactory.GetPLC(HardwareId);
            if (adapter != null)
            {
                //try
                //{
                //    return adapter.ReadDB(hardwareAddrCode, dataType);
                //}
                //catch (Exception)
                //{

                //    return -1;
                //}
                // 使用 Task.Run 将同步调用包装为异步，并传入 cancellationToken
                // 注意：需设置超时，避免无限等待
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(TimeSpan.FromSeconds(5)); // 超时时间根据实际情况调整

                try
                {
                    // 这里调用的是同步的 adapter.ReadDB，但通过 Task.Run 放到线程池执行
                    return await Task.Run(() => adapter.ReadDB(hardwareAddrCode, dataType), cts.Token);
                }
                catch (OperationCanceledException)
                {
                    // 取消或超时
                    throw; // 让上层处理
                }
                catch (Exception ex)
                {
                    // 其他异常，返回默认值或记录日志
                    return -1;
                }
            }
            return -1;
        }
    }
}
