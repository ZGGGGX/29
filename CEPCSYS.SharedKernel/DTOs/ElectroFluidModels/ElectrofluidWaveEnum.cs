using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.ElectrofluidModels
{
    public enum  ElectrofluidWaveEnum
    {

        [Description("正弦")]
        SIN = 0,
        [Description("方波")]
        SQU = 1,
        //[Description("锯齿波")]
        //RAMP = 2,
        //[Description("脉冲波")]
        //Pulse,       
        [Description("直流")]
        DC,
        //[Description("任意波")]
        //Arbitrary   
    }
}
