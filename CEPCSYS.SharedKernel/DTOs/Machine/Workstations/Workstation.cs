using CEPCSYS.SharedKernel.Extensions;
using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Prism.Mvvm;

namespace CEPCSYS.SharedKernel.DTOs.Machine.Workstations
{
    public class Workstation:BindableBase
    {
        public int StationIndex { get; set; }
        public string StationName { get; set; }
        public WorkHead ActivePrintHead { get; set; }//工作头
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public WorkHeadTypeEnum WorkHeadType { get; set; }//工作头类型
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public GasIndexEnum GasIndex { get; set; }//气路位置
        public int WorkHeadNo { get; set; }//工作头编号（同类型，多个） 
        public StationPosition StationPos { get; set; }
        public string WorkHeadName { get; set; }
        //public CommunicateData SwitchAddr { get; set; }
        //public CommunicateData ZXYDFModeAddr { get; set; }
        //DB12 
        public CommunicateData PPressurePVAddr { get; set; }
        public CommunicateData NPressurePVAddr { get; set; }
        //通用参数
        public CommunicateData WorkHeadTypeAddr { get; set; }
        public CommunicateData WorkHeadNoAddr { get; set; }
        public CommunicateData GasIndexAddr { get; set; }
        public PrintParameter PrintPara { get; set; }//打印参数--正\负压强
        public StationParameter StationPara { get; set; }//工位参数
        public CleanParameter CleanPara { get; set; }   //清洗参数

      

        //DB4 每个工位对应的打印头操作参数
        public PrintOperateParameter PrintOperatePara { get; set; }

        public IEnumerable<WorkHeadTypeItem> WorkHeadTypeItems { get; set; }
        public IEnumerable<GasIndexItem> GasIndexItems { get; set; }
        //1、判断每个工位的 WorkHeadTypeAddr值是否一致
        //1.1不一致，刷新（写入西门子）
        //1.2一致，不刷新

        //原理机 屏蔽动作
        public CommunicateData ActionShieldAddr { get; set; }
        private bool isActionShield;
        public bool IsActionShield { get=> isActionShield; set=>SetProperty(ref isActionShield,value); }
    }
}
