using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    public enum LynucState
    {
        成功 = 0,
         失败 = -1,
         未建立连接 = -2,
         连接失败 = -3,
         FTP连接失败 = -4,
         宏变量地址错误 = -5,
         发送失败 = -6,
         接收失败 = -7,
         通道错误 = -8,
         数据长度超过缓存大小 = -9,
         文件打开失败 = -10,
         PLC变量错误 = -11,
         文件下载失败 = -12,
         路径切换失败 = -13,
         获取机器序列号失败 = -14,
         获取MAC地址失败 = -15,
         获取文件或目录列表失败 = -16
    }

    public enum LynucModeEnum
    {
        自动 = 2,
        手轮 = 4,
        JOG = 5,
        原点复位 = 6,
        MDI = 8
    }
    public enum RelativeEnum
    {
        相对运动速度 = 1,
        相对运动距离 = 2
    }
    public enum NPathEnum
    {
        Chn1 = 1,
        Chn1_NC1 = 451,
        Chn1_NC2 = 452,
        Chn1_NC3 = 453,
        Chn1_NC4 = 454,
        Chn1_NC5 = 455,
        Chn2 = 2,
        Chn2_NC1 = 2001,
        Chn2_NC2 = 2002,
        Chn2_NC3 = 2003,
        Chn2_NC4 = 2004,
        Chn2_NC5 = 2005
    }
    public enum JOGAxisEnum
    {
        X轴 = 1,
        Y轴 = 2,
        Z轴 = 3,
        A轴 = 4,
        C轴 = 6
    }

    public enum NCActionEnum
    {
        启动 = 1,
        暂停 = 2,
        复位 = 3

    }
    public enum EmergencyStopEnum
    {
        急停启动 = 1,
        急停取消 = 2

    }
    public enum MagnificationEnum
    {
        X1 = 1,
        X10 = 2,
        X45 = 3,
        X200 = 4
    }
    public enum PLCTypeEnum
    {
        M1,
        M0
    }
}
