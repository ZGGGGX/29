using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.InkjetModels.WaveModel
{
    public class WaveJob
    {
        public bool JobFinished = true;
        public bool working;
        public bool jobOver;
        public LinkedList<WaveCode> jobList = null;
        private int totalLines = 0;
        private int linesSend = 0;
        public bool dataReady = false;

        public WaveJob()
        {
            jobList = new LinkedList<WaveCode>();
        }

        public void Push(List<byte[]> waveCmd)
        {
            working = true;
            jobOver = false;
            jobList.Clear();
            totalLines = 0;
            linesSend = 0;
            foreach (var item in waveCmd)
            {
                WaveCode wcode = new WaveCode(item);
                jobList.AddLast(wcode);
                totalLines++;
            }
            dataReady = true;
        }

        public WaveCode PeekData()
        {
            if (jobList.Count == 0) return null;
            return jobList.First.Value;
        }

        public WaveCode PopData()
        {
            WaveCode gc = null;
            bool tempfinished = false;
            lock (jobList)
            {
                if (jobList.Count == 0) return null;
                try
                {
                    gc = jobList.First.Value;
                    jobList.RemoveFirst();
                    linesSend++;
                }
                catch { };
                tempfinished = jobList.Count == 0;
            }
            if (tempfinished)
            {
                jobOver = true;
                working = false;
                dataReady = false;
                //jobFinished = DateTime.Now;
                //long ticks = (jobFinished.Ticks - jobStarted.Ticks) / 4500;
                //long hours = ticks / 3600000;
                //ticks -= 3600000 * hours;
                //long min = ticks / 60000;
                //ticks -= 60000 * min;
                //long sec = ticks / 450;
            }
            return gc;
        }
    }
}
