
using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using CEPCSYS.SharedKernel.Events;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Resistor.WPF.ViewModels.FaultManagement
{

    class FaultManagementViewModel:BindableBase
    {

        MachineCoreService _CoreService { get; set; }
        IRegionManager _regionManager;
        IEventAggregator _eventAggregator;
        public FaultManagementViewModel(MachineCoreService CoreService, IRegionManager regionManager, IEventAggregator eventAggregator) {
            _CoreService = CoreService;
            _regionManager = regionManager;
            _eventAggregator = eventAggregator;

            _filteredErrors = new ObservableCollection<ErrorMessage>();


            //普通错误
            _eventAggregator.GetEvent<CommonErrorUpdatedEvent>().Subscribe(UpdateFilteredErrors, ThreadOption.UIThread);

        }

        private ListCollectionView _errorsView;
        public ListCollectionView ErrorsView
        {
            get => _errorsView;
            set => SetProperty(ref _errorsView, value);
        }

        //获取过滤后的错误列表
        private ObservableCollection<ErrorMessage> _filteredErrors;

        public ObservableCollection<ErrorMessage> FilteredErrors
        {
            get => _filteredErrors;
            private set => SetProperty(ref _filteredErrors, value);
        }




        //更新未处理的错误信息
        private void UpdateFilteredErrors(LinkedList<ErrorMessage> list)
        {
            FilteredErrors.Clear();
            FilteredErrors = new ObservableCollection<ErrorMessage>(list);
            // 当 FilteredErrors 改变时，重新创建视图
            ErrorsView = (ListCollectionView)CollectionViewSource.GetDefaultView(FilteredErrors);
            ErrorsView.IsLiveSorting = true;
        }



        
    }
}
