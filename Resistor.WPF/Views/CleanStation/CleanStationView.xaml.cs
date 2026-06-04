using CEPCSYS.Application;
using Resistor.WPF.ViewModels.CleanStation;

using Prism.Events;
using Prism.Ioc;

using System.Windows.Controls;


namespace Resistor.WPF.Views.CleanStation
{
    /// <summary>
    /// CleanView.xaml 的交互逻辑
    /// </summary>
    public partial class CleanStationView : UserControl
    {

        private readonly IContainerProvider _containerProvider;
        private readonly CleanStationViewModel _CurViewModel;
        public readonly IEventAggregator _eventAggregator;


        public MachineCoreService _CoreService;
        public CleanStationView(MachineCoreService CoreService, IContainerProvider containerProvider, IEventAggregator eventAggregator)
        {
            //_CurViewModel = containerProvider.Resolve<CleanStationViewModel>();
            InitializeComponent();

            _containerProvider = containerProvider;
            _CoreService = CoreService;
            _eventAggregator = eventAggregator;
            //Init();
        }

       
        //public void Init()
        //{
        //    //主Grid CleanStationPanel

        //    // 改用ScrollViewer包裹，解决显示不全
        //    var scrollViewer = new HandyControl.Controls.ScrollViewer
        //    {
        //        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
        //        VerticalScrollBarVisibility = ScrollBarVisibility.Disabled
        //    };

        //    // 修改UniformGrid属性
        //    var uniformGrid = new UniformGrid
        //    {
        //        //Columns = Math.Min(3, _CoreService._WorkstationManagerService.GetCurMachine().Workstations.Count), // 动态列数
        //        Columns =3,
        //        Rows=1,
        //        HorizontalAlignment = HorizontalAlignment.Stretch, // 改为拉伸
        //        Margin = new Thickness(10),
        //        VerticalAlignment = VerticalAlignment.Top
        //    };

        //    scrollViewer.Content = uniformGrid;

        //    //1、看工位中是否有直写/压电阀/喷墨
        //    foreach (var station in _CoreService._WorkstationManagerService.GetCurMachine().Workstations)
        //    {
        //        var ViewModel = new CleanStationViewModel(_CoreService, _eventAggregator);
        //        switch (station.WorkHeadType)
        //        {
        //            case WorkHeadTypeEnum.DirectWritePrintHead:
        //                var cleanstation1 = _CoreService._WorkstationManagerService.GetS7DBAddrsConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "直写打印头");
        //                ChildGrid(uniformGrid, cleanstation1, ViewModel);
        //                break;
        //            case WorkHeadTypeEnum.PiezoValvePrintHead:
        //                var cleanstation2 = _CoreService._WorkstationManagerService.GetS7DBAddrsConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "压电阀打印头");
        //                ChildGrid(uniformGrid, cleanstation2, ViewModel);
        //                break;
        //            case WorkHeadTypeEnum.InkjetPrintHead:
        //                var cleanstation3 = _CoreService._WorkstationManagerService.GetS7DBAddrsConfig().CleanDeviceInfos.FirstOrDefault(x => x.HeadName == "喷墨打印头");
        //                InkjetChildGrid(uniformGrid, cleanstation3, ViewModel);
        //                break;
        //        }
        //    }
        //    CleanStationPanel.Children.Add(scrollViewer);
        //}

        //public void InkjetChildGrid(UniformGrid parentGrid, 清洗装置参数 cleanstation, CleanStationViewModel vm)
        //{
        //    vm.InitCleanStationPara(cleanstation);
        //    // 创建 GroupBox 容器,加到 UniformGrid
        //    var groupBox = new GroupBox
        //    {
        //        Header = cleanstation.HeadName + "--清洗参数",
        //        FontSize = 15,
        //        FontWeight = FontWeights.Bold,
        //        Margin = new Thickness(5),
        //        HorizontalAlignment = HorizontalAlignment.Left // 左对齐保证宽度生效
        //    };
        //    parentGrid.Children.Add(groupBox);

        //    var grid = new Grid { Margin = new Thickness(0, 5, 0, 5), Background = new SolidColorBrush(Colors.White),Width = 410 };
        //    groupBox.Content = grid;
        //    var btnSet = new Button
        //    {
        //        Width = 100,
        //        Height = 30,
        //        Content = "启动清洗",
        //        FontSize = 15,
        //        Background = new SolidColorBrush(Colors.DodgerBlue),
        //        Foreground = new SolidColorBrush(Colors.White),
        //        Margin = new Thickness(5),
        //        Command = vm.OpenCleanCommand,
        //        CommandParameter = cleanstation
        //    };
        //    grid.Children.Add(btnSet);

        //}

