using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.CNC.Lynuc
{
    public class LynucDriveBase
    {
        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="iP"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_new_connect(string iP);
        /// <summary>
        /// 断开
        /// </summary>
        /// <param name="nHandle"></param>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void remote_close(int nHandle);
        /*
        *描  述：修改PLC变量
        *参  数：
            nHandle:句柄 
            PLCAdress:PLC变量对应地址  
            type：变量类型 分为两种 MO:1  MI:0
            val:目标值
        *返回值：int  0：成功 -2:未建立连接 -6:发送失败 -7：接收失败 -11：PLC变量名错误
        */
        //2.6.1.1版本接口兼容
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_write_plc_variable_2(int nHandle, string PLCAdress, int type, ulong val);
        /*
        *描  述：读宏变量
        *参  数：int nHandle：句柄 int nMacro：宏变量号 double* val：读取的数据存放位置
        *返回值：int  0：成功 -2:未建立连接 -5：宏变量号错误 -6:发送失败 -7：接收失败
        */
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_read_macro_p(int nHandle, int nMacro, ref double val);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <param name="nMacro"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_write_macro(int nHandle, int nMacro, double val);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nName"></param>
        /// <param name="type"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int write_plc_variable(string nName, int type, ulong val);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_connect_status(int nHandle);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <param name="chFileName"></param>
        /// <param name="nPath"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_upload_file(int nHandle, string chFileName, int nPath);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <param name="chFileName"></param>
        /// <param name="nPath"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_delete_file(int nHandle, string chFileName, int nPath);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <param name="nChannel"></param>
        /// <param name="chFileName"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_open_file(int nHandle, int nChannel, string chFileName);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <param name="chFileName"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_get_open_file_name(int nHandle, StringBuilder chFileName);

        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_get_file_last_modified_time(int nHandle, string chFilePath, ref int nLastModifiedTime);



        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_get_exe_file_md5sum(int nHandle, int nPath, StringBuilder buf);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int remote_get_process(int nHandle);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <param name="errormessage"></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int remote_get_errormessage(int nHandle, [MarshalAs(UnmanagedType.LPStr)] StringBuilder errormessage);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nHandle"></param>
        /// <param name="nChannel"></param>
        /// <param name=""></param>
        /// <returns></returns>
        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int remote_run_string(int nHandle, int nChannel, string buf);

        [DllImport("./RemoteComm.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
        public static extern int remote_read_plc_variable_p_2(int nHandle, string variableName, int type, ref long val);





    }
}
