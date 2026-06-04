using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Resistor.WPF.Resources
{
    /// <summary>
    /// 全局单例资源字典（只加载一次，解决重复加载卡顿）
    /// </summary>
    public class SharedResources
    {
        private static ResourceDictionary _instance;

        public static ResourceDictionary
 Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance
= new ResourceDictionary
{
    Source
= new Uri("pack://application:,,,/Resistor.WPF;component/Resources/AllResources.xaml")
};
                }
                return _instance;
            }
        }
    }
}