        //public void ChildGrid(UniformGrid parentGrid, 清洗装置参数 cleanstation, CleanStationViewModel vm)
        //{
        //    vm.InitCleanStationPara(cleanstation);
        //    // 创建 GroupBox 容器,加到 UniformGrid
        //    var groupBox = new GroupBox
        //    {
        //        Header = cleanstation.HeadName+"--清洗参数",
        //        FontSize = 15,
        //        FontWeight = FontWeights.Bold,
        //        Margin = new Thickness(5),
        //        HorizontalAlignment= HorizontalAlignment.Left // 左对齐保证宽度生效
        //    };
        //    parentGrid.Children.Add(groupBox);

        //    //1、添加三行
        //    var grid = new Grid { Margin = new Thickness(0, 5, 0, 5), Background = new SolidColorBrush(Colors.White) };
        //    groupBox.Content= grid;




        //    grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        //    //2、在第一行中，6行3列
        //    var paraGrid = new Grid();
        //    paraGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
        //    paraGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(200) });
        //    paraGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
        //    AddParaRow(paraGrid, 0, "新卷布厚度", "新卷布厚度", cleanstation, vm);
        //    AddParaRow(paraGrid, 1, "步单层厚度", "步单层厚度", cleanstation, vm);
        //    AddParaRow(paraGrid, 2, "步长", "步长", cleanstation, vm);
        //    AddParaRow(paraGrid, 3, "清洗时间", "清洗时间", cleanstation, vm);
        //    AddParaRow(paraGrid, 4, "实时位置", "实时位置", cleanstation, vm);
        //    AddParaRow(paraGrid, 5, "实时速度", "实时速度", cleanstation, vm);

        //    // 关键修复：将paraGrid添加到主grid的第0行
        //    Grid.SetRow(paraGrid, 0);
        //    grid.Children.Add(paraGrid); // 这行之前缺失了！

        //    //2.2第二行，状态指示灯
        //    grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        //    var lightGrid = new Grid();
        //    lightGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
        //    lightGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
        //    lightGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
        //    lightGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });

        //    AddStatusLight(lightGrid, 0,"准备就绪", "准备就绪", cleanstation,vm);
        //    AddStatusLight(lightGrid, 1, "故障", "故障", cleanstation,vm);
        //    AddStatusLight(lightGrid, 2, "运行中", "运行中", cleanstation,vm);

        //    var btnQuery = new Button
        //    {
        //        Width = 100,
        //        Height = 30,
        //        Content = "查询",
        //        FontSize = 15,
        //        Background = new SolidColorBrush(Colors.DodgerBlue),
        //        Foreground = new SolidColorBrush(Colors.White),
        //        Margin = new Thickness(5),
        //        //Command = vm.SetFreshStationHeadCommand,
        //        CommandParameter = cleanstation
        //    };
        //    Grid.SetColumn(btnQuery, 3);
        //    lightGrid.Children.Add(btnQuery);


        //    Grid.SetRow(lightGrid, 1);
        //    grid.Children.Add(lightGrid);
        //    //Grid.SetRow(grid, 1);
        //    //2.3第三行 启动按钮
        //    grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        //    var btnSet = new Button
        //    {
        //        Width = 100,
        //        Height = 30,
        //        Content = "清洗启动",
        //        FontSize = 15,
        //        Background = new SolidColorBrush(Colors.DodgerBlue),
        //        Foreground = new SolidColorBrush(Colors.White),
        //        Margin = new Thickness(5),
        //        Command = vm.OpenCleanCommand,
        //        CommandParameter = cleanstation
        //    };
        //    Grid.SetRow(btnSet, 2);
        //    grid.Children.Add(btnSet);
        //}
        //private void AddParaRow(Grid parentGrid, int row, string paramName, string bindingPath, 清洗装置参数 cleanstation, CleanStationViewModel vm)
        //{


        //    //添加一行
        //    parentGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        //    //1、文本
        //    var txtParam = new TextBlock
        //    {
        //        Text = paramName,
        //        Margin = new Thickness(15),
        //        FontWeight = FontWeights.Bold,
        //    };
        //    Grid.SetRow(txtParam, row);
        //    Grid.SetColumn(txtParam, 0);
        //    parentGrid.Children.Add(txtParam);
        //    //2、输入框
        //    var txtValue = new WxTextBox()
        //    {
        //        Width = 100,
        //        Height = 50,
        //        Margin = new Thickness(0, 0, 0, 5),
        //        TextAlignment = TextAlignment.Center,
        //        Visibility = Visibility.Visible,

