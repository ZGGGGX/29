using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.BusinessService.Interfaces
{
    public interface IBusinessManage
    {
        
        void ReFreshWorkstationStationConfig();
        MachineConfig ReloadMachineConfig();
        MachineConfig GetMachineConfig();
        void InitMachine();
        Task<bool> Initialize(HardwareModule hardwareModule);
        //设备 信息 初始化
        //硬件的监控服务----PLC 轮询监控
        T GetWorkHead<T>(Workstation station) where T : WorkHead;
        //获取数据
        T ConvertTo<T>(object val) where T : struct;
    }
}
