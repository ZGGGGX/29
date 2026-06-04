using CEPCSYS.SharedKernel.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces.Hardware
{
    public interface ICNCOperationService
    {
        double GetMode(string HardwareId);
        public bool CNCModeSelect(string HardwareId, LynucModeEnum mode);
        bool SendData(string HardwareId,CommunicateData CurHardwareAddr, object value);
        Task<bool> UpLoadFile(string HardwareId, string filePath);
        bool SendGcode(string HardwareId, string gcode);
        double ReadData(string HardwareId, CommunicateData CurHardwareAddr);
        double ReadData(string HardwareId, string macro);
    }
}
