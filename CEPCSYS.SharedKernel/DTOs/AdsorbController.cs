using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs
{
    //adsorb吸附
    public class AdsorbController:BindableBase
    {
        public  int AdsorbChannelIndex { get; set; }
        public string AdsorbChannelName { get; set; }
        public CommunicateData AdsorbAddr { get; set; }
        private bool isAdsorb;
        public bool IsAdsorb { get => isAdsorb; set => SetProperty(ref isAdsorb, value); }
    }
}
