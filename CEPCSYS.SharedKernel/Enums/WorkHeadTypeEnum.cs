using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum WorkHeadTypeEnum
    {
        [Description("不启用")]
        unActive = 0,//0不启用
        [Description("直写打印头")]
        DirectWritePrintHead = 1,//直写
        [Description("压电阀打印头")]
        PiezoValvePrintHead = 2,//2 压电阀
        [Description("喷墨打印头")]
        InkjetPrintHead = 3,//3 压电喷墨
        [Description("电喷印")]
        ElectroFluidPrintHead = 4, //4 电喷印
        [Description("气溶胶")]
        AerosolPrintHead = 5, //5 气溶胶
        //11 探针
        [Description("探针")]
        ProbeHead =11,
        [Description("激光测距头")]
        LaserRangerHead =12,//12 激光测距
        ////13 相机
        //SolidifyHead
        [Description("UV灯")]
        UVLight = 21,//21 UV灯
        [Description("NIR灯")]
        NIRLight = 22,//22 NIR



    }
}
