using CEPCSYS.Application;
using HandyControl.Controls;
using ImTools;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace Resistor.WPF.ViewModels.Core
{
    public class ProcessViewModel : BindableBase, IDialogAware
    {
        public string Title { get; set; } = "欢迎界面";

        public event Action<IDialogResult> RequestClose;

        public bool CanCloseDialog()
        {
            return true;
        }


        private int _Progress = 0;

        public int Progress
        {
            get { return _Progress; }
            set { SetProperty(ref _Progress, value); }
        }



        private string _LogInfo = "";

        public string LogInfo
        {
            get { return _LogInfo; }
            set { SetProperty(ref _LogInfo, value); }
        }
        Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        public IContainerProvider _containerProvider;
        public ProcessViewModel(IContainerProvider containerProvider)
        {
            _containerProvider = containerProvider;
            Task.Run(() =>
            {
                var mschinecore = _containerProvider.Resolve<MachineCoreService>();
                LogInfo = $"正在加载中，请稍后！";
                //mschinecore.InitModule();
                // 操作完成后需要在 UI 线程关闭对话框
                dispatcher.BeginInvoke(new Action(() =>
                {
                    
                    RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
                    
                }));
                //for (int i = 0; i < 101; i++)
                //{
                //    Thread.Sleep(20);
                //    dispatcher.BeginInvoke(new Action(() =>
                //    {
                //        Progress = i;
                //        LogInfo = $"正在加载中，请稍后！   {i}%";
                //        if (i == 100)
                //        {
                //            RequestClose?.Invoke(new DialogResult(ButtonResult.OK));
                //        }
                //    }));
                //}
                
            });
            
        }
        public void OnDialogClosed()
        {
            LoginOut();
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {

        }
        void LoginOut()
        {
            RequestClose?.Invoke(new DialogResult(ButtonResult.No));
        }
    }

}
