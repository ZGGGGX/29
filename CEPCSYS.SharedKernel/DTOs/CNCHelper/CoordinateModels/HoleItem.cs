using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels
{
    /// <summary>
    /// 手动批量模式下单个孔的显示项
    /// </summary>
    public class HoleItem : BindableBase
    {
        private double _x;
        private double _y;
        private bool _isSelected;
        public double X { get => _x; set { SetProperty(ref _x, value); RaisePropertyChanged(nameof(DisplayText)); } }
        public double Y { get => _y; set { SetProperty(ref _y, value); RaisePropertyChanged(nameof(DisplayText)); } }
        public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
        public string DisplayText => $"({X:F2}, {Y:F2})";
    }
}
