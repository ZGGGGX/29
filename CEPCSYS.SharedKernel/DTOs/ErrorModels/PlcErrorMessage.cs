using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.ErrorModels
{
    public class PlcErrorMessage
    {
        //寄存器地址
        public string RegisterPosition {  get; set; }
        //二进制位置
        public int BitPosition { get; set; }

        //错误码
        public string ErrorCode { get; set; }
        //错误类型
        public string ErrorType {  get; set; }

        //错误信息
        public string Message { get; set; }

        //解决方案
        public string Solution { get; set; }
    }
}
