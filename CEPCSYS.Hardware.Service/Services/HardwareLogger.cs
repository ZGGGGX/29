using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.Hardware.Core.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Service.Services
{
    public class HardwareLogger: IHardwareLogger
    {

        private readonly ICNLog _cnLog;

        public HardwareLogger(ICNLog cnLog)
        {
            _cnLog= cnLog;
        }


        public void Info(string message)
        {
            _cnLog.Info(message);
        }

        public void Error(string message)
        {
            _cnLog.Error(message);
        }
        public void Error(Exception ex)
        {
            _cnLog.Error(ex);
        }


        public void Warn(string message)
        {
            _cnLog.Warn(message);
        }
        public void Info(string hardwareName,string message)
        {
            _cnLog.Info($"{hardwareName}--{message}");
        }

        public void Error(string hardwareName,string message)
        {
            _cnLog.Error($"{hardwareName}--{message}");
        }
        public void Error(string hardwareName,Exception ex )
        {
            _cnLog.Error($"{hardwareName}--{ex}");
        }


        public void Warn(string hardwareName,string message)
        {
            _cnLog.Warn($"{hardwareName}--{message}");
        }
    }
}