        //    };
        //    // 设置双向绑定
        //    var binding = new Binding(bindingPath)
        //    {
        //        Source = vm,
        //        Mode = BindingMode.TwoWay,
        //        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
        //        //StringFormat = "F2" // 保留1位小数
        //    };
        //    txtValue.SetBinding(WxTextBox.TextProperty, binding);
        //    if(paramName == "清洗时间")
        //    {
        //        txtValue.MouseDoubleClick += WxTextBoxInt_MouseDoubleClick;
        //    }
        //    else { 
        //        txtValue.MouseDoubleClick += WxTextBox_MouseDoubleClick;
        //    }
        //    Grid.SetRow(txtValue, row);
        //    Grid.SetColumn(txtValue, 1);
        //    parentGrid.Children.Add(txtValue);
        //    //3、按钮
        //    var btnSet = new Button
        //    {
        //        Width = 70,
        //        Height = 30,
        //        Content = "设置",
        //        FontSize = 15,
        //        Background = new SolidColorBrush(Colors.DodgerBlue),
        //        Foreground = new SolidColorBrush(Colors.White),
        //        Margin = new Thickness(5),
        //        //Command = vm.SetFreshStationHeadCommand,
        //        CommandParameter = cleanstation
        //    };

        //    // 根据bindingPath映射到不同的命令
        //    switch (bindingPath)
        //    {
        //        case "新卷布厚度":
        //            btnSet.SetBinding(Button.CommandProperty, new Binding("Set新卷布厚度Command") { Source = vm });
        //            break;
        //        case "步单层厚度":
        //            btnSet.SetBinding(Button.CommandProperty, new Binding("Set步单层厚度Command") { Source = vm });
        //            break;
        //        case "步长":
        //            btnSet.SetBinding(Button.CommandProperty, new Binding("Set步长Command") { Source = vm });
        //            break;
        //        case "清洗时间":
        //            btnSet.SetBinding(Button.CommandProperty, new Binding("Set清洗时间Command") { Source = vm });
        //            break;
        //        case "实时位置":
        //            btnSet.SetBinding(Button.CommandProperty, new Binding("Set实时位置Command") { Source = vm });
        //            break;
        //        case "实时速度":
        //            btnSet.SetBinding(Button.CommandProperty, new Binding("Set实时速度Command") { Source = vm });
        //            break;
        //            // 其他参数...
        //    }
        //    Grid.SetRow(btnSet, row);
        //    Grid.SetColumn(btnSet, 2);
        //    parentGrid.Children.Add(btnSet);

        //}
        //private void AddStatusLight(Grid parentGrid,int colum, string paramName, string bindingPath, 清洗装置参数 cleanstation,CleanStationViewModel vm)
        //{
        //    vm.InitCleanStationPara(cleanstation);
        //    // 每个指示灯是一个垂直StackPanel
        //    var lightPanel = new StackPanel
        //    {
        //        Orientation= Orientation.Vertical,
        //        HorizontalAlignment= HorizontalAlignment.Center,
        //        VerticalAlignment= VerticalAlignment.Center
        //    };

        //    // 1. 文本
        //    var textBlock = new TextBlock
        //    {
        //        Text = paramName,
        //        TextAlignment = TextAlignment.Center,
        //        Margin = new Thickness(0, 0, 0, 5),
        //        FontWeight = FontWeights.Bold
        //    };

        //    // 2. 圆形指示灯（用Ellipse模拟）
        //    var light = new Ellipse
        //    {
        //        Width = 20,
        //        Height = 20,
        //        //Fill = Brushes.Red,
        //        Stroke = Brushes.Black,
        //        StrokeThickness = 1
        //    };
        //    var binding = new Binding(bindingPath)
        //    {
        //        Source = vm,
        //        Mode = BindingMode.TwoWay,
        //        Converter = new BoolToColorConverter() // 使用我们创建的转换器
        //    };
        //    light.SetBinding(Shape.FillProperty, binding);

        //    // 将元素添加到指示灯容器
        //    lightPanel.Children.Add(textBlock);
        //    lightPanel.Children.Add(light);

        //    Grid.SetColumn(lightPanel, colum);
        //    parentGrid.Children.Add(lightPanel);
        //}


        //private void WxTextBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        //{
        //    if (sender is WxTextBox txt)
        //    {
        //        // 尝试解析当前文本，如果失败则使用默认值0
        //        if (!double.TryParse(txt.Text, out double currentValue))
        //        {
        //            currentValue = 0;
        //        }

        //        double newValue = DialogHelper.NumericalKeyboard(currentValue);
        //        txt.Text = newValue.ToString("F2");
        //    }
        //}

        //private void WxTextBoxInt_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        //{
        //    WxTextBox txt = sender as WxTextBox;
        //    int value = (int)DialogHelper.NumericalKeyboard(double.Parse(txt.Text), -1000, 1000, false);
        //    txt.Text = value.ToString();
        //}

    }
}
