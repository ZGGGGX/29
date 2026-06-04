using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.ViewModels.CNCHelper.Motion
{
    public class MotionViewModel : INavigationAware
    {
        IRegionManager _regionManager;
        public MotionViewModel(IRegionManager regionManager) { 
        
            _regionManager = regionManager;
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            _regionManager.RequestNavigate("PosCalibrationRegion", "PosCalibrationView");
            _regionManager.RequestNavigate("QuickMoveRegion", "QuickMoveView");
            _regionManager.RequestNavigate("CoordinateControlRegion", "CoordinateControlView");

        }
    }
}
