using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IHardwareLogger
    {
        void Info(string hardwareName,string message);
        void Error(string hardwareName,string message);
        void Error(string hardwareName,Exception ex);
        void Warn(string hardwareName,string message);
        void Info( string message);
        void Error(string message);
        void Error(Exception ex);
        void Warn(string message);
    }
}
