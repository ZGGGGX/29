
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels
{
    public class AxisOffset:BindableBase
    {
        private bool _isFixedZero;       // 偏移量  （true ,0,机械坐标）
        private double _x, _y, _z, _a, _c; // 分别存储 X,Y,Z,A,C 五个轴的偏移值

        public double X { get => _x; set { if (!_isFixedZero) SetProperty(ref _x, value); } }
        public double Y { get => _y; set { if (!_isFixedZero) SetProperty(ref _y, value); } }
        public double Z { get => _z; set { if (!_isFixedZero) SetProperty(ref _z, value); } }
        public double A { get => _a; set { if (!_isFixedZero) SetProperty(ref _a, value); } }
        public double C { get => _c; set { if (!_isFixedZero) SetProperty(ref _c, value); } }


        public AxisOffset(bool isFixedZero = false)
        {
            _isFixedZero = isFixedZero;
            if (isFixedZero)
            {
                _x = _y = _z = _a = _c = 0;
            }
        }

        public double GetValue(AxisEnum axis)
        {
            return axis switch
            {
                AxisEnum.X => X,
                AxisEnum.Y => Y,
                AxisEnum.Z => Z,
                AxisEnum.A => A,
                AxisEnum.C => C,
                _ => 0
            };
        }

        public void SetValue(AxisEnum axis, double value)
        {
            if (_isFixedZero) return;
            switch (axis)
            {
                case AxisEnum.X: X = value; break;
                case AxisEnum.Y: Y = value; break;
                case AxisEnum.Z: Z = value; break;
                case AxisEnum.A: A = value; break;
                case AxisEnum.C: C = value; break;
            }
        }
    }
}
