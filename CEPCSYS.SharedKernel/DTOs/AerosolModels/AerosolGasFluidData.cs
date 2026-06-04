using CEPCSYS.SharedKernel.DTOs.ElectrofluidModels;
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
    public class AerosolGasFluidData:BindableBase
    {

        // 枚举选项（静态的，所有实例共享）
        private static readonly List<KeyValuePair<AerosolGasEnum, string>> _gasTypeItems =
        EnumHelper.GetEnumItems<AerosolGasEnum>();
        public static List<KeyValuePair<AerosolGasEnum, string>>GasTypeItems => _gasTypeItems;


        public string DeviceId { get; set; }

        private string _deviceName;
        public string DeviceName { get => _deviceName; set => SetProperty(ref _deviceName, value); }
        private AerosolGasEnum _gasName;
        public AerosolGasEnum GasName { get=>_gasName; set=>SetProperty(ref _gasName,value); }


        private float _absolutePressurePSIA;
        public float AbsolutePressurePSIA { get=> _absolutePressurePSIA; set=>SetProperty(ref _absolutePressurePSIA ,value); }
        private float _temperatureCelsius;
        public float TemperatureCelsius { get => _temperatureCelsius; set => SetProperty(ref _temperatureCelsius, value); }
        private float _volumeFlowCCM;
        public float VolumeFlowCCM { get => _volumeFlowCCM; set => SetProperty(ref _volumeFlowCCM, value); }
        private float _massFlowSCCM;
        public float MassFlowSCCM { get => _massFlowSCCM; set => SetProperty(ref _massFlowSCCM, value); }
        private float _massFlowSetPointSCCM;
        public float MassFlowSetPointSCCM { get => _massFlowSetPointSCCM; set => SetProperty(ref _massFlowSetPointSCCM, value); }

        private float _massFlowSetPointSCCMSetVal;
        public float MassFlowSetPointSCCMSetVal { get => _massFlowSetPointSCCMSetVal; set => SetProperty(ref _massFlowSetPointSCCMSetVal, value); }


    }


}
