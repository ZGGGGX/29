using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.Machine.Workstations
{
    public class StationPosition
    {
        public CommunicateData UP { get; set; }/* = new CommunicateData();*/
        public CommunicateData DOWN { get; set; } /*= new CommunicateData();*/
        // 构造函数中初始化属性
        //public StationPosition(Workstation station)
        //{
        //    UP = station.stationPos.UP;
        //    DOWN = station.stationPos.DOWN;
        //}
    }
}
