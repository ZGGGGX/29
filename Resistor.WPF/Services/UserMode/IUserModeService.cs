using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Services.UserMode
{
    // 用户模式服务接口
    public interface IUserModeService
    {        /// <summary>
             /// 当前用户模式
             /// </summary>
        UserMode CurrentMode { get; }

        /// <summary>
        /// 判断功能是否可见
        /// </summary>
        /// <param name="functionName">功能名称</param>
        bool IsFunctionVisible(string functionName);

        /// <summary>
        /// 判断功能是否可用
        /// </summary>
        /// <param name="functionName">功能名称</param>
        bool IsFunctionEnabled(string functionName);

        /// <summary>
        /// 切换到普通模式
        /// </summary>
        void SwitchToNormal();

        /// <summary>
        /// 切换到大师模式
        /// </summary>
        void SwitchToMaster();
    }
}
