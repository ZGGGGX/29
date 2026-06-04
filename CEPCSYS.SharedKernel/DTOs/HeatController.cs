using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text; 
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public class HeatController:BindableBase
    {
        public string HardwareId { get; set; }
        public int HeatChannelIndex { get; set; }
        public string HeatChannelName { get; set; }
        //public CommunicateData 吸附 { get; set; }
        public CommunicateData PVAddrs { get; set; }//实时值
        public CommunicateData SVAddrs { get; set; }//设定值

        public float MaxWD { get; set; }   //参数设置界面
                                           //最大最小安全限定值
        public float MinWD { get; set; }


        private double _curHotValue;
        private double _readCurSetValue;
        //public float ReadCurSetValue {  get; set; }
        //public float CurHotValue {  get; set; }

        public double CurHotValue
        {
            get => _curHotValue;
            set => SetProperty(ref _curHotValue, value);
        }

        public double ReadCurSetValue
        {
            get => _readCurSetValue;
            set => SetProperty(ref _readCurSetValue, value);
        }

        public void UpdateMaxWD(float newvalue)
        {
            if (Math.Abs(MaxWD - newvalue) > 0.1) // 阈值过滤
                MaxWD = newvalue;
        } 


    }
}
