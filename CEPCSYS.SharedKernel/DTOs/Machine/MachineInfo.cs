using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.Machine.Machine
{
    public class MachineInfo
    {
        public string MachineName { get; set; } 
        public string MachineType { get; set; }// 值可能是 "5X_S", "5X_L", "5X_M"
    }
}
