
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using System.Collections.ObjectModel;

namespace CEPCSYS.Data.Core.Interfaces
{
    public interface ICNLog
    {
        public void Debug(string Message);
        public void Info(string Message);
        public void Warn(string Message);//非预期但可处理的情况
        public void Error(ErrorMessage error);//异常和失败
        public void Error(string Message);//异常和失败
        public void Error(Exception ex);
        public void Fatal(string Message);//严重-导致系统崩溃的问题

    }
}