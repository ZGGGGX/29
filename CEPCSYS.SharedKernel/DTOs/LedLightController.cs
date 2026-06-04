using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public class LedLightController
    {
        public string HardwareId {  get; set; }
        public CommunicateData LightAddr {  get; set; }
    }
}
