using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharenKernel.Extensions
{
    public class CRC16
    {
        public static bool CheckCRC16(byte[] value, ushort poly = 40961, ushort crcInit = ushort.MaxValue)
        {
            if (value == null || !value.Any())
            {
                throw new ArgumentException("生成CRC16的入参有误");
            }

            byte[] cRC = GetCRC16(value, poly, crcInit);
            if (cRC[cRC.Length - 2] == cRC[cRC.Length - 1] && cRC[cRC.Length - 1] == 0)
            {
                return true;
            }

            return false;
        }

        public static byte[] GetCRC16(byte[] value, ushort poly = 40961, ushort crcInit = ushort.MaxValue)
        {
            //默认值 40961 = 0xA001，这是常用的 CRC-16 MODBUS 多项式
            //CRC初始值（默认 0xFFFF） 
            if (value == null || !value.Any())
            {
                throw new ArgumentException("生成CRC16的入参有误");
            }

            ushort num = crcInit;  // 初始化CRC寄存器
            for (int i = 0; i < value.Length; i++)
            {
                num ^= value[i]; // 与当前字节进行异或
                for (int j = 0; j < 8; j++) // 处理每个bit
                { // 核心算法：如果最低位为1，右移并异或多项式；否则只右移
                    num = (num & (true ? 1u : 0u)) != 0 ? (ushort)(num >> 1 ^ poly) : (ushort)(num >> 1);
                }
            }

            byte b = (byte)((num & 0xFF00) >> 8);// 获取CRC高字节
            byte b2 = (byte)(num & 0xFFu); // 获取CRC低字节
              
            // 创建新数组：原始数据 + CRC校验码
            byte[] array = new byte[value.Length + 2];
            value.CopyTo(array, 0);// 复制原始数据
            array[array.Length - 1] = b; // CRC低字节在前（小端序---符合Modbus协议）
            array[array.Length - 2] = b2; // CRC低字节在前（小端序）
            return array;
        }
    }
}
