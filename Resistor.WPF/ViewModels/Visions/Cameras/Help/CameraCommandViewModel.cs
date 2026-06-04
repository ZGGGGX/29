using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Resistor.WPF.ViewModels.Visions.Cameras.Help
{

    /// <summary>
    /// 描述一个相机命令按钮的ViewModel
    /// </summary>
    public class CameraCommandViewModel : BindableBase
    {
        // 基本属性
        private string _name;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _icon;
        public string Icon
        {
            get => _icon;
            set => SetProperty(ref _name, value);
        }

        private string _toolTip;
        public string ToolTip
        {
            get => _toolTip;
            set => SetProperty(ref _toolTip, value);
        }

        private string _category;
        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        private int _order;
        public int Order
        {
            get => _order;
            set => SetProperty(ref _order, value);
        }

        // 🔥 按钮类型
        private ButtonType _buttonType = ButtonType.PushButton;
        public ButtonType ButtonType
        {
            get => _buttonType;
            set => SetProperty(ref _buttonType, value);
        }

        // 🔥 命令
        private ICommand _command;
        public ICommand Command
        {
            get => _command;
            set => SetProperty(ref _command, value);
        }

        // 🔥 可见性和启用状态（你问的核心问题）
        private bool _isVisible = true;
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        private bool _isEnabled = true;
        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        }

        // 🔥 ToggleButton特有
        // 🔥 新增：状态变化事件
        public event EventHandler<bool> StateChanged;
        private bool _isChecked;
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (SetProperty(ref _isChecked, value))
                {
                    // 触发状态变化事件
                    StateChanged?.Invoke(this, value);
                }
            }
        }

        // 🔥 新增：更新状态（从外部）
        public void UpdateState(bool newState, bool triggerEvent = false)
        {
            if (_isChecked != newState)
            {
                _isChecked
    = newState;
                RaisePropertyChanged(nameof(IsChecked));

                if (triggerEvent)
                {
                    StateChanged
    ?.Invoke(this, newState);
                }
            }
        }
        // 🔥 RadioButton特有
        private string _groupName;
        public string GroupName
        {
            get => _groupName;
            set => SetProperty(ref _groupName, value);
        }

        // 🔥 Tag（额外的自定义数据）
        private object _tag;
        public object Tag
        {
            get => _tag;
            set => SetProperty(ref _tag, value);
        }

        // 🔥 样式相关
        //private string _styleName;
        //public string StyleName
        //{
        //    get => _styleName;
        //    set => SetProperty(ref _styleName, value);
        //}
        private string _styleName;
        public string StyleName
        {
            get => _styleName;
            set
            {
                // 使用 SetProperty 来通知属性变化
                if (SetProperty(ref _styleName, value))
                {
                    // 当 StyleName 变化时，也通知 ButtonStyle 属性变化
                    RaisePropertyChanged(nameof(ButtonStyle));
                }
            }
        }

        // 只读属性，返回实际的 Style 对象
        public Style ButtonStyle
        {
            get
            {
                if (!string.IsNullOrEmpty(StyleName))
                {
                    // 从资源中获取样式
                    var style = System.Windows.Application.Current.TryFindResource(StyleName) as Style;
                    return style;
                }
                return null;
            }
        }

        private Brush _backgroundColor;
        public Brush BackgroundColor
        {
            get => _backgroundColor;
            set => SetProperty(ref _backgroundColor, value);
        }

        private Brush _foregroundColor;
        public Brush ForegroundColor
        {
            get => _foregroundColor;
            set => SetProperty(ref _foregroundColor, value);
        }

        // 🔥 按钮大小
        private double _width = double.NaN;
        public double Width
        {
            get => _width;
            set => SetProperty(ref _width, value);
        }

        private double _height = double.NaN;
        public double Height
        {
            get => _height;
            set => SetProperty(ref _height, value);
        }

        // 🔥 构造方法
        public CameraCommandViewModel() { }

        public CameraCommandViewModel(string name, ICommand command)
        {
            Name = name;
            Command = command;
        }

        public CameraCommandViewModel(string name, ICommand command, ButtonType buttonType)
        {
            Name = name;
            Command = command;
            ButtonType = buttonType;
        }

        // 🔥 辅助方法
        public void Hide()
        {
            IsVisible = false;
        } 

        public void Show()
        {
            IsVisible = true;
        }

        public void Enable()
        {
            IsEnabled = true;
        }

        public void Disable()
        {
            IsEnabled = false;
        }

        public void Toggle()
        {
            IsChecked = !IsChecked;
        }
    }

    public enum ButtonType
    {
        PushButton,     // 普通按钮
        ToggleButton,   // 开关按钮
        RadioButton,    // 单选按钮
        DropDownButton, // 下拉按钮
        SplitButton,    // 分割按钮
        Hyperlink,      // 超链接
        IconButton      // 图标按钮
    }

}
