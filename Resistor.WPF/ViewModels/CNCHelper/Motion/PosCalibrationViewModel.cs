using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.ToolModels;
using CEPCSYS.SharedKernel.Extensions;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing.Text;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Resistor.WPF.ViewModels.CNCHelper.Motion
{
    public class PosCalibrationViewModel:BindableBase
    {
        MachineCoreService _CoreService;
        public PosCalibrationViewModel(MachineCoreService CoreService) {
            _CoreService = CoreService;


            ToolTypeItems = GetToolTypeItems();

            Stations = new ObservableCollection<ToolData>();
            for (int i = 1; i <= 5; i++)
            {
                var tool = new ToolData { StationId = i };
                // 可预设默认工具类型（示例）
                if (i == 1) tool.ToolType = ToolTypeEnum.PrintHead;
                else if (i == 2) tool.ToolType = ToolTypeEnum.Probe;
                else if (i == 3) tool.ToolType = ToolTypeEnum.Laser;
                Stations.Add(tool);
            }
            SelectedTool = Stations[0];
        }
        // ---------- 工位数据集合 ----------
        private ObservableCollection<ToolData> _stations;
        public ObservableCollection<ToolData> Stations
        {
            get => _stations;
            set => SetProperty(ref _stations, value);
        }

        private ToolData _selectedTool;
        public ToolData SelectedTool
        {
            get => _selectedTool;
            set => SetProperty(ref _selectedTool, value);
        }

        private List<ToolTypeItem> GetToolTypeItems()
        {
            return Enum.GetValues(typeof(ToolTypeEnum))
                .Cast<ToolTypeEnum>()
                .Select(e => new ToolTypeItem
                {
                    Value = e,
                    Description = GetEnumDescription(e)
                })
                .ToList();
        }
        private string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }
        // 工具类型选项列表（静态，供 ComboBox 绑定）
        private List<ToolTypeItem> _toolTypeItems;
        public List<ToolTypeItem> ToolTypeItems
        {
            get => _toolTypeItems;
            set => SetProperty(ref _toolTypeItems, value);
        }
        

      

        public DelegateCommand 执行标定程序Command { get; set; }

        public DelegateCommand 获取刀具PosCommand { get; set; }
        public DelegateCommand 记录刀具PosCommand { get; set; }

        public DelegateCommand 获取相机PosCommand { get; set; }
        public DelegateCommand 记录相机PosCommand { get; set; }

        public DelegateCommand 计算补偿值Command { get; set; }

        private void On获取相机Pos()
        {
            
        }
        private void On记录相机Pos()
        {

        }
        private void On计算补偿值()
        {

        }

        private void On获取刀具Pos()
        {

        }
        private void On记录刀具Pos()
        {

        } 


        private void On执行标定程序()
        {
            //1、判断刀具类型

            //2、执行程序
            // 十字标定  

            //激光扫描

            //探针点触

            //3、计算出中点+获取标准块/十字中点【手动】

        }
    }
}
