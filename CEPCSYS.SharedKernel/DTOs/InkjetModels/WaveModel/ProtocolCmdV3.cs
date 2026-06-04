using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel
{
public static class ProtocolCmdV3
    {

#if SIM
    public const int JETFREQDEF            =  0x05 ;       //default freq
    public const int BURSTDEF              =  0x05 ;       //default burst
    public const int LEDDELAYDEF           =  0x05 ;       //default burst
    public const int LEDHIGHDEF            =  0x01 ;
    public const int DEFAULT_20US	        =  0x14 ;
    public const int DEFAULT_WAVE_DURATION =  0x02 ;	
#else
        public const int JETFREQDEF = 9999;       //default freq
        public const int BURSTDEF = 10;       //default burst
        public const int LEDDELAYDEF = 5;       //default burst
        public const int LEDHIGHDEF = 16;
        public const int DEFAULT_20US = 199;
        public const int DEFAULT_WAVE_DURATION = 2;
#endif
        //==============================================================
        //------------- One-Level -- header -----------------
        //==============================================================
        public const byte WRRAM = 0x01;	    //1
        public const byte RERAM = 0x02; 	//2
        public const byte WRDATA = 0x04;    //4
        public const byte REDATA = 0x08;    //8
        //==============================================================

        //==============================================================
        //------------- Version -----------------
        //==============================================================
        public const byte VERSION = 31;
        public const byte DATANUM = 2;

        //==============================================================
        //------------- TWO-Level -- addr -----------------
        //==============================================================
        public const byte ADDRVER = 0x01;     //write Version
        public const byte ADDRMODE = 0x02;     //2Write ram head
        public const byte ADDRFREQ = 0x04;     //Write data head
        public const byte ADDRBRUST = 0x08;     //Write cmd head
        public const byte ADDRLDELAY = 0x10;     //Read com head 
        public const byte ADDRLHIGH = 0x20;
        public const byte ADDRCMD = 0x40;     //

        //==============================================================
        //-------------THREE LEVEL-- reg num-----------------
        //==============================================================
        public const byte WAVENUM = 4;
        public const byte VERNUM = 1;
        public const byte MODENUM = 1;
        public const byte FREQNUM = 2;
        public const byte BURSTNUM = 2;
        public const byte LDELAYNUM = 2;
        public const byte LHIGHNUM = 2;
        public const byte CMDNUM = 1;

        //============================================================== 
        //------------- SWITCH CMD-------------------
        //==============================================================
        public const byte JETSTART = 0x01;   //stop inject
        public const byte JETSTOP = 0x02;   //start inject
        public const byte PWMSTART = 0x04;   //pwm start
        public const byte PWMSTOP = 0x08;   //pwm stop
        public const byte BURSTART = 0x10;   //Burst start 
        public const byte BURSTOP = 0x20;
        public const byte LEDSTART = 0x40;
        public const byte LEDSTOP = 0x80;

        //=============================================================
        //------------- SWITCH MODE------------------
        //==============================================================
        public const byte MNORMAL = 0x11;       //normal mode
        public const byte MBURST = 0x22;       //burst mode
        public const byte MMCODE = 0x44;       //mcode mode
        public const byte MTTL = 0x88;     	  //ttl mode

    }
}
