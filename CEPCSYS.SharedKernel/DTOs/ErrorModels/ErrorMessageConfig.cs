using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.ErrorModels
{
    public class ErrorMessageConfig
    {
        //public List<ErrorMessage> CNCErrorMsg { get; set; }
        //public List<ErrorMessage> PiezoErrorMsg { get; set; }
        //public List<ErrorMessage> HeatErrorMsg { get; set; }
        //public List<ErrorMessage> InkjetErrorMsg { get; set; }
       

        public List<PlcErrorMessage> PlcErrorMsg { get; set; }
    }
}
