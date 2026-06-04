using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Resistor.WPF.Views.Visions.Cameras
{
    /// <summary>
    /// SettingDialog.xaml 的交互逻辑
    /// </summary>
    public partial class SettingDialog : UserControl
    {
        public SettingDialog()
        {
            InitializeComponent();
        
        }
    }
    // 包装类1：整数对话框
    public class IntSettingDialog : UserControl
    {
        public IntSettingDialog()
        {
            // 直接创建 SettingDialog 实例作为内容
            var settingDialog = new SettingDialog();
            Content = settingDialog;
        }
    }

    // 包装类2：浮点数对话框
    public class FloatSettingDialog : UserControl
    {
        public FloatSettingDialog()
        {
            Content = new SettingDialog();
        }
    }

    // 包装类3：双精度对话框
    public class DoubleSettingDialog : UserControl
    {
        public DoubleSettingDialog()
        {
            Content = new SettingDialog();
        }
    }
}
