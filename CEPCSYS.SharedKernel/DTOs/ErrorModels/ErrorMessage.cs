namespace CEPCSYS.SharedKernel.DTOs.ErrorModels
{
    //错误事件参数类
    public class ErrorMessage
    {
        //错误码  
        public string ErrorCode { get; set; }
        //类型---根据错误码判断
        public string ErrorType { get; set; }
        //故障详情
        public string Message { get; set; }
        //解决方案
        public string Solution { get; set; }

        //发生时间
        public DateTime Timestamp { get; set; }

    }


}
