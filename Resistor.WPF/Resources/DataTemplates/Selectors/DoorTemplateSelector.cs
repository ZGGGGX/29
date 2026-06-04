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
    public class DoorTemplateSelector:DataTemplateSelector
    {
        public DataTemplate FrontLockTemplate { get; set; }
        public DataTemplate LockTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is DoorInfo entity)
            {
                // 根据实体属性决定使用哪个模板
                return entity.DoorName == "前门" ? FrontLockTemplate : LockTemplate;
            }
            return base.SelectTemplate(item, container);
        }
    }
}
