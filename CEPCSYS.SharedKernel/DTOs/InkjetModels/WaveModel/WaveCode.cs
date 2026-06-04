using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel
{
    public class WaveCode
    {
        private byte[] cmdtext = new byte[8];
        private string sendType = "";
        int sendcmdnum = 0;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="text"></param>
        public WaveCode(byte[] text)
        {
            cmdtext = text;
            Parse();
        }

        /// <summary>
        /// 输出字节
        /// </summary>
        /// <returns></returns>
        public string toString()
        {
            return BitConverter.ToString(cmdtext, 0).Replace("-", " ").ToUpper();
        }

        /// <summary>
        /// 解析命令
        /// </summary>
        private void Parse()
        {
            if (cmdtext[0] == ProtocolCmdV3.WRRAM)
            {
                sendcmdnum = ProtocolCmdV3.WAVENUM + 3;
            }
            if (cmdtext[0] == ProtocolCmdV3.WRDATA)
            {
                switch (cmdtext[1])
                {
                    case ProtocolCmdV3.ADDRVER:
                        sendcmdnum = ProtocolCmdV3.VERNUM + 3;
                        break;
                    case ProtocolCmdV3.ADDRMODE:
                        sendcmdnum = ProtocolCmdV3.MODENUM + 3;
                        break;
                    case ProtocolCmdV3.ADDRBRUST:
                        sendcmdnum = ProtocolCmdV3.BURSTNUM + 3;
                        break;
                    case ProtocolCmdV3.ADDRFREQ:
                        sendcmdnum = ProtocolCmdV3.FREQNUM + 3;
                        break;
                    case ProtocolCmdV3.ADDRCMD:
                        sendcmdnum = ProtocolCmdV3.CMDNUM + 3;
                        break;
                    case ProtocolCmdV3.ADDRLDELAY:
                        sendcmdnum = ProtocolCmdV3.LDELAYNUM + 3;
                        break;
                    case ProtocolCmdV3.ADDRLHIGH:
                        sendcmdnum = ProtocolCmdV3.LHIGHNUM + 3;
                        break;
                    default:
                        break;
                }
            }
            if (cmdtext[0] == ProtocolCmdV3.REDATA)
            {
                switch (cmdtext[1])
                {
                    case ProtocolCmdV3.ADDRVER:
                        sendcmdnum = ProtocolCmdV3.VERNUM + 2;
                        break;
                    case ProtocolCmdV3.ADDRMODE:
                        sendcmdnum = ProtocolCmdV3.MODENUM + 2;
                        break;
                    case ProtocolCmdV3.ADDRBRUST:
                        sendcmdnum = ProtocolCmdV3.BURSTNUM + 1;
                        break;
                    case ProtocolCmdV3.ADDRFREQ:
                        sendcmdnum = ProtocolCmdV3.FREQNUM + 1;
                        break;
                    case ProtocolCmdV3.ADDRCMD:
                        sendcmdnum = ProtocolCmdV3.CMDNUM + 2;
                        break;
                    case ProtocolCmdV3.ADDRLDELAY:
                        sendcmdnum = ProtocolCmdV3.LDELAYNUM + 1;
                        break;
                    case ProtocolCmdV3.ADDRLHIGH:
                        sendcmdnum = ProtocolCmdV3.LHIGHNUM + 1;
                        break;
                    default:
                        break;
                }
            }
        }

        


        /// <summary>
        /// 
        /// </summary>
        public int CmdType { get; set; }

        //属性
        public byte[] Cmdtext
        {
            get { return cmdtext; }
            set
            {
                cmdtext = value;
            }
        }

        public string SendType
        {
            get { return sendType; }
            set
            {
                sendType = value;
            }
        }

        public int SendByteNum()
        {
            return sendcmdnum;
        }

        public int GetIndex()
        {
            if (cmdtext[1] == ProtocolCmdV3.WRRAM)
            {
                return cmdtext[3];
            }
            else return 0;
        }

        internal int GetCMDType()
        {
            return CmdType;
        }
    }
}
