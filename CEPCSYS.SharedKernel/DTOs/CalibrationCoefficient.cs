using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public class CalibrationCoefficient : BindableBase
    {
        ////倍率
        //public double 倍率 { get; set; }
        ////实际长度
        //public double 实际长度 { get; set; }
        ////对应像素
        //public int 像素个数 { get; set; }
        ////标定系数
        //public double 标定系数 { get; set; }

        private double _倍率;
        private double _实际长度;
        private int _像素个数;
        private double _标定系数;
        // 倍率
        public double 倍率
        {
            get => _倍率;
            set
            {
                if (SetProperty(ref _倍率, value))
                {
                    CalculateCalibrationCoefficient();
                }
            }
        }

        // 实际长度
        public double 实际长度
        {
            get => _实际长度;
            set
            {
                if (SetProperty(ref _实际长度, value))
                {
                    CalculateCalibrationCoefficient();
                }
            }
        }

        // 对应像素
        public int 像素个数
        {
            get => _像素个数;
            set
            {
                if (SetProperty(ref _像素个数, value))
                {
                    CalculateCalibrationCoefficient();
                }
            }
        }

        // 标定系数 - 只读属性，自动计算
        public double 标定系数
        {
            get => _标定系数;
            private set => SetProperty(ref _标定系数, value);
        }
        // 自动计算标定系数
        private void CalculateCalibrationCoefficient()
        {
            if (实际长度 != 0)
            {
                标定系数 = 像素个数 / 实际长度; //每毫米像素数
            }
            else
            {
                标定系数 = 0;
            }
        }
        public CalibrationCoefficient Clone()
        {
            return new CalibrationCoefficient
            {
                倍率 = this.倍率,
                实际长度 = this.实际长度,
                像素个数 = this.像素个数,
                //标定系数 = this.标定系数
            };
        }
    }
    public enum CameraMultiPowerEnum
    {
        OneFocalLength,
        TwoFocalLength,
        ThreeFocalLength,
        FourFocalLength,
        FiveFocalLength,

    }
}
