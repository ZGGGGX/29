
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.Events;
using Prism.Events;
using System.Collections.Concurrent;

using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.Data.Core.Interfaces;

namespace CEPCSYS.Data.Service.Services
{
    public class ErrorManagerService : IErrorManagerService
    {


        private IDataHelperService _dataHelperService;

        public enum ErrorSource { PLC, CNC, Soft, Piezo }

        private readonly IEventAggregator _eventAggregator;

        public MachineConfig _CurMachine { get; set; }
        public ErrorMessageConfig _ErrorMessageConfig;

        private ConcurrentDictionary<ErrorSource, ConcurrentQueue<ErrorMessage>> _buffers;//每个错误源分配独立缓冲区
        //private DispatcherTimer _mergeTimer;//定时批量合并
        public LinkedList<ErrorMessage> _unHandleAllErrorList { get; set; }//最终合并的总链表
        private readonly object _listLock = new object();
        public ErrorManagerService(IDataHelperService dataHelperService, IEventAggregator eventAggregator)
        {

            _dataHelperService = dataHelperService;
            _eventAggregator = eventAggregator;
            #region 新方案

            //[ErrorSource.plc ,ConcurrentQueue<ErrorMessage>()]
            _buffers = new ConcurrentDictionary<ErrorSource, ConcurrentQueue<ErrorMessage>>();
            foreach (ErrorSource source in Enum.GetValues(typeof(ErrorSource)))
            {
                _buffers.TryAdd(source, new ConcurrentQueue<ErrorMessage>());
            }

            _unHandleAllErrorList = new LinkedList<ErrorMessage>();

            // 订阅所有硬件事件，但统一调用合并逻辑
            _eventAggregator.GetEvent<PlcDataUpdateEvent>().Subscribe(() => HandleErrors(ErrorSource.PLC));
            _eventAggregator.GetEvent<CNCDataUpdateEvent>().Subscribe(() => HandleErrors(ErrorSource.CNC));
            _eventAggregator.GetEvent<SoftDataUpdateEvent>().Subscribe(() => HandleErrors(ErrorSource.Soft));

            #endregion


            InitErrorMessageConfig();

        }

        #region 新方案
        private bool _isTimerInitialized = false;
        private System.Timers.Timer _mergeTimer; // 使用 System.Timers.Timer
        private readonly object _timerLock = new object();
        private void InitializeMergeTimer()
        {
            lock (_timerLock)
            {
                if (_mergeTimer == null)
                {
                    _mergeTimer = new System.Timers.Timer(1000); // 200ms间隔
                    _mergeTimer.AutoReset = true;  // 设置为重复触发
                    _mergeTimer.Elapsed += MergeAllErrors; // 绑定事件
                    _mergeTimer.Start();  // 启动计时器
                }
            }
        }

        private void HandleErrors(ErrorSource source)
        {
            // 1. 根据来源选择缓冲区
            var buffer = _buffers[source];

            // 2. 无锁写入错误
            switch (source)
            {
                case ErrorSource.PLC:
                    S7ErrorHandle(buffer); // 传入专属缓冲区
                    break;
                case ErrorSource.CNC:
                    CNCErrorHandle(buffer);
                    break;
            }

            // 3. 触发合并事件来批量处理错误
            InitializeMergeTimer();

        }


        private void MergeAllErrors(object sender, EventArgs e)
        {
            //1、创建新链表
            //LinkedList<ErrorMessage> _unHandleAllErrorList = new LinkedList<ErrorMessage>();
            _unHandleAllErrorList.Clear();
            lock (_listLock)
            {
                //2、把缓冲区的错误合并 
                foreach (var error in _buffers.Values.SelectMany(buffer => buffer))
                {
                    _unHandleAllErrorList.AddLast(error);
                }

            }

            // 3. 统一通知UI
            _eventAggregator.GetEvent<CommonErrorUpdatedEvent>().Publish(_unHandleAllErrorList);
            //_unHandleAllErrorList.Clear();  
            //_eventAggregator.GetEvent<CommonErrorUpdatedEvent>().Publish(GetUnhandleErrorList());
        }
        #endregion
        #region 新错误---具体处理逻辑

        private void S7ErrorHandle(ConcurrentQueue<ErrorMessage> targetBuffer)
        {
            //1、获取西门子错误DB块，解析错误值
            Parallel.ForEach(_CurMachine.AllErrorMsgAddrDatas.PlcAlarmErrAddrDatas, addr =>
            {
                try
                {
                    //1.1先获取当前addr的CurrentValue
                    //var number = _dataHelperService.JsonElementConvertTo<int>(addr.CurrentValue);
                    var number = Convert.ToInt16(addr.CurrentValue);
                    //1.2把addr的int16值 转化为2进制，看哪一位是1
                    string binary16str = Convert.ToString(number, 2).PadLeft(16, '0');
                    ushort binaryNum = Convert.ToUInt16(binary16str, 2);

                    for (int i = 0; i < 16; i++)
                    {

                        if ((number & (1 << i)) != 0) // 检查第i位是否为1
                        {
                            //2、（addr.HardwareAddrCode ,  第几位）获取该条错误信息
                            var error = _ErrorMessageConfig.PlcErrorMsg.FirstOrDefault(x => x.RegisterPosition == addr.HardwareAddrCode && x.BitPosition == i);

                            if (error != null)
                            {
                                // 3. 克隆错误对象（避免修改原始配置）
                                var newError = new ErrorMessage
                                {
                                    ErrorCode = error.ErrorCode,
                                    ErrorType = error.ErrorType,
                                    Message = error.Message,
                                    Solution = error.Solution,
                                    Timestamp = DateTime.Now // 更新发生时间
                                };

                                //3、把这个错误加入当前错误链表
                                targetBuffer.Enqueue(newError);
                                //4、日志
                                //_logger.Error(error.Message);
                            }
                            else
                            {

                            }
                        }

                    }
                }
                catch (Exception)
                {

                    throw;
                }
            });
        }

        public void CNCErrorHandle(ConcurrentQueue<ErrorMessage> targetBuffer)
        {
            targetBuffer.Clear();
            //1、从Machine.json读取CNCErrAddrDatas
            string rawMessage = _CurMachine.AllErrorMsgAddrDatas.CNCErrAddrDatas;
            if (rawMessage != null && rawMessage != "")
            {
                var newError = new ErrorMessage
                {
                    ErrorCode = "CNC错误",
                    ErrorType = "Lynuc内部报错",
                    Message = rawMessage,
                    Solution = "查看对应手册解决",
                    Timestamp = DateTime.Now // 更新发生时间
                };
                //把该条错误信息加入缓冲区
                targetBuffer.Enqueue(newError);
            }
        }

       

        #endregion





        #region 提供给外部的


        //外部获得未处理的错误列表
        public LinkedList<ErrorMessage> GetUnhandleErrorList()
        {
            lock (_listLock)
            {
                // 返回一个新的LinkedList，包含当前所有元素的副本
                return new LinkedList<ErrorMessage>(_unHandleAllErrorList);
            }

        }

        //获取错误个数
        public int GetUnhandleErrorCount()
        {
            return _unHandleAllErrorList.Count;
        }
        //获取最新的错误信息
        public string GetLatestErrorMsg()
        {
            return _unHandleAllErrorList.LastOrDefault()?.Message ?? string.Empty;
        }

        #endregion
        private async Task InitErrorMessageConfig()
        {
            _CurMachine = _dataHelperService.GetMachineConfig();
            _ErrorMessageConfig = _dataHelperService.GetErrorMessageConfig();
        }
    }
}
