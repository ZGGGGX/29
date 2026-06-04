using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum CommunicationProtocolEnum
    {
        PLC_S7 = 0,
        Heat_THKA = 1,

        Light_Led = 2,
       
        Inkjet_SIG = 3,//喷墨
        PiezoValve_APJ1500 = 4,//压电阀

        CNC_Lynuc = 5,
        Camera_HK = 6,
        PiezoValve_KPS2000 =  7,
        UVLight_UV= 8,

        
        Camera_DH = 9,
        PLC_OPC,
        Camera_USB,
        LaserRanger_CCS,   
        Sensor_ST,
        

    }
}
