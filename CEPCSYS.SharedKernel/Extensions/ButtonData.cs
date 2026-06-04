using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Extensions
{
    public class ButtonData:BindableBase
    {
        public int data { get; set; }
        //过滤次数
        public int count { get;set;}

        public bool start {  get;set;}

        public void SetSendData(int sendData)
        {
            data = sendData;
            start = true;
        }

        public void SetValue(int receiveData)
        {
            if (start)
            {
                count++;
                if (count > 10)
                {
                    data = receiveData;
                    start = false;
                    count = 0;
                }
            }
            else
                data = receiveData;

            
        }
    }
}
