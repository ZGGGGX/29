using CEPCSYS.SharedKernel.Converters;
using CEPCSYS.SharedKernel.Enums;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public class CommunicateData : BindableBase
    {
        private string _Description;

        public string Description
        {
            get { return _Description; }
            set { SetProperty(ref _Description, value); }
        }

      
        public string HardwareAddrCode { get; set; }//在硬件上的寄存器地址

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DataTypeEnum DataType { get; set; }//数据类型

        private object _CurrentValue;
        [JsonConverter(typeof(ObjectToBasicTypeConverter))]
        public object CurrentValue
        {
            get { return _CurrentValue; }
            set { SetProperty(ref _CurrentValue, value); }
        }

        //public object CurrentValue { get;set; }//寄存器上的值

        public void UpdateValue(object value)
        {

            CurrentValue = value;
        }
    }
}
