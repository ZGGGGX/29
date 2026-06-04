using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum HardwareTypeEnum
    {
        PLC=0,
        Camera=1,
        Heat=2,
        Light=3,
        Inkjet=4,
        PiezoValve=5,
        CNC,
        UVLight,
        NIRLight,
        Sensor,
        LaserRanger,
        Amplifier,//放大器
        Generator,//发生器
        GasFluidMFC, 
        PressureSensor
    }
}
