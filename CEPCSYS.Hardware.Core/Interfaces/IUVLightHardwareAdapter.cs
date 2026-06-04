using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Interfaces
{
    public interface IUVLightHardwareAdapter:IHardwareAdapter
    {
       bool SetLightGrade(int channelNum, int lightGrade);
    }
}
