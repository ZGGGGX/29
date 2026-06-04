using CEPCSYS.SharedKernel.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface ICNCHardwareAdapter : IHardwareAdapter
    {
        string GetErrormessage();
        bool SelectMode(LynucModeEnum modeEnum);
        double ReadMacro(string adress);
        bool WriteMacro(string adress, double value);
        double GetMode();
        bool WriteStr(string gcode);
        Task<bool> UpLoadFile(string filePath);
    }
}
