using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Extensions
{
    public class HeadParaInfo:BindableBase
    {
        public int ID { get; set; }  // 新增编号字段
        public string HeadDescribe {  get; set; }
        public float LightIntenVal {  get; set; }
        public float LightTimeVal {  get; set; }
        public string HeadName {  get; set; }
        private string _headParaName;
        public string HeadParaName { get=> _headParaName; set=>SetProperty(ref _headParaName,value); }
        public string ModeDescribe {  get; set; }
        public string Comments { get; set; }
        
        public DateTime SaveTime { get; set; }
       
        public string FilePath { get; set; }

        public int OperateModeVal { get; set; }

        public float Para1 {  get; set; }
        public float Para2 {  get; set; }
        public float PressureVal { get; set; }
    }
}
