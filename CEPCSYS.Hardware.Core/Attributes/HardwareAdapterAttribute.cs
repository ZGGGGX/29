using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Attributes
{

    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class HardwareAdapterAttribute : Attribute
    {
        public string HardwareType { get; }
        public string Description { get; set; }

        public HardwareAdapterAttribute(string hardwareType)
        {
            HardwareType= hardwareType;
        }
    }
}
