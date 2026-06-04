using CEPCSYS.SharedKernel.DTOs.CNCHelper;
using Resistor.WPF.Models;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Resistor.WPF.ViewModels.CNCHelper
{
    public class CNCHelperViewModel:BindableBase,INavigationAware
    {
        public IRegionManager _regionManager;


        public CNCHelperViewModel(IRegionManager regionManager)
        {
            _regionManager = regionManager;

            // 初始化示例数据
        }

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            _regionManager.RequestNavigate("RtcpRegion", "RtcpView");
            _regionManager.RequestNavigate("CNCFileManageRegion", "CNCFileManageView");
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }
    }
    }

