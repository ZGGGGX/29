using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.PiezoValveModels
{
    public class PiezoValveParameterModel : BindableBase
    {

        public PiezoValveParameterModel() { }
        public string Wavename { get; set; }
        public string Comments { get; set; }

        //通道
        //系统状态
        //模式
        public int WorkingMode {  get; set; }
        //喷胶频率

        //脉冲个数
        //输出电压
        public double OutputVoltage {  get; set; }
        private double _ReadCalibrationParameter;

        public double ReadCalibrationParameter
        {
            get { return _ReadCalibrationParameter; }
            set { SetProperty(ref _ReadCalibrationParameter, value); }
        }

        //public double ReadCalibrationParameter {  get; set; }
        //校准参数

        #region 脉冲参数

        //开阀时间
        public double OpenTime { get; set; }
        //延迟时间
        public double DelayTime { get; set; } 
        //上升时间
        public double RisingTime { get; set; }
        //下降时间
        public double FallingTime { get; set; } 
        //撞针行程
        public double NeedleLift { get; set; } 
        //脉冲数量
        public double PulsesNumber { get; set; }
        #endregion

        // 返回微秒值
        public double X0() => 0;
        public double X1() => RisingTime * 1000;
        public double X2() => (RisingTime + OpenTime) * 1000;
        public double X3() => (RisingTime + OpenTime + FallingTime) * 1000;
        public double X4() => (RisingTime + OpenTime + FallingTime + DelayTime) * 1000;

        public double Period => X4(); // 周期长度（微秒）

        public double XmaxValue() => Period + 4;   // 加一点余量
       
    }
}
