using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel
{
    public class TrapezoidWave
    {
        //====================================Trap参数及函数定义==================================================
        int[] Trap_Xaxis_Points = new int[6];
        double[] Trap_Yaxis_Points = new double[7];
        int[] Trap_X_duan = new int[6];
        public List<byte[]> Tridatalist = new List<byte[]>();
        public PointF[] Tridatapoint = new PointF[6];
        #region 计算波形拐点x轴坐标
        /// <summary>
        /// 计算波形拐点x轴坐标
        /// </summary>
        /// <param name="riseTime"></param>
        /// <param name="dwellTime"></param>
        /// <param name="fallTime"></param>
        /// <param name="echoTime"></param>
        /// <param name="riseTime2"></param>
        private bool configTrapWaveDataX(int riseTime, int dwellTime, int fallTime, int echoTime, int riseTime2)
        {
            Trap_X_duan[0] = riseTime * 10;
            Trap_X_duan[1] = dwellTime * 10;
            Trap_X_duan[2] = fallTime * 10;
            Trap_X_duan[3] = echoTime * 10;
            Trap_X_duan[4] = riseTime2 * 10;
            Trap_X_duan[5] = 512 - Trap_X_duan[0] - Trap_X_duan[1] - Trap_X_duan[2] - Trap_X_duan[3] - Trap_X_duan[4];
            if (Trap_X_duan[5] < 0)
            {
                //MessageBox.Show(
                //     "波形持续时间太长，内存模块已满",
                //     "警告"
                //    );
                return false;
            }

            //每隔0.1us发送一个数
            Trap_Xaxis_Points[0] = 0;
            Trap_Xaxis_Points[1] = Trap_Xaxis_Points[0] + riseTime * 10;
            Trap_Xaxis_Points[2] = Trap_Xaxis_Points[1] + dwellTime * 10;
            Trap_Xaxis_Points[3] = Trap_Xaxis_Points[2] + fallTime * 10;
            Trap_Xaxis_Points[4] = Trap_Xaxis_Points[3] + echoTime * 10;
            Trap_Xaxis_Points[5] = Trap_Xaxis_Points[4] + riseTime2 * 10;
            return true;
        }
        #endregion

        # region
        /// <summary>
        /// 配置Y轴
        /// </summary>
        /// <param name="idleV"></param>
        /// <param name="dwellV"></param>
        /// <param name="EchoV"></param>
        private void configTrapWaveDataY(int idleV, int dwellV, int EchoV)
        {

            Trap_Yaxis_Points[0] = calculateTrapYByte(idleV);
            Trap_Yaxis_Points[1] = calculateTrapYByte(dwellV);
            Trap_Yaxis_Points[2] = Trap_Yaxis_Points[1];
            Trap_Yaxis_Points[3] = calculateTrapYByte(EchoV);
            Trap_Yaxis_Points[4] = Trap_Yaxis_Points[3];
            Trap_Yaxis_Points[5] = Trap_Yaxis_Points[0];
            Trap_Yaxis_Points[6] = Trap_Yaxis_Points[0];
        }
        #endregion

        #region
        private double calculateTrapYByte(int value)
        {
            if (value >= 0)
            {
                return 255 - (128 * value / 120 + 127);
            }
            else
            {
                return 128 * Math.Abs(value) / 120 + 127;
            }
        }
        #endregion

        #region
        public List<byte[]> calculateTrapWaveData(int[] para)
        {
            int[] wavedata = new int[512];
            Tridatalist.Clear();
            Array.Clear(Tridatapoint, 0, Tridatapoint.Length);
            //----------------------------------------------------------------
            if (!configTrapWaveDataX(para[0], para[1], para[2], para[3], para[4]))
                return Tridatalist;
            configTrapWaveDataY(para[5], para[6], para[7]);
            //---------------------------填充点数组---------------------------------------------
            Tridatapoint[0] = new PointF(Trap_Xaxis_Points[0], (float)Trap_Yaxis_Points[0]);
            Tridatapoint[1] = new PointF(Trap_Xaxis_Points[1], (float)Trap_Yaxis_Points[1]);
            Tridatapoint[2] = new PointF(Trap_Xaxis_Points[2], (float)Trap_Yaxis_Points[2]);
            Tridatapoint[3] = new PointF(Trap_Xaxis_Points[3], (float)Trap_Yaxis_Points[3]);
            Tridatapoint[4] = new PointF(Trap_Xaxis_Points[4], (float)Trap_Yaxis_Points[4]);
            Tridatapoint[5] = new PointF(Trap_Xaxis_Points[5], (float)Trap_Yaxis_Points[5]);
            //---------------------------各段的斜率
            double Kti1 = (Trap_Yaxis_Points[1] - Trap_Yaxis_Points[0]) / Trap_X_duan[0];
            double Kti2 = (Trap_Yaxis_Points[2] - Trap_Yaxis_Points[1]) / Trap_X_duan[1];
            double Kti3 = (Trap_Yaxis_Points[3] - Trap_Yaxis_Points[2]) / Trap_X_duan[2];
            double Kti4 = (Trap_Yaxis_Points[4] - Trap_Yaxis_Points[3]) / Trap_X_duan[3];
            double Kti5 = (Trap_Yaxis_Points[5] - Trap_Yaxis_Points[4]) / Trap_X_duan[4];
            double Kti6 = (Trap_Yaxis_Points[6] - Trap_Yaxis_Points[5]) / Trap_X_duan[5];
            //--------------------------计算各段的点
            for (int i = 0; i < 512; i++)
            {
                if (i < Trap_Xaxis_Points[1])
                {
                    wavedata[i] = Convert.ToInt32(Trap_Yaxis_Points[0]) + Convert.ToInt32(Kti1 * (i - Trap_Xaxis_Points[0]));
                }
                else if (i < Trap_Xaxis_Points[2])
                {
                    wavedata[i] = Convert.ToInt32(Trap_Yaxis_Points[1]) + Convert.ToInt32(Kti2 * (i - Trap_Xaxis_Points[1]));
                }
                else if (i < Trap_Xaxis_Points[3])
                {
                    wavedata[i] = Convert.ToInt32(Trap_Yaxis_Points[2]) + Convert.ToInt32(Kti3 * (i - Trap_Xaxis_Points[2]));
                }
                else if (i < Trap_Xaxis_Points[4])
                {
                    wavedata[i] = Convert.ToInt32(Trap_Yaxis_Points[3]) + Convert.ToInt32(Kti4 * (i - Trap_Xaxis_Points[3]));
                }
                else if (i < Trap_Xaxis_Points[5])
                {
                    wavedata[i] = Convert.ToInt32(Trap_Yaxis_Points[4]) + Convert.ToInt32(Kti5 * (i - Trap_Xaxis_Points[4]));
                }
                else
                {
                    wavedata[i] = Convert.ToInt32(Trap_Yaxis_Points[5]) + Convert.ToInt32(Kti6 * (i - Trap_Xaxis_Points[5]));
                }

            }
            //-------------------------------填充List
            for (int i = 0; i < 128; i++)
            {
                byte[] wavedatacmd = new byte[8];

                wavedatacmd[0] = ProtocolCmdV3.WRRAM;
                wavedatacmd[1] = BitConverter.GetBytes(i)[0];
                wavedatacmd[2] = ProtocolCmdV3.WAVENUM;
                wavedatacmd[3] = BitConverter.GetBytes(wavedata[i * 4 + 3])[0];
                wavedatacmd[4] = BitConverter.GetBytes(wavedata[i * 4 + 2])[0];
                wavedatacmd[5] = BitConverter.GetBytes(wavedata[i * 4 + 1])[0];
                wavedatacmd[6] = BitConverter.GetBytes(wavedata[i * 4])[0];

                Tridatalist.Add(wavedatacmd);
            }

            return Tridatalist;
        }
        #endregion

        #region

        #endregion


    }
}
