using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.Models
{
    /// <summary>
    /// 系统导航菜单实体类
    /// </summary>
    public class MenuBar : BindableBase
    {
        private string icon;
        private string name;
        private string _viewName;
        private bool _isVisible;
        private bool _isSelected;  // 新增选中状态属性

        /// <summary>
        /// 菜单图标
        /// </summary>
        public string Icon
        {
            get { return icon; }
            set { icon = value; }
        }

        // 添加显示用的图标
        //   public object
        //Icon
        //   {
        //       get
        //       {
        //           // 如果是 Unicode 字符
        //           if (icon.StartsWith("&#x"))
        //           {
        //               var hexCode = icon.Replace("&#x", "").Replace(";", "");
        //               int unicodeValue = Convert.ToInt32(hexCode, 16);
        //               return ((char)unicodeValue).ToString();
        //           }
        //           // 如果是字体图标名称
        //           else
        //           {
        //               return Icon;
        //           }
        //       }
        //       set { icon = (string)value; }
        //   }

        /// <summary>
        /// 菜单名称
        /// </summary>
        public string Name
        {
            get => name;
            set => SetProperty(ref name, value);
        }

        private string nameSpace;

        /// <summary>
        /// 菜单命名空间
        /// </summary>
        public string ViewName
        {
            get => _viewName;
            set => SetProperty(ref _viewName, value);
        }
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }


        // 新增：选中状态属性
        public bool
     IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }
    }
}
