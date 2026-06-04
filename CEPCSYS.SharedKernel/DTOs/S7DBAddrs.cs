using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{

        public class S7DBAddrs
        {
        //public List<清洗装置参数> CleanDeviceInfos { get; set; }
        
    }
    public class 清洗装置参数
        {
            public string HeadName { get; set; }
            public CommunicateData 新卷布厚度 { get; set; }
            public CommunicateData 步单层厚度 { get; set; }
            public CommunicateData 设定步长 { get; set; }
            public CommunicateData 设定清洗时间 { get; set; }
            public CommunicateData 清洗启动 { get; set; }


            public CommunicateData 实时位置 { get; set; }
            public CommunicateData 实时速度 { get; set; }
            public CommunicateData 准备就绪 { get; set; }
            public CommunicateData 故障 { get; set; }
            public CommunicateData 运行中 { get; set; }

        }
        public class DoorInfo
        {
            public string DoorName { get; set; }
            public CommunicateData 解锁 { get; set; }
            public CommunicateData 门关 { get; set; }
            public CommunicateData 门锁 { get; set; }
        }
   
        //public CommunicateData CNCModeAddr { get; set; }
        //public CommunicateData 急停 { get; set; }
        //public CommunicateData ZXYDFModeAddr { get; set; }

    
}
