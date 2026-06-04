 using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.ViewModels.Visions.Cameras
{// SettingDialogViewModel.cs

    // 基础 ViewModel（非泛型）
    public abstract class SettingDialogViewModelBase : BindableBase, IDialogAware
    {
        private string _title;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private string _description;
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        private string _unit;
        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }

        public event Action<IDialogResult> RequestClose;

        public bool CanCloseDialog() => true;
        public void OnDialogClosed() { }

        public virtual void OnDialogOpened(IDialogParameters parameters)
        {
            // 由具体实现类处理
        }

        public void CloseDialog(object value)
        {
            var result = new DialogResult(ButtonResult.OK);
            result.Parameters.Add("ResultValue", value);
            RequestClose?.Invoke(result);
        }

        public void CancelDialog()
        {
            RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
        }
    }

    // 整数 ViewModel
    public class IntSettingDialogViewModel : SettingDialogViewModelBase
    {
        private int _value;
        public int Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        private int _minValue;
        public int MinValue
        {
            get => _minValue;
            set => SetProperty(ref _minValue, value);
        }

        private int _maxValue;
        public int MaxValue
        {
            get => _maxValue;
            set => SetProperty(ref _maxValue, value);
        }

        private DelegateCommand _confirmCommand;
        public DelegateCommand ConfirmCommand =>
            _confirmCommand ??= new DelegateCommand(() => CloseDialog(Value));

        private DelegateCommand _cancelCommand;
        public DelegateCommand CancelCommand =>
            _cancelCommand ??= new DelegateCommand(CancelDialog);

        public override void OnDialogOpened(IDialogParameters parameters)
        {
            base.OnDialogOpened(parameters);

            // 直接从数据对象获取
            var data = parameters.GetValue<IntSettingDialogData>("Data");

            Title = data.Title;
            Description = data.Description;
            Unit = data.Unit;
            Value = data.Value;
            MinValue = data.MinValue;
            MaxValue = data.MaxValue;
        }
    }

    // 浮点数 ViewModel
    public class FloatSettingDialogViewModel : SettingDialogViewModelBase
    {
        private float _value;
        public float Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        private float _minValue;
        public float MinValue
        {
            get => _minValue;
            set => SetProperty(ref _minValue, value);
        }

        private float _maxValue;
        public float MaxValue
        {
            get => _maxValue;
            set => SetProperty(ref _maxValue, value);
        }

        private DelegateCommand _confirmCommand;
        public DelegateCommand ConfirmCommand =>
            _confirmCommand ??= new DelegateCommand(() => CloseDialog(Value));

        private DelegateCommand _cancelCommand;
        public DelegateCommand CancelCommand =>
            _cancelCommand ??= new DelegateCommand(CancelDialog);

        public override void OnDialogOpened(IDialogParameters parameters)
        {
            base.OnDialogOpened(parameters);

            var data = parameters.GetValue<FloatSettingDialogData>("Data");

            Title = data.Title;
            Description = data.Description;
            Unit = data.Unit;
            Value = data.Value;
            MinValue = data.MinValue;
            MaxValue = data.MaxValue;
        }
    }

    // 双精度 ViewModel
    public class DoubleSettingDialogViewModel : SettingDialogViewModelBase
    {
        private double _value;
        public double Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        private double _minValue;
        public double MinValue
        {
            get => _minValue;
            set => SetProperty(ref _minValue, value);
        }

        private double _maxValue;
        public double MaxValue
        {
            get => _maxValue;
            set => SetProperty(ref _maxValue, value);
        }

        private DelegateCommand _confirmCommand;
        public DelegateCommand ConfirmCommand =>
            _confirmCommand ??= new DelegateCommand(() => CloseDialog(Value));

        private DelegateCommand _cancelCommand;
        public DelegateCommand CancelCommand =>
            _cancelCommand ??= new DelegateCommand(CancelDialog);

        public override void OnDialogOpened(IDialogParameters parameters)
        {
            base.OnDialogOpened(parameters);

            var data = parameters.GetValue<DoubleSettingDialogData>("Data");

            Title = data.Title;
            Description = data.Description;
            Unit = data.Unit;
            Value = data.Value;
            MinValue = data.MinValue;
            MaxValue = data.MaxValue;
        }
    }

    // 数据传输基类
    public abstract class SettingDialogData
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Unit { get; set; }

        // 每个具体类型实现自己的值属性
        public abstract object GetValue();
        public abstract object GetMinValue();
        public abstract object GetMaxValue();
    }

    // 整数类型数据
    public class IntSettingDialogData : SettingDialogData
    {
        public int Value { get; set; }
        public int MinValue { get; set; }
        public int MaxValue { get; set; }

        public override object GetValue() => Value;
        public override object GetMinValue() => MinValue;
        public override object GetMaxValue() => MaxValue;
    }

    // 浮点数类型数据
    public class FloatSettingDialogData : SettingDialogData
    {
        public float Value { get; set; }
        public float MinValue { get; set; }
        public float MaxValue { get; set; }

        public override object GetValue() => Value;
        public override object GetMinValue() => MinValue;
        public override object GetMaxValue() => MaxValue;
    }

    // 双精度类型数据
    public class DoubleSettingDialogData : SettingDialogData
    {
        public double Value { get; set; }
        public double MinValue { get; set; }
        public double MaxValue { get; set; }

        public override object GetValue() => Value;
        public override object GetMinValue() => MinValue;
        public override object GetMaxValue() => MaxValue;
    }
    //public class SettingDialogViewModel<T> : BindableBase, IDialogAware
    //     where T : struct, IComparable<T>
    //{
    //    private string _title;
    //    public string Title
    //    {
    //        get => _title;
    //        set => SetProperty(ref _title, value);
    //    }

    //    private string _description;
    //    public string Description
    //    {
    //        get => _description;
    //        set => SetProperty(ref _description, value);
    //    }




    //    private T _value;
    //    public T Value
    //    {
    //        get => _value;
    //        set => SetProperty(ref _value, value);
    //    }

    //    private T _minValue;
    //    public T MinValue
    //    {
    //        get => _minValue;
    //        set => SetProperty(ref _minValue, value);
    //    }

    //    private T _maxValue;
    //    public T MaxValue
    //    {
    //        get => _maxValue;
    //        set => SetProperty(ref _maxValue, value);
    //    }

    //    private string _unit;
    //    public string Unit
    //    {
    //        get => _unit;
    //        set => SetProperty(ref _unit, value);
    //    }
    //    #region 格式化字符串

    //    #endregion

    //    // IDialogAware 实现
    //    //public string DialogName => "SettingDialog";

    //    public event Action<IDialogResult> RequestClose;

    //    public bool CanCloseDialog() => true;

    //    public void OnDialogClosed()
    //    {
    //        // 清理资源
    //    }

    //    public void OnDialogOpened(IDialogParameters parameters)
    //    {
    //        // 从参数初始化
    //        Title = parameters.GetValue<string>("Title");
    //        Description = parameters.GetValue<string>("Description");
    //        Value = parameters.GetValue<T>("Value");
    //        MinValue = parameters.GetValue<T>("MinValue");
    //        MaxValue = parameters.GetValue<T>("MaxValue");
    //        Unit = parameters.GetValue<string>("Unit");



    //    }

    //    // 命令
    //    private DelegateCommand _confirmCommand;
    //    public DelegateCommand ConfirmCommand =>
    //        _confirmCommand ??= new DelegateCommand(() =>
    //        {
    //            var result = new DialogResult(ButtonResult.OK);
    //            result.Parameters.Add("Value", Value);
    //            RequestClose?.Invoke(result);
    //        });

    //    private DelegateCommand _cancelCommand;
    //    public DelegateCommand CancelCommand =>
    //        _cancelCommand ??= new DelegateCommand(() =>
    //        {
    //            RequestClose?.Invoke(new DialogResult(ButtonResult.Cancel));
    //        });
    //}
}
