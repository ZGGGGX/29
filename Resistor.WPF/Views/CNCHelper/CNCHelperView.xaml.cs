using Resistor.WPF.ViewModels.CNCHelper;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Resistor.WPF.Views.CNCHelper
{
    /// <summary>
    /// CNCHelperView.xaml 的交互逻辑
    /// </summary>
    public partial class CNCHelperView : UserControl
    {
        public CNCHelperView()
        {
            InitializeComponent();
        }
        //private void UploadArea_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        //{
        //    if (DataContext is CNCHelperViewModel vm)
        //    {
        //        vm.UploadCommand.Execute();
        //    }
        //}
    }
}
