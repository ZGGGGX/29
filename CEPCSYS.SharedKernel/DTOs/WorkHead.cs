

using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{


    public abstract class WorkHead//工作头
    {
        public WorkHeadTypeEnum HeadType { get; set; }
        public int HeadNo { get; set; }

        // 公共方法
        //从工位中加载通用参数
        //用户在Ui中设置的参数（打印模式等）,该工作头连接的硬件模块--CommunicateData
        public virtual void Initialize(Workstation station, string configDirectory = "Config\\WorkHeadConfigs")
        {
            if (HeadType == WorkHeadTypeEnum.unActive) {
                return;
            }
            else
            {

            

            // 1、获取当前工作头类型的信息 文件名
            string configFile = Path.Combine(configDirectory, $"{HeadType}_Info.json");

            if (!File.Exists(configFile))
            {
                throw new FileNotFoundException($"工作头配置文件未找到: {configFile}");
            }

            // 2、读取配置文件
            var json = File.ReadAllText(configFile);

            // 3、调用派生类的具体配置方法
            LoadConfiguration(station, json);
            }
        }


        protected abstract void LoadConfiguration(Workstation station, string json); // 抽象方法，由派生类实现具体配置加载


    }

    public class UnActiveHead : WorkHead
    {

        public UnActiveHead()
        {

            HeadType = WorkHeadTypeEnum.unActive;

        }

        protected override void LoadConfiguration(Workstation station, string json)
        {
            //// 1. 使用 JsonSerializer 反序列化JSON到配置对象
            //UnActiveHead _CurWorkHead = JsonSerializer.Deserialize<UnActiveHead>(json)
            //    ?? throw new InvalidOperationException("不启用工作头反序列化失败");
            //// 2. 设置属性值
         }
       
    }

    public abstract class PrintHead : WorkHead { }

    #region 具体打印头
    public class ElectroFluidPrintHead : WorkHead
    {
        //用户在Ui中用到的参数
        //用户在Ui中用到的参数
        #region DB4
        public CommunicateData OperaterModeAddr { get; set; }//选择打印头工作模式  bool  回抽true  正常false
        public CommunicateData SwitchAddr { get; set; }//是否开启直写功能 （有清洗的话--具体采用哪种清洗操作）

        #endregion

        #region DB17
        ///当前工作的打印头的正压、负压
        public CommunicateData PPressureSVAddr { get; set; }//从工位通用参数获得
        public CommunicateData NPressureSVAddr { get; set; }

        //压强实时值
        public CommunicateData PPressurePVAddr { get; set; }
        public CommunicateData NPressurePVAddr { get; set; }
        #endregion
        #region DB?
        //安全限定值
        public CommunicateData MinSafePPressureAddr { get; set; }//正压
        public CommunicateData MaxSafePPressureAddr { get; set; }
        public CommunicateData MinSafeNPressureAddr { get; set; }//负压
        public CommunicateData MaxSafeNPressureAddr { get; set; }

        #endregion

        public ElectroFluidPrintHead()
        {

            HeadType = WorkHeadTypeEnum.ElectroFluidPrintHead;

        }

        protected override void LoadConfiguration(Workstation station, string json)
        {
            // 1. 使用 JsonSerializer 反序列化JSON到配置对象
            ElectroFluidPrintHead _CurWorkHead = JsonSerializer.Deserialize<ElectroFluidPrintHead>(json)
                ?? throw new InvalidOperationException("电喷印配置反序列化失败");
            // 2. 设置属性值
            //OperaterModeAddr = _CurWorkHead.OperaterModeAddr;
            //SwitchAddr = _CurWorkHead.SwitchAddr;

            PPressurePVAddr = station.PPressurePVAddr;
            NPressurePVAddr = station.NPressurePVAddr;


            MaxSafePPressureAddr = _CurWorkHead.MaxSafePPressureAddr;
            MaxSafeNPressureAddr = _CurWorkHead.MaxSafeNPressureAddr;
            MinSafeNPressureAddr = _CurWorkHead.MinSafeNPressureAddr;
            MinSafePPressureAddr = _CurWorkHead.MinSafePPressureAddr;

            //3.设置从工位中得知的属性值
            OperaterModeAddr = station.PrintOperatePara.OperateMode;
            SwitchAddr = station.PrintOperatePara.Para1;
            PPressureSVAddr = station.PrintPara.Para1;//正压比例阀设定值
            NPressureSVAddr = station.PrintPara.Para4;


        }


    }

    public class AerosolPrintHead : WorkHead
    {
        //用户在Ui中用到的参数


        public AerosolPrintHead()
        {

            HeadType = WorkHeadTypeEnum.AerosolPrintHead;

        }

        protected override void LoadConfiguration(Workstation station, string json)
        {
            // 1. 使用 JsonSerializer 反序列化JSON到配置对象
            AerosolPrintHead _CurWorkHead = JsonSerializer.Deserialize<AerosolPrintHead>(json)
                ?? throw new InvalidOperationException("气溶胶配置反序列化失败");
            // 2. 设置属性值
            //OperaterModeAddr = _CurWorkHead.OperaterModeAddr;
            //SwitchAddr = _CurWorkHead.SwitchAddr;

        }


    }
    public class DirectWritePrintHead : WorkHead
    {
        //用户在Ui中用到的参数
        #region DB4
        public CommunicateData OperaterModeAddr { get; set; }//选择打印头工作模式  bool  回抽true  正常false
        public CommunicateData SwitchAddr { get; set; }//是否开启直写功能 （有清洗的话--具体采用哪种清洗操作）

        #endregion

        #region DB17
        ///当前工作的打印头的正压、负压
        public CommunicateData PPressureSVAddr { get; set; }//从工位通用参数获得
        public CommunicateData NPressureSVAddr { get; set; }

        //压强实时值
        public CommunicateData PPressurePVAddr { get; set; }
        public CommunicateData NPressurePVAddr { get; set; }
        #endregion
        #region DB?
        //安全限定值
        public CommunicateData MinSafePPressureAddr { get; set; }//正压
        public CommunicateData MaxSafePPressureAddr { get; set; }
        public CommunicateData MinSafeNPressureAddr { get; set; }//负压
        public CommunicateData MaxSafeNPressureAddr { get; set; }

        #endregion

        public DirectWritePrintHead()
        {

            HeadType = WorkHeadTypeEnum.DirectWritePrintHead;

        }

        protected override void LoadConfiguration(Workstation station, string json)
        {
            // 1. 使用 JsonSerializer 反序列化JSON到配置对象
            DirectWritePrintHead _CurWorkHead = JsonSerializer.Deserialize<DirectWritePrintHead>(json)
                ?? throw new InvalidOperationException("直写头配置反序列化失败");
            // 2. 设置属性值
            //OperaterModeAddr = _CurWorkHead.OperaterModeAddr;
            //SwitchAddr = _CurWorkHead.SwitchAddr;

            PPressurePVAddr = station.PPressurePVAddr;
            NPressurePVAddr = station.NPressurePVAddr;


            MaxSafePPressureAddr = _CurWorkHead.MaxSafePPressureAddr;
            MaxSafeNPressureAddr = _CurWorkHead.MaxSafeNPressureAddr;
            MinSafeNPressureAddr = _CurWorkHead.MinSafeNPressureAddr;
            MinSafePPressureAddr = _CurWorkHead.MinSafePPressureAddr;

            //3.设置从工位中得知的属性值
            OperaterModeAddr = station.PrintOperatePara.OperateMode;
            SwitchAddr = station.PrintOperatePara.Para1;
            PPressureSVAddr = station.PrintPara.Para1;//正压比例阀设定值
            NPressureSVAddr = station.PrintPara.Para2;




        }


    }

    public class InkjetPrintHead : PrintHead
    {
        //用户在Ui中用到的参数
        #region DB4
        public CommunicateData OperaterModeAddr { get; set; }//选择打印头工作模式  int 正常模式  负压冲洗 正压冲洗
        public CommunicateData SwitchAddr { get; set; }//是否开启喷墨功能 

        #endregion

        #region DB17
        ///当前工作的打印头的正压、负压
        public CommunicateData PPressureCleanSVAddr { get; set; }//正压冲洗设定值 Para1
        public CommunicateData NPressureCleanSVAddr { get; set; }//负压清洗设定值 Para2
        public CommunicateData PumpBackNPressureSVAddr { get; set; }//正常的回抽负压值 Para3


        //压强实时值
        public CommunicateData PPressurePVAddr { get; set; }
        public CommunicateData NPressurePVAddr { get; set; }

        #endregion
        #region DB?
        //安全限定值
        public CommunicateData MinSafePPressureAddr { get; set; }//正压
        public CommunicateData MaxSafePPressureAddr { get; set; }
        public CommunicateData MinSafeNPressureAddr { get; set; }//负压
        public CommunicateData MaxSafeNPressureAddr { get; set; }

        #endregion

        public InkjetPrintHead()
        {
            HeadType = WorkHeadTypeEnum.InkjetPrintHead;
        }

        protected override void LoadConfiguration(Workstation station, string json)
        {
            // 1. 使用 JsonSerializer 反序列化JSON到配置对象
            var _CurWorkHead = JsonSerializer.Deserialize<InkjetPrintHead>(json)
                ?? throw new InvalidOperationException("喷墨头配置反序列化失败");
            // 2. 设置属性值
            //OperaterModeAddr = _CurWorkHead.OperaterModeAddr;
            //SwitchAddr = _CurWorkHead.SwitchAddr;

            PPressurePVAddr = station.PPressurePVAddr;
            NPressurePVAddr = station.NPressurePVAddr;

            MaxSafePPressureAddr = _CurWorkHead.MaxSafePPressureAddr;
            MaxSafeNPressureAddr = _CurWorkHead.MaxSafeNPressureAddr;
            MinSafeNPressureAddr = _CurWorkHead.MinSafeNPressureAddr;
            MinSafePPressureAddr = _CurWorkHead.MinSafePPressureAddr;

            // //3.设置从工位中得知的属性值
            OperaterModeAddr = station.PrintOperatePara.OperateMode;
            SwitchAddr = station.PrintOperatePara.Para1;
            PPressureCleanSVAddr = station.PrintPara.Para1;
            NPressureCleanSVAddr = station.PrintPara.Para2;
            PumpBackNPressureSVAddr = station.PrintPara.Para3;
        }
    }
}

