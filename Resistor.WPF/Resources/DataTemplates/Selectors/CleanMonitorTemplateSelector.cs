using CEPCSYS.SharedKernel.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Resistor.WPF.Resources.DataTemplates.Selectors
{
     public class CleanMonitorTemplateSelector : DataTemplateSelector
    {
        public DataTemplate ZXYDFTemplate { get; set; }
        public DataTemplate PMTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is 清洗装置参数 entity)
            {
                // 根据实体属性决定使用哪个模板
                return entity.HeadName == "喷墨打印头" ? PMTemplate : ZXYDFTemplate;
            }
            return base.SelectTemplate(item, container);
        }
    }
}
