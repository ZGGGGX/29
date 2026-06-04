using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel
{
    public class TrapKeyPoint:BindableBase
    {
        public TrapKeyPoint() { }
        public TrapKeyPoint(int[] value)
        {
            RiseTime1 = value[0];
            DwellTimeUp = value[1];
            DownTime = value[2];
            DwellTimeDown = value[3];
            RiseTime2 = value[4];

            IdleV = value[5];
            UpV = value[6];
            DownV = value[7];

        }
        //时间节点

        private bool _IsSelected;

        public bool IsSelected
        {
            get { return _IsSelected; }
            set { SetProperty(ref _IsSelected, value); }
        }

        //public bool IsSelected { get; set; }
        public int ID { get; set; }
        public string Wavename { get; set; }
        public string DateTime { get; set; }
        public string Comments { get; set; }
        public int RiseTime1 { get; set; } = 3;
        public int DwellTimeUp { get; set; } = 15;
        public int DownTime { get; set; } = 3;
        public int DwellTimeDown { get; set; } = 10;
        public int RiseTime2 { get; set; } = 3;
        /// <summary>
        /// 电压
        /// </summary>
        public int IdleV { get; set; } = 0;
        public int UpV { get; set; } = 60;
        public int DownV { get; set; } = -20;

        public void Clear()
        {
            RiseTime1 = 0;
            DwellTimeUp = 0;
            DownTime = 0;
            DwellTimeDown = 0;
            RiseTime2 = 0;

            IdleV = 0;
            UpV = 0;
            DownV = 0;
        }

        public bool IsValid()
        {
            if (UpV == 0 && DownV == 0)
            {
                return false;
            }
            return true;
        }

        public int X0() { return 0; }
        public int X1() { return RiseTime1; }
        public int X2() { return RiseTime1 + DwellTimeUp; }
        public int X3() { return RiseTime1 + DwellTimeUp + DownTime; }
        public int X4() { return RiseTime1 + DwellTimeUp + DownTime + DwellTimeDown; }
        public int X5() { return RiseTime1 + DwellTimeUp + DownTime + DwellTimeDown + RiseTime2; }

        public int XmaxValue() { return X5() + 4; }
        public int YmaxValue() { return UpV + 4; }
        public int YminValue() { return DownV - 4; }
    }

}