public class PiezoValvePrintHead : PrintHead
{

    //用户在Ui中用到的参数
    #region DB4

    public CommunicateData SwitchAddr { get; set; }

    #endregion

    #region DB17
    public CommunicateData PPressureSVAddr { get; set; }

    public CommunicateData PPressurePVAddr { get; set; }

    #endregion
    #region DB?
    //安全限定值
    public CommunicateData MinSafePPressureAddr { get; set; }//正压
    public CommunicateData MaxSafePPressureAddr { get; set; }
    #endregion

    public PiezoValvePrintHead()
    {
        HeadType = WorkHeadTypeEnum.PiezoValvePrintHead;
    }

    protected override void LoadConfiguration(Workstation station, string json)
    {
        // 1. 使用 JsonSerializer 反序列化JSON到配置对象
        var _CurWorkHead = JsonSerializer.Deserialize<PiezoValvePrintHead>(json)
            ?? throw new InvalidOperationException("喷墨头配置反序列化失败");
        // 2. 设置属性值
        //SwitchAddr = _CurWorkHead.SwitchAddr;
        PPressurePVAddr = station.PPressurePVAddr;
        MaxSafePPressureAddr = _CurWorkHead.MaxSafePPressureAddr;
        MinSafePPressureAddr = _CurWorkHead.MinSafePPressureAddr;

        //3.设置从工位中得知的属性值
        SwitchAddr = station.PrintOperatePara.Para1;
        PPressureSVAddr = station.PrintPara.Para1;
    }
}
#endregion



