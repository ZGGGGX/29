using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.RtcpModels
{
    // 顶层容器
    public class CalibrationModule:BindableBase
    {
        public string Name {  get; set; }
        public string CoordinateSystem {  get; set; }
        //public List<ToolHead> ToolHeads { get; set; } = new List<ToolHead>();
        public ToolHead ActiveToolHead {  get; set; }
        private bool isSelected;
        public bool IsSelected { get => isSelected; set => SetProperty(ref isSelected, value); }
    }

   
}
