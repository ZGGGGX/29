using CEPCSYS.Application;
using CEPCSYS.SharedKernel.DTOs.CNCHelper;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.RtcpModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace Resistor.WPF.ViewModels.CNCHelper
{
    public class RtcpViewModel: BindableBase
        {

            public ToolHead _toolHead;
            public List<CalibrationModule> _allToolHead = new();
            public List<string> _allToolNames = new();
        MachineCoreService _CoreService;
            HardwareModule cncModule;
            public RtcpViewModel(MachineCoreService coreService)
            {
            _CoreService=coreService;
            cncModule = _CoreService.GetMachineConfig().HardwareModules.FirstOrDefault(x => x.HardwareId == "CNC_001");
            // 初始化各表

            LoadFromJson();
                _allToolNames = _allToolHead.Select(eq => eq.Name).Distinct().ToList();
                CalibrationTable = CreateTable("标定数据", new[] { "标定数据 X", "标定数据 Y" }, filter: name => name != "相机");
                WorkOffsetTable = CreateTable("工件坐标", new[] { "工件坐标 X", "工件坐标 Y", "工件坐标 Z" }, filter: name => true);
                RtcpTable = CreateTable("RTCP", new[] { "RTCP X", "RTCP Y", "RTCP Z" }, filter: name => name != "相机");
                MacroTable = CreateTable("宏变量", new[] { "宏变量 X", "宏变量 Y", "宏变量 Z" }, filter: name => name != "相机" && name != "探针");
                LoadData();
                ToolHeadBtns = new();
                LoadToolHeadBtns();
                GenerateNcCodeCommand = new DelegateCommand(OnGenerateNcCode);
            }

        #region 上传至CNC
        public DelegateCommand SendToCncCommand {  get; set; }
        public async  void OnSendToCnc()
        {
            
            //生成文件
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var filePath = System.IO.Path.Combine(desktopPath, $"RTCP_偏移值_{timestamp}.nc");

            // 将GeneratedCode写入文件
            System.IO.File.WriteAllText(filePath, GeneratedCode, Encoding.UTF8);

            FileItemModel fileItem = new FileItemModel(filePath);
            Growl.Info("正在上传...");
            bool res = await _CoreService._CNCOperationService.UpLoadFile(cncModule.HardwareId, fileItem.FileName);
            if (res)
            {
                Growl.Success("上传成功");
            }
            else
            {
                Growl.Error("上传失败");
            }

        }
        #endregion


        #region  工位选择
        public ObservableCollection<CalibrationModule> ToolHeadBtns { get; set; }

            private void LoadToolHeadBtns()
            {
                ToolHeadBtns.Clear();
                //_CoreService.ReloadMachineConfig();
                var stations = _allToolHead
                            .Where(s => s.Name != null && s.Name.Contains("T"))
                            .OrderBy(s => s.Name)
                            .ToList();
                foreach (var station in stations)
                {
                    ToolHeadBtns.Add(station);
                }
            }

            #endregion
            #region 生成

            private string _generatedCode;

            public string GeneratedCode
            {
                get => _generatedCode;
                set => SetProperty(ref _generatedCode, value);
            }
            public void GenerateRtcpCode(List<CalibrationModule> stations)
            {
                var sb = new StringBuilder();

                // 文件头注释
                sb.AppendLine("(RTCP偏移值预录入)");
                sb.AppendLine();

                // 按工位顺序生成（假设stations已按工位编号排序）
                for (int i = 0; i < stations.Count; i++)
                {
                    Station station = (Station)stations[i].ActiveToolHead;

                    string gCode = GetGCodeByIndex(i); // G54, G55, G56...

                    sb.AppendLine($"(工位{i + 1};{gCode})");
                    sb.AppendLine($"#{station.Macros.X}={station.Rtcp.X:F4};X轴偏移");
                    sb.AppendLine($"#{station.Macros.Y}={station.Rtcp.Y:F4};Y轴偏移");
                    sb.AppendLine($"#{station.Macros.Z}={station.Rtcp.Z:F4};Z轴偏移");
                    sb.AppendLine();
                }

                // 程序结束
                sb.AppendLine("M30");
                GeneratedCode = string.Join(Environment.NewLine, sb);
            }



            private string GetGCodeByIndex(int index)
            {
                return index switch
                {
                    0 => "G54",
                    1 => "G55",
                    2 => "G56",
                    3 => "G57",
                    4 => "G58",
                    5 => "G59",
                    _ => $"G{53 + index}" // G53之后
                };
            }

            public DelegateCommand GenerateNcCodeCommand { get; set; }
            private void OnGenerateNcCode()
            {

                if (!ToolHeadBtns.Any(s => s.IsSelected))
                {
                    return;
                }
                // 过滤出被选中的工位并按名称排序
                var toolStations = ToolHeadBtns
                    .Where(x => x.IsSelected == true)
                    .OrderBy(s => s.Name)
                    .ToList();

                GenerateRtcpCode(toolStations);


            }
            #endregion
            private void OnGenerateNcCode1()
            {
                //var dialog = new SaveFileDialog
                //{
                //    Filter = "NC files (*.nc)|*.nc|Text files (*.txt)|*.txt|All files (*.*)|*.*",
                //    DefaultExt = ".nc",
                //    FileName = "RTCP_Offset.nc"
                //};

                //if (dialog.ShowDialog() == true)
                //{
                //    try
                //    {
                //        //List<CalibrationModule> stations = new List<CalibrationModule>();
                //        //// 从DataTable构建Station列表
                //        ////var stations = BuildStationsFromTables();
                //        //foreach (var station in _allToolHead)
                //        //{
                //        //    if(station.Name.Contains("T"))
                //        //    {
                //        //        stations.Add(station); 
                //        //    }
                //        //}
                //        // 过滤出工位（名称包含T的）并按名称排序
                //        var toolStations = _allToolHead
                //            .Where(s => s.Name != null && s.Name.Contains("T"))
                //            .OrderBy(s => s.Name)
                //            .ToList();
                //        var generator = new NCCodeGenerator();
                //        generator.GenerateRtcpCode(toolStations, dialog.FileName);

                //        System.Windows.MessageBox.Show(
                //            $"NC代码已生成到：{dialog.FileName}",
                //            "生成成功",
                //            MessageBoxButton.OK,
                //            MessageBoxImage.Information);
                //    }
                //    catch (Exception ex)
                //    {
                //        System.Windows.MessageBox.Show(
                //            $"生成失败：{ex.Message}",
                //            "错误",
                //            MessageBoxButton.OK,
                //            MessageBoxImage.Error);
                //    }
                //}
            }
            // 四个独立的数据表
            private DataTable _CalibrationTable;
            public DataTable CalibrationTable { get => _CalibrationTable; set => SetProperty(ref _CalibrationTable, value); }
            public DataTable WorkOffsetTable { get; }
            public DataTable RtcpTable { get; }
            public DataTable MacroTable { get; }


            private DataTable CreateTable(string tableName, string[] rowNames, Func<string, bool> filter)
            {
                // 收集所有工具头名称

                var table = new DataTable();
                table.Columns.Add(tableName, typeof(string));
                foreach (var name in _allToolNames.Where(filter).Where(name => !string.IsNullOrEmpty(name)).ToList()) // 排除空列名

                table.Columns.Add(name, typeof(double));

                //项目列（行头）
                foreach (var row in rowNames)
                    table.Rows.Add(row);
                return table;
            }


            private void LoadFromJson()
            {
                var InfoPath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase.ToString() + "Config//ToolHeadInfo.json";
                var json = File.ReadAllText(InfoPath);
                //var tools = new Tools();
                //tools.AllTools  = System.Text.Json.JsonSerializer.Deserialize<List<CalibrationModule>>(json) ?? null;
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    // 其他选项...
                };
                _allToolHead = System.Text.Json.JsonSerializer.Deserialize<List<CalibrationModule>>(json, options) ?? null;

            }

            public DataTable DataTable { get; set; }




            private void LoadData()
            {
                // 从实体填充标定数据（仅工位和探针有）
                foreach (var eq in _allToolHead)
                {
                    if (eq.ActiveToolHead is Station st)
                    {
                        SetValue(CalibrationTable, "标定数据 X", eq.Name, st.Calibration?.X);
                        SetValue(CalibrationTable, "标定数据 Y", eq.Name, st.Calibration?.Y);
                        SetValue(WorkOffsetTable, "工件坐标 Z", eq.Name, st.WorkOffset?.Z);
                        SetValue(MacroTable, "宏变量 X", eq.Name, st.Macros?.X);
                        SetValue(MacroTable, "宏变量 Y", eq.Name, st.Macros?.Y);
                        SetValue(MacroTable, "宏变量 Z", eq.Name, st.Macros?.Z);
                    }
                    else if (eq.ActiveToolHead is Probe p)
                    {
                        SetValue(CalibrationTable, "标定数据 X", eq.Name, p.Calibration?.X);
                        SetValue(CalibrationTable, "标定数据 Y", eq.Name, p.Calibration?.Y);
                        SetValue(WorkOffsetTable, "工件坐标 Z", eq.Name, p.WorkOffset?.Z);
                        SetValue(RtcpTable, "RTCP X", eq.Name, p.Rtcp?.X);
                        SetValue(RtcpTable, "RTCP Y", eq.Name, p.Rtcp?.Y);
                        SetValue(RtcpTable, "RTCP Z", eq.Name, p.Rtcp?.Z);
                    }
                    else if (eq.ActiveToolHead is Camera c)
                    {
                        SetValue(WorkOffsetTable, "工件坐标 X", eq.Name, c.WorkOffset?.X);
                        SetValue(WorkOffsetTable, "工件坐标 Y", eq.Name, c.WorkOffset?.Y);
                    }
                }

                // 初次计算依赖数据
                RecalculateAll();
            }
            private void RefreshTable(string tableName)
            {
                switch (tableName)
                {
                    case "Calibration":
                        RaisePropertyChanged(nameof(CalibrationTable));
                        break;
                    case "WorkOffset":
                        RaisePropertyChanged(nameof(WorkOffsetTable));
                        break;
                    case "Rtcp":
                        RaisePropertyChanged(nameof(RtcpTable));
                        break;
                    case "Macro":
                        RaisePropertyChanged(nameof(MacroTable));
                        break;
                }
            }
            // 当某个单元格被编辑后调用，根据编辑位置触发重新计算
            public void OnCellEdited(string tableName, string rowName, string colName)
            {
                // 强制刷新对应的表格
                RefreshTable(tableName);

                // 获取所有 T 开头的工具头名称（T1、T2等）
                var tTools = _allToolNames.Where(d => d.StartsWith("T")).ToList();

                // 如果编辑的是标定数据，重新计算工件坐标 X/Y 和 RTCP
                if (tableName == "Calibration" && (rowName.StartsWith("标定数据") && (colName.StartsWith("T") || colName == "探针")))
                {
                    RecalculateAll();
                }
                // 编辑相机坐标（工件坐标表中的相机列）
                else if (tableName == "WorkOffset" && colName == "相机")
                {
                    // 重新计算所有工位和探针的工件坐标 XY
                    RecalculateWorkOffsetXY();
                    // 重新计算所有 RTCP（因为工件坐标变了）
                    RecalculateRtcp();
                }
                // 编辑工件坐标 Z 只影响 RTCP Z
                else if (tableName == "WorkOffset" && rowName == "工件坐标 Z" && colName.StartsWith("T"))
                {
                    double? probeRtcpZ = GetValue(RtcpTable, "RTCP Z", "探针");
                    double? probeWorkZ = GetValue(WorkOffsetTable, "工件坐标 Z", "探针");
                    if (probeRtcpZ.HasValue && probeWorkZ.HasValue)
                    {
                        foreach (var dev in _allToolNames.Where(d => d.StartsWith("T")))
                        {
                            double? workZ = GetValue(WorkOffsetTable, "工件坐标 Z", dev);
                            if (workZ.HasValue)
                                SetValue(RtcpTable, "RTCP Z", dev, probeRtcpZ.Value + workZ.Value - probeWorkZ.Value);
                        }
                    }
                }
                // 编辑探针的工件坐标或 RTCP 影响所有 RTCP
                else if ((tableName == "WorkOffset" && colName == "探针") || (tableName == "Rtcp" && colName == "探针"))
                {
                    RecalculateAll();
                }
                // 其他编辑（如宏变量）无需计算，直接保留用户输入

                // 计算完成后刷新所有表格
                RaisePropertyChanged(nameof(CalibrationTable));
                RaisePropertyChanged(nameof(WorkOffsetTable));
                RaisePropertyChanged(nameof(RtcpTable));
                RaisePropertyChanged(nameof(MacroTable));
            }

            /// <summary>
            /// 重新计算所有工位和探针的工件坐标 XY（基于相机坐标）
            /// </summary>
            private void RecalculateWorkOffsetXY()
            {
                // 获取相机坐标
                double? cameraX = GetValue(WorkOffsetTable, "工件坐标 X", "相机");
                double? cameraY = GetValue(WorkOffsetTable, "工件坐标 Y", "相机");

                if (!cameraX.HasValue || !cameraY.HasValue)
                    return;

                // 获取所有工位（T开头）和探针
                var devices = _allToolNames.Where(d => d.StartsWith("T") || d == "探针").ToList();

                foreach (var dev in devices)
                {
                    // 获取该设备的标定数据
                    double? calX = GetValue(CalibrationTable, "标定数据 X", dev);
                    double? calY = GetValue(CalibrationTable, "标定数据 Y", dev);

                    if (calX.HasValue && calY.HasValue)
                    {
                        // 工件坐标 XY = 相机坐标 - 标定数据
                        SetValue(WorkOffsetTable, "工件坐标 X", dev, cameraX.Value - calX.Value);
                        SetValue(WorkOffsetTable, "工件坐标 Y", dev, cameraY.Value - calY.Value);
                    }
                }
            }

            /// <summary>
            /// 重新计算所有 RTCP 值
            /// </summary>
            private void RecalculateRtcp()
            {
                // 获取探针的 RTCP 和工件坐标
                double? probeRtcpX = GetValue(RtcpTable, "RTCP X", "探针");
                double? probeRtcpY = GetValue(RtcpTable, "RTCP Y", "探针");
                double? probeRtcpZ = GetValue(RtcpTable, "RTCP Z", "探针");
                double? probeWorkX = GetValue(WorkOffsetTable, "工件坐标 X", "探针");
                double? probeWorkY = GetValue(WorkOffsetTable, "工件坐标 Y", "探针");
                double? probeWorkZ = GetValue(WorkOffsetTable, "工件坐标 Z", "探针");

                if (!probeRtcpX.HasValue || !probeWorkX.HasValue)
                    return;

                // 计算所有工位的 RTCP
                foreach (var dev in _allToolNames.Where(d => d.StartsWith("T")))
                {
                    double? workX = GetValue(WorkOffsetTable, "工件坐标 X", dev);
                    double? workY = GetValue(WorkOffsetTable, "工件坐标 Y", dev);
                    double? workZ = GetValue(WorkOffsetTable, "工件坐标 Z", dev);

                    if (workX.HasValue && workY.HasValue && workZ.HasValue)
                    {
                        SetValue(RtcpTable, "RTCP X", dev, probeRtcpX.Value + workX.Value - probeWorkX.Value);
                        SetValue(RtcpTable, "RTCP Y", dev, probeRtcpY.Value + workY.Value - probeWorkY.Value);
                        SetValue(RtcpTable, "RTCP Z", dev, probeRtcpZ.Value + workZ.Value - probeWorkZ.Value);
                    }
                }
            }

            //// 计算工件坐标 X/Y 和 RTCP
            private void RecalculateAll()
            {
                //获取相机工件坐标作为基准
                double? cameraWorkX = GetValue(WorkOffsetTable, "工件坐标 X", "相机");
                double? cameraWorkY = GetValue(WorkOffsetTable, "工件坐标 Y", "相机");
                if (cameraWorkX.HasValue && cameraWorkY.HasValue)
                {

                    foreach (var dev in _allToolNames/*.Where(d => d.StartsWith("T"))*/)
                    {
                        double? calX = GetValue(CalibrationTable, "标定数据 X", dev);
                        double? calY = GetValue(CalibrationTable, "标定数据 Y", dev);
                        if (calX.HasValue && calY.HasValue)
                        {

                            // T1-T6  探针 的工件坐标 = 相机工件坐标 - T标定
                            SetValue(WorkOffsetTable, "工件坐标 X", dev, cameraWorkX.Value - calX.Value);
                            SetValue(WorkOffsetTable, "工件坐标 Y", dev, cameraWorkY.Value - calY.Value);

                        }
                    }
                }
                // ========== 第三步：计算所有T设备的RTCP值 ==========
                double? probeRtcpX = GetValue(RtcpTable, "RTCP X", "探针");
                double? probeRtcpY = GetValue(RtcpTable, "RTCP Y", "探针");
                double? probeRtcpZ = GetValue(RtcpTable, "RTCP Z", "探针");
                double? probeWorkX = GetValue(WorkOffsetTable, "工件坐标 X", "探针");
                double? probeWorkY = GetValue(WorkOffsetTable, "工件坐标 Y", "探针");
                double? probeWorkZ = GetValue(WorkOffsetTable, "工件坐标 Z", "探针");

                if (probeRtcpX.HasValue && probeWorkX.HasValue)
                {
                    foreach (var dev in _allToolNames.Where(d => d.StartsWith("T")))
                    {
                        double? workX = GetValue(WorkOffsetTable, "工件坐标 X", dev);
                        double? workY = GetValue(WorkOffsetTable, "工件坐标 Y", dev);
                        double? workZ = GetValue(WorkOffsetTable, "工件坐标 Z", dev);
                        if (workX.HasValue && workY.HasValue && workZ.HasValue)
                        {
                            // RTCP = 探针RTCP + (当前工件坐标 - 探针工件坐标)
                            SetValue(RtcpTable, "RTCP X", dev, probeRtcpX.Value + workX.Value - probeWorkX.Value);
                            SetValue(RtcpTable, "RTCP Y", dev, probeRtcpY.Value + workY.Value - probeWorkY.Value);
                            SetValue(RtcpTable, "RTCP Z", dev, probeRtcpZ.Value + workZ.Value - probeWorkZ.Value);
                        }
                    }
                }
                // 计算完成后刷新所有表格
                RaisePropertyChanged(nameof(CalibrationTable));
                RaisePropertyChanged(nameof(WorkOffsetTable));
                RaisePropertyChanged(nameof(RtcpTable));
                RaisePropertyChanged(nameof(MacroTable));
            }
            private void SetValue(DataTable table, string rowName, string colName, double? value)
            {
                if (table == null || table.Columns.Count == 0) return;

                // 获取表格的第一列作为行标题列（约定第一列是行标题）
                string rowTitleColumn = table.Columns[0].ColumnName;

                var row = table.Rows.Cast<DataRow>()
                    .FirstOrDefault(r => r[rowTitleColumn] != DBNull.Value &&
                                        r[rowTitleColumn].ToString() == rowName);

                if (row == null) return;

                // 确保列存在
                if (!table.Columns.Contains(colName))
                    table.Columns.Add(colName, typeof(double));

                row[colName] = value.HasValue ? (object)value.Value : DBNull.Value;


            }

            private double? GetValue(DataTable table, string rowName, string colName)
            {
                if (table == null || table.Columns.Count == 0) return null;

                // 获取表格的第一列作为行标题列
                string rowTitleColumn = table.Columns[0].ColumnName;

                var row = table.Rows.Cast<DataRow>()
                    .FirstOrDefault(r => r[rowTitleColumn] != DBNull.Value &&
                                        r[rowTitleColumn].ToString() == rowName);

                if (row == null || !table.Columns.Contains(colName))
                    return null;

                var val = row[colName];
                return val == DBNull.Value ? null : Convert.ToDouble(val);

            }
        }
    }