//固化头
public abstract class SolidifyHead : WorkHead
{



}

public class UVLight : SolidifyHead
{

    //用户在Ui中用到的参数
    #region DB4
    public CommunicateData OperaterModeAddr { get; set; }
    public CommunicateData SwitchAddr { get; set; }

    #endregion

    #region DB17
    public CommunicateData UVIntenSVAddr { get; set; }
    public CommunicateData UVTimeSVAddr { get; set; }



    #endregion
    #region DB?
    //安全限定值
    public CommunicateData MaxSafeIntenAddr { get; set; }//光强
    public CommunicateData MinSafeIntenAddr { get; set; }
    public CommunicateData MaxSafeTimeAddr { get; set; }//时间
    public CommunicateData MinSafeTimeAddr { get; set; }

     
    #endregion

    public UVLight()
    {
        HeadType = WorkHeadTypeEnum.UVLight;
    }

    protected override void LoadConfiguration(Workstation station, string json)
    {
        // 1. 使用 JsonSerializer 反序列化JSON到配置对象
        var _CurWorkHead = JsonSerializer.Deserialize<UVLight>(json)
            ?? throw new InvalidOperationException("喷墨头配置反序列化失败");
        // 2. 设置属性值
        //OperaterModeAddr = _CurWorkHead.OperaterModeAddr;
        //SwitchAddr = _CurWorkHead.SwitchAddr;

        MaxSafeIntenAddr = _CurWorkHead.MaxSafeIntenAddr;
        MinSafeIntenAddr = _CurWorkHead.MinSafeIntenAddr;
        MaxSafeTimeAddr = _CurWorkHead.MaxSafeTimeAddr;
        MinSafeTimeAddr = _CurWorkHead.MinSafeTimeAddr;

        //3.设置从工位中得知的属性值
        OperaterModeAddr = station.PrintOperatePara.OperateMode;
        SwitchAddr = station.PrintOperatePara.Para1;
        UVIntenSVAddr = station.PrintPara.Para1;
        UVTimeSVAddr = station.PrintPara.Para2;
    }
}

