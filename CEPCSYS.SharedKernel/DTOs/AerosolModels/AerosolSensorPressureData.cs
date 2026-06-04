using CEPCSYS.SharedKernel.Extensions;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.AerosolModels
{
    public class AerosolSensorPressureData:BindableBase
    {

        private static readonly List<KeyValuePair<OmegaRate, string>> _omegaRateTypeItems =
        EnumHelper.GetEnumItems<OmegaRate>();
        public static List<KeyValuePair<OmegaRate, string>> OmegaRateTypeItems => _omegaRateTypeItems;
        private float _omegaPressure;
        public float OmegaPressure { get=> _omegaPressure; set=>SetProperty(ref _omegaPressure,value); }
        public OmegaRate OmegaRateSetVal { get; set; }
        public int OmegaRateGetVal { get; set; }
    }

    public enum OmegaRate
    {
        [Description("5")]
        SPS_5 = 0,
        [Description("10")]
        SPS_10 = 1,
        [Description("20")]
        SPS_20 = 2,
        [Description("40")]
        SPS_40 = 3,
        [Description("80")]
        SPS_80 = 4,
        [Description("160")]
        SPS_160 = 5,
        [Description("320")]
        SPS_320 = 6,
        [Description("640")]
        SPS_640 = 7,
        [Description("1000")]
        SPS_1000 = 8

    }
}
