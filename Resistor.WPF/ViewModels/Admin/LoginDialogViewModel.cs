using Resistor.WPF.Evnets;
using Resistor.WPF.Services;
using Resistor.WPF.Views.Admin;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Window = HandyControl.Controls.Window;
namespace Resistor.WPF.ViewModels.Admin
{
    public class LoginDialogViewModel : BindableBase
    {
        private readonly IAuthenticationService _authService;
        private readonly IEventAggregator _eventAggregator;
        private string _username;
        private string _errorMessage;

        private string _password; // 新增密码属性
        private bool _hasError;

        public LoginDialogViewModel(IAuthenticationService authService, IEventAggregator eventAggregator)
        {
            _authService
    = authService;
            _eventAggregator
    = eventAggregator;

            LoginCommand
    = new DelegateCommand(async () => await LoginAsync());
            RegisterCommand
    = new DelegateCommand(async () => await RegisterAsync());
            CancelCommand
    = new DelegateCommand(() =>
    {
        // 关闭对话框
        System.Windows.Application.Current.Windows.OfType<LoginDialogView>().FirstOrDefault()?.Close();
    });
        }

        public string
     Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string
         Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string
     ErrorMessage
        {
            get => _errorMessage;
            set
            {
                SetProperty(ref _errorMessage, value);
                HasError
    = !string.IsNullOrEmpty(value);
            }
        }

        public bool
     HasError
        {
            get => _hasError;
            set => SetProperty(ref _hasError, value);
        }

        public DelegateCommand LoginCommand { get; }
        public DelegateCommand RegisterCommand { get; }
        public DelegateCommand CancelCommand { get; }
        private async Task LoginAsync()
        {
            try
            {
                ErrorMessage
    = string.Empty;

                if (string.IsNullOrWhiteSpace(Username))
                {
                    ErrorMessage
    = "请输入用户名";
                    return;
                }

                // 直接使用绑定的密码属性
                if (string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage
    = "请输入密码";
                    return;
                }

                var result = await _authService.LoginAsync(Username, Password);
                if (result.Success)
                {
                    _eventAggregator
    .GetEvent<AdminLoginSuccessEvent>().Publish(result.User);
                    CloseDialog();
                }
                else
                {
                    ErrorMessage
    = result.Message;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage
    = $"登录异常: {ex.Message}";
            }
        }

        private async Task RegisterAsync()
        {
            try
            {
                ErrorMessage
    = string.Empty;

                if (string.IsNullOrWhiteSpace(Username))
                {
                    ErrorMessage
    = "请输入用户名";
                    return;
                }

                // 直接使用绑定的密码属性
                if (string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage
    = "请输入密码";
                    return;
                }

                if (Username.Length < 3)
                {
                    ErrorMessage
    = "用户名至少需要3个字符";
                    return;
                }

                if (Password.Length < 6)
                {
                    ErrorMessage
    = "密码至少需要6个字符";
                    return;
                }

                bool hasAdmin = await _authService.HasAdminAccount();
                if (hasAdmin)
                {
                    Growl
    .Warning("系统已存在管理员账户，无法重复注册");
                    ErrorMessage
    = "系统已存在管理员账户";
                    return;
                }

                // 确认密码对话框
                var confirmDialog = new InputDialogView
                {
                    Owner
    = this.GetCurrentWindow(),
                    Title
    = "确认密码",
                    Message
    = "请再次输入密码:",
                    IsPassword
    = true
                };

                if (confirmDialog.ShowDialog() == true)
                {
                    var confirmPassword = confirmDialog.Value;

                    if (Password != confirmPassword)
                    {
                        ErrorMessage
    = "两次输入的密码不一致";
                        return;
                    }

                    var result = await _authService.RegisterAdminAsync(Username, Password, confirmPassword);

                    if (result.Success)
                    {
                        Growl
    .Success("管理员账号注册成功！");
                        ErrorMessage
    = "注册成功，请登录";

                        // 清空密码
                        Password
    = string.Empty;
                    }
                    else
                    {
                        ErrorMessage
    = result.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage
    = $"注册异常: {ex.Message}";
            }
        }

        //辅助方法：获取当前窗口
        private System.Windows.Window GetCurrentWindow()
        {
            foreach (Window window in System.Windows.Application.Current.Windows)
            {
                if (window.DataContext == this)
                {
                    return window;
                }
            }
            return System.Windows.Application.Current.MainWindow;
        }

        private void CloseDialog()
        {
            //    // 方法1：直接关闭当前对话框（如果知道是对话框）
            //    if (this is IDialogAware dialog)
            //    {
            //        dialog
            //.RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
            //    }

            // 方法2：通过更精确的方式查找对话框
            var dialogWindow = System.Windows.Application.Current.
        Windows
                .OfType<HandyControl.Controls.Window>()
                .FirstOrDefault(w => w.DataContext == this && w != System.Windows.Application.Current.MainWindow);

            dialogWindow
        ?.Close();

            //    // 方法3：如果使用 Prism 对话框服务
            //    RequestClose
            //?.Invoke(new DialogResult(ButtonResult.OK));
        }

        private async Task OnRegisterAsync()
        {
            try
            {
                ErrorMessage = string.Empty;

                // 基本验证
                if (string.IsNullOrWhiteSpace(Username))
                {
                    ErrorMessage = "请输入用户名";
                    return;
                }

                var passwordBox = System.Windows.Application.Current.Windows.OfType<LoginDialogView>()
                    .FirstOrDefault()?.FindName("PasswordBox") as PasswordBox;

                var password = passwordBox?.Password;
                if (string.IsNullOrWhiteSpace(password))
                {
                    ErrorMessage = "请输入密码";
                    return;
                }

                if (Username.Length < 3)
                {
                    ErrorMessage = "用户名至少需要3个字符";
                    return;
                }

                if (password.Length < 6)
                {
                    ErrorMessage = "密码至少需要6个字符";
                    return;
                }

                // 检查是否已有管理员
                bool hasAdmin = await _authService.HasAdminAccount();
                if (hasAdmin)
                {
                    Growl.Warning("系统已存在管理员账户，无法重复注册");
                    ErrorMessage = "系统已存在管理员账户";
                    return;
                }

                // 确认密码
                var confirmDialog = new InputDialogView
                {
                    Owner = System.Windows.Application.Current.Windows.OfType<LoginDialogView>().FirstOrDefault(),
                    Title = "确认密码",
                    Message = "请再次输入密码:",
                    IsPassword = true
                };

                if (confirmDialog.ShowDialog() == true)
                {
                    var confirmPassword = confirmDialog.Value;

                    if (password != confirmPassword)
                    {
                        ErrorMessage = "两次输入的密码不一致";
                        return;
                    }

                    var result = await _authService.RegisterAdminAsync(Username, password, confirmPassword);

                    if (result.Success)
                    {
                        Growl.Success("管理员账号注册成功！");
                        ErrorMessage = "注册成功，请登录";

                        // 清空密码框
                        if (passwordBox != null)
                        {
                            passwordBox.Password = string.Empty;
                        }
                    }
                    else
                    {
                        ErrorMessage = result.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"注册异常: {ex.Message}";
            }
        }
    
    }
}