public class NIRLight : SolidifyHead
{

    //用户在Ui中用到的参数
    #region DB4
    public CommunicateData OperaterModeAddr { get; set; }
    public CommunicateData SwitchAddr { get; set; }//是否开启喷墨功能 

    #endregion

    #region DB17

    public CommunicateData NIRIntenSVAddr { get; set; }
    public CommunicateData NIRTimeSVAddr { get; set; }


    #endregion
    #region DB?
    //安全限定值
    public CommunicateData MaxSafeIntenAddr { get; set; }//光强
    public CommunicateData MinSafeIntenAddr { get; set; }
    public CommunicateData MaxSafeTimeAddr { get; set; }//时间
    public CommunicateData MinSafeTimeAddr { get; set; }


    #endregion

    public NIRLight()
    {
        HeadType = WorkHeadTypeEnum.NIRLight;
    }

    protected override void LoadConfiguration(Workstation station, string json)
    {
        // 1. 使用 JsonSerializer 反序列化JSON到配置对象
        var _CurWorkHead = JsonSerializer.Deserialize<NIRLight>(json)
            ?? throw new InvalidOperationException("喷墨头配置反序列化失败");
        // 2. 设置属性值
        //OperaterModeAddr = _CurWorkHead.OperaterModeAddr;
        //SwitchAddr = _CurWorkHead.SwitchAddr;
        MaxSafeIntenAddr = _CurWorkHead.MaxSafeIntenAddr;
        MinSafeIntenAddr = _CurWorkHead.MinSafeIntenAddr;
        MaxSafeTimeAddr = _CurWorkHead.MaxSafeTimeAddr;
        MinSafeTimeAddr = _CurWorkHead.MinSafeTimeAddr;

        //3.设置从工位中得知的属性值
        NIRIntenSVAddr = station.PrintPara.Para3;
        NIRTimeSVAddr = station.PrintPara.Para4;
        OperaterModeAddr = station.PrintOperatePara.OperateMode;
        SwitchAddr = station.PrintOperatePara.Para1;
    }
}
//固化头
public abstract class RangingHead : WorkHead
{



}
//测距头
public class LaserRangerHead : RangingHead
{
    public LaserRangerHead()
    {
        HeadType = WorkHeadTypeEnum.LaserRangerHead;
    }

    protected override void LoadConfiguration(Workstation station, string json)
    {
        var _CurWorkHead = JsonSerializer.Deserialize<LaserRangerHead>(json)
        ?? throw new InvalidOperationException("激光测距头配置反序列化失败");
    }
}
//探针
public class ProbeHead : RangingHead
{
    public ProbeHead()
    {
        HeadType = WorkHeadTypeEnum.ProbeHead;
    }

    protected override void LoadConfiguration(Workstation station, string json)
    {
        var _CurWorkHead = JsonSerializer.Deserialize<ProbeHead>(json)
        ?? throw new InvalidOperationException("探针头配置反序列化失败");
    }
}

