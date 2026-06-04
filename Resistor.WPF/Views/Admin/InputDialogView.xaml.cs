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

namespace Resistor.WPF.Views.Admin
{
    /// <summary>
    /// InputDialogView.xaml 的交互逻辑
    /// </summary>
    public partial class InputDialogView : HandyControl.Controls.Window
    {
        public string Value { get; set; }
        public string Message { get; set; }
        public bool IsPassword { get; set; }

        public InputDialogView()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // 根据是否是密码显示不同的输入框
            if (IsPassword)
            {
                InputTextBox.Visibility = Visibility.Collapsed;
                InputPasswordBox.Visibility = Visibility.Visible;
                InputPasswordBox.Focus();
            }
            else
            {
                InputTextBox.Visibility = Visibility.Visible;
                InputPasswordBox.Visibility = Visibility.Collapsed;
                InputTextBox.Focus();
            }
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            if (IsPassword)
            {
                // 如果是密码框，从 PasswordBox 获取值
                Value = InputPasswordBox.Password;
            }

            if (string.IsNullOrWhiteSpace(Value))
            {
                MessageBox.Show("请输入内容", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
