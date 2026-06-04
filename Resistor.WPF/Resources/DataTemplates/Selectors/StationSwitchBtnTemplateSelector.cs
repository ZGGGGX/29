
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Resistor.WPF.Resources.DataTemplates.Selectors
{
    public class StationSwitchBtnTemplateSelector : DataTemplateSelector
    {

    
        // 定义两种不同的模板属性
        public DataTemplate YLJTemplate { get; set; }
        public DataTemplate NormalTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            // 获取 ItemsControl
            var itemsControl = ItemsControl.ItemsControlFromItemContainer(container);
            if (itemsControl != null && itemsControl.Tag is UserControl userControl)
            {
                //var viewModel = userControl.DataContext as ModeSelectViewModel;
                //if (viewModel != null)
                //{
                //    // 根据ViewModel的设备类型选择
                //    if (viewModel.DeviceType == "5X_原理机")
                //        return YLJTemplate;
                //    else
                //        return NormalTemplate;
                //}
            }
           

            return NormalTemplate;
        }
    }
}
