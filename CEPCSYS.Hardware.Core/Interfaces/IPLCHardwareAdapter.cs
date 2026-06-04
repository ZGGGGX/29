
using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IPLCHardwareAdapter:IHardwareAdapter
    {

        //event EventHandler<ExMsgEventArgs> ExMsg;
        //Task<bool> UpLoadFile(string filePath);
        object ReadDB(string dBname, DataTypeEnum dataType);
        bool WriteDB(string dBname, object value, DataTypeEnum dataType);
    }
}
