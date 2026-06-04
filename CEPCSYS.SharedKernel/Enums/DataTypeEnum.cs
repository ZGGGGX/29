using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Enums
{
    public enum DataTypeEnum
    {

        Bool = 0,        //bool 【DBX】(1 bit)
        Byte = 1,    // byte 【DBB】无符号字节 (8 bits)
        Word = 2,    // ushort 【DBW】 16位无符号整数
        DWord = 3,   // uint 【DBD】32位无符号整数
        Int = 4,     // short 【DBW】16位有符号整数
        DInt = 5,    // int 【DBD】32位有符号整数
        Real = 6,    // float 【DBD】IEEE 754 浮点数 (32 bits)
        String = 7, // string 【DBB】ASCII字符串
        Timer = 8,   // TimeSpan 【DBW】PLC定时器值
        Counter = 9,// int 【DBW】PLC计数器值

        //// 特殊工业类型
        //BCD = 8,     // 二进制编码十进制

        //WString = 12,// Unicode字符串

        //// 扩展类型
        //DateTime = 13, // PLC时间戳
        //Struct = 14 ,   // 自定义结构体
        //    LReal = 7,   // 双精度浮点数 (64 bits)

    }
}
