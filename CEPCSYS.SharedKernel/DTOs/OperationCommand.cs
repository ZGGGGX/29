using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public class OperationCommand
    {
        public string HardwareId { get; set; }
        public CommunicationProtocolEnum HardwareProtocol { get; set; }
        public string OperationName { get; set; }
        public Dictionary<string, object> parameters { get; set; }

        public OperationCommand(string hardwareId, CommunicationProtocolEnum hardwareProtocol, string operationName,
            Dictionary<string, object> paras)
        {
            this.HardwareId = hardwareId;
            this.HardwareProtocol = hardwareProtocol;
            this.OperationName = operationName;
            this.parameters = paras;

        }
    }

    public class OperationResult
    {

        // 核心属性
        public object Success { get; set; }
        public object Data { get; set; }
        public string Message { get; set; }

        // 私有构造函数
        //private OperationResult(bool success, object data, string message, string errorCode, Exception ex)
        //{
        //    Success= success;
        //    Data= data;
        //    Message= message;
        //    ErrorCode= errorCode;
        //    Exception= ex;
        //}
        public OperationResult(object success, object data, string message)
        {
            Success = success;
            Data = data;
            Message = message;
            
        }


        // 工厂方法：成功
        public static OperationResult Ok(object data = null, string message = "操作成功")
        {
            return new OperationResult(true, data, message);
        }

        // 工厂方法：失败
        public static OperationResult Failure(string error/*, string errorCode = null, Exception ex = null*/)
        {
            return new OperationResult(false, null, error/*, errorCode, ex*/);
        }
    }
}
