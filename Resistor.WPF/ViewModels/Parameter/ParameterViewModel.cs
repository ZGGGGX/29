using CEPCSYS.Application;
using CEPCSYS.SharedKernel.Converters;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.Machine.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using CEPCSYS.SharedKernel.Extensions;
using HandyControl.Controls;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Text;

using System.Text.Json;
using System.Windows;


namespace Resistor.WPF.ViewModels.Parameter
{


        class ParameterViewModel : BindableBase, INavigationAware
    {
        //1、工位管理参数：工作头+气路
        //2、工作头安全参数：最大最小压强、光强、时间
        //3、热台安全参数：最大最小温度
        //4、安全门锁设置
        MachineCoreService _CoreService;
        IEventAggregator _eventAggregator;
        IRegionManager _regionManager;
        //CleanConfigRegion
        public ParameterViewModel(MachineCoreService CoreService, IEventAggregator eventAggregator,IRegionManager regionManager)
        {
            _CoreService = CoreService;
            _eventAggregator = eventAggregator;
            _regionManager = regionManager;
            //Init页面显示();
            LoadWorkstations();
            InitCommand();
           
        }
        #region  中小曲面是否显示


        public bool _is工位配置Enabled;
        public bool Is工位配置Enabled { get => _is工位配置Enabled; set => SetProperty(ref _is工位配置Enabled, value); }

        public bool _is工作头安全参数Enabled;
        public bool Is工作头安全参数Enabled { get => _is工作头安全参数Enabled; set => SetProperty(ref _is工作头安全参数Enabled, value); }
        private void Init页面显示()
        {
            string curMachineType = _CoreService.GetMachineConfig().Type;
            switch (curMachineType)
            {
                case "5X_S":
                    Is工位配置Enabled=false;
                    Is工作头安全参数Enabled = false;
                    break;
                case "5X_M":
                    Is工位配置Enabled = true;
                    Is工作头安全参数Enabled = true;
                    break;
                default:
                    break;
            }
            
        }
        #endregion


        #region 工位参数管理
        #region 临时配置
        // 临时存储配置变更，不立即写入JSON
        private Dictionary<int, WorkstationConfig> _pendingConfigs = new Dictionary<int, WorkstationConfig>();

        // 存储每个工位的原始配置
        private Dictionary<int, WorkstationConfig> _originalConfigs = new Dictionary<int, WorkstationConfig>();
        // 添加确认保存命令
        public DelegateCommand SaveAllConfigCommand { get; set; }
        public DelegateCommand CancelPendingChangesCommand { get; set; }
        #region 临时配置Model
        // 临时配置模型
        public class WorkstationConfig
        {
            public int StationIndex { get; set; }

            public string StationName { get; set; }

            public string WorkHeadName { get; set; }
            public WorkHeadTypeEnum WorkHeadType { get; set; }
            public int WorkHeadNo { get; set; }
            public GasIndexEnum GasIndex { get; set; }
            public CommunicateData WorkHeadTypeAddr { get; set; }
            public CommunicateData WorkHeadNoAddr { get; set; }
            public CommunicateData GasIndexAddr { get; set; }
        }
        #endregion
        #region 配置变更Text属性
        // 属性用于UI绑定
        private bool _hasPendingChanges;
        public bool HasPendingChanges
        {
            get => _hasPendingChanges;
            set => SetProperty(ref _hasPendingChanges, value);
        }

        private int _pendingChangesCount;
        public int PendingChangesCount
        {
            get => _pendingChangesCount;
            set => SetProperty(ref _pendingChangesCount, value);
        }
        private string _pendingChangesText = "所有配置已保存";
        public string
         PendingChangesText
        {
            get => _pendingChangesText;
            set => SetProperty(ref _pendingChangesText, value);
        }
        #endregion

        private string GetWorkHeadName(Workstation station)
        {
            switch (station.WorkHeadType)
            {
                //case WorkHeadTypeEnum.unActive:
                //    return "不启用";
                case WorkHeadTypeEnum.DirectWritePrintHead:
                    
                    return  "直写";
                    
                case WorkHeadTypeEnum.InkjetPrintHead:

                    return "喷墨";
                    
                case WorkHeadTypeEnum.PiezoValvePrintHead:

                    return "压电阀";
                    
                case WorkHeadTypeEnum.UVLight:

                    return  "UV灯";
                    
                case WorkHeadTypeEnum.NIRLight:

                    return "NIR灯";
                    
                case WorkHeadTypeEnum.LaserRangerHead:

                    return  "激光测距";
                    
                case WorkHeadTypeEnum.ProbeHead:

                    return "探针";
                    
                default:
                    return "未配置打印头";
            }
        }
        #region 设置单个工位  临时配置
        // 设置配置时不需要保存原始值，直接使用预先保存的原始值
        private void SetConfig(Workstation station)
        {
            // 1. 验证配置数据
            if (!ValidateWorkstationConfig(station))
            {
                System.Windows.MessageBox.Show("工位配置数据无效，请检查输入！", "配置错误",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string headname =GetWorkHeadName(station);
            // 2. 存储到临时字典中
            _pendingConfigs
        [station.StationIndex] = new WorkstationConfig
        {
            StationIndex
        = station.StationIndex,
            StationName = station.StationName,
            WorkHeadName = headname,
            WorkHeadType

        = station.WorkHeadType,
            WorkHeadNo
        = station.WorkHeadNo,
            GasIndex
        = station.GasIndex,

            WorkHeadTypeAddr
        = station.WorkHeadTypeAddr,
            WorkHeadNoAddr
        = station.WorkHeadNoAddr,
            GasIndexAddr
        = station.
        GasIndexAddr
        };

            // 3. 更新UI状态
            UpdatePendingChangesStatus();


            // 4. 提示用户配置已暂存
            System
        .Windows.MessageBox.Show($" {station.StationName} 配置已暂存\n" +
                                          $"打印头类型: {station.WorkHeadType}\n" +
                                          $"打印头名字: {_pendingConfigs
[station.StationIndex].WorkHeadName}\n" +
                                          $"打印头编号: {station.WorkHeadNo}\n" +
                                          $"气路配置: {station.GasIndex}",
                "配置暂存", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        #endregion

        #region 处理方法


        // 验证工位配置------同类型打印头编号不能重复
        private bool ValidateWorkstationConfig(Workstation station)
        {
            // 检查打印头编号是否有效
            if (station.WorkHeadNo <= 0)
            {
                System .Windows.MessageBox.Show("打印头编号必须大于0！", "配置错误",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // 检查打印头类型是否已选择
            //if (station.WorkHeadType == WorkHeadTypeEnum.unActive)
            //{
            //    System.Windows.MessageBox.Show("请选择打印头类型！", "配置错误",
            //        MessageBoxButton .OK, MessageBoxImage.Warning);
            //    return false;
            //}

        //    // 检查气路配置是否已选择
        //    if (station.GasIndex == GasIndexEnum.Gas0)
        //    {
        //        System
        //.Windows.MessageBox.Show("请选择气路配置！", "配置错误",
        //            MessageBoxButton
        //.OK, MessageBoxImage.Warning);
        //        return false;
        //    }


            // 检查同类型打印头编号是否重复
            CheckForSameTypeConflicts(station);

          

            return true;
        }
        // 检查潜在冲突（仅警告，不阻止）
        // 检查同类型打印头编号冲突
        private void CheckForSameTypeConflicts(Workstation station)
        {
            // 获取所有工位的当前配置（包括已修改和未修改的）
            var allConfigs = GetAllCurrentConfigs();

          
            var same2 = allConfigs
                .Where(c => c.StationIndex != station.StationIndex &&
                c.WorkHeadType!=WorkHeadTypeEnum.NIRLight&&c.WorkHeadType != WorkHeadTypeEnum.UVLight
                           &&c.GasIndex == station.GasIndex)
                .ToList();

            // 查找同类型且同编号的工位（排除自身）
            var sameTypeSameNoStations = allConfigs
                .Where(c => c.StationIndex != station.StationIndex &&
                           c.WorkHeadType == station.WorkHeadType &&
                           c.WorkHeadNo == station.WorkHeadNo)
                .ToList();
            if (sameTypeSameNoStations.Any())
            {
                var conflictNames = string.Join("、", sameTypeSameNoStations.Select(s => s.StationName));
                System.Windows.MessageBox.Show($"警告：{station.WorkHeadName} 类型的打印头编号 {station.WorkHeadNo} 已在{conflictNames} 中使用。\n" +
                                              "同类型打印头编号不能重复！",
                    "配置冲突", MessageBoxButton.OK, MessageBoxImage.Warning);

                // 可以选择在这里阻止设置，或者只是警告
                // 如果选择阻止，可以在这里 return false 或者在调用处处理
            }
            if (same2.Any())
            {
                var conflictNames = string.Join("、", same2.Select(s => s.StationName));
                System.Windows.MessageBox.Show($"警告：{station.WorkHeadName} 类型的打印头气路 {station.GasIndex} 已在{conflictNames} 中使用。\n" +
                                              "打印头气路不能重复！",
                    "配置冲突", MessageBoxButton.OK, MessageBoxImage.Warning);

                // 可以选择在这里阻止设置，或者只是警告
                // 如果选择阻止，可以在这里 return false 或者在调用处处理
            }
        }

        
        #region MyRegion
       

        // 备份原始JSON配置
        private List<WorkstationConfig> BackupOriginalConfigs()
        {
            var machineConfig = _CoreService.GetMachineConfig();
            return machineConfig.Workstations.Select(station => new WorkstationConfig
            {
                StationIndex = station.StationIndex,
                WorkHeadType = station.WorkHeadType,
                WorkHeadNo = station.WorkHeadNo,
                GasIndex = station.GasIndex,
                WorkHeadTypeAddr = station.WorkHeadTypeAddr,
                WorkHeadNoAddr = station.WorkHeadNoAddr,
                GasIndexAddr = station.GasIndexAddr
            }).ToList();
        }

        // 备份内存中的Workstations状态
        private List<WorkstationConfig> BackupWorkstationsState()
        {
            return Workstations.Select(station => new WorkstationConfig
            {
                StationIndex
        = station.StationIndex,
                WorkHeadType
        = station.WorkHeadType,
                WorkHeadNo
        = station.WorkHeadNo,
                GasIndex
        = station.
        GasIndex
            }).ToList();
        }

        // 根据工位索引找到对应的配置文件
        private string FindWorkstationConfigFile(string basePath, int stationIndex)
        {
            // 这里需要根据你的实际文件命名规则来实现
            // 例如：如果文件命名为 "Workstation1.json", "Workstation2.json" 等
            var possibleFiles = new[]
            {
        $"workstation_{stationIndex}.json"
    };

            foreach (var file in possibleFiles)
            {
                var fullPath = Path.Combine(basePath, file);
                if (File.Exists(fullPath))
                {
                    return file;
                }
            }

            return null;
        }

     
        // 验证工位JSON文件是否有效
        private bool ValidateWorkstationJsonFile(string filePath)
        {
            try
            {
                var workstation = LoadFromFile<Workstation>(filePath);
                return workstation != null &&
                       workstation.StationIndex > 0 &&
                       !string.IsNullOrEmpty(workstation.StationName);
            }
            catch
            {
                return false;
            }
        }

        // 从文件加载单个对象
        private T LoadFromFile<T>(string filePath) where T : class
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new ObjectToBasicTypeConverter() }
                };

                return System.Text.Json.JsonSerializer.Deserialize<T>(File.ReadAllText(filePath), jsonOptions);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载文件 {filePath} 失败: {ex.Message}");
                return null;
            }
        }


        // 回滚到原始状态
        private void RollbackToOriginalState(List<WorkstationConfig> originalConfigs, List<WorkstationConfig> originalWorkstations)
        {
            try
            {
                // 1. 回滚JSON文件
                RollbackJsonFiles();

                // 2. 回滚内存数据
                foreach (var original in originalWorkstations)
                {
                    var uiStation = Workstations.FirstOrDefault(w => w.StationIndex == original.StationIndex);
                    if (uiStation != null)
                    {
                        uiStation
        .WorkHeadType = original.WorkHeadType;
                        uiStation
        .WorkHeadNo = original.WorkHeadNo;
                        uiStation
        .GasIndex = original.GasIndex;
                    }
                }

                // 3. 重新加载_pendingConfigs中的原始数据
                _pendingConfigs
        .Clear();
                foreach (var original in originalConfigs)
                {
                    // 重新添加原始配置到待保存列表
                    var station = Workstations.FirstOrDefault(w => w.StationIndex == original.StationIndex);
                    if (station != null)
                    {
                        _pendingConfigs
        [station.StationIndex] = new WorkstationConfig
        {
            StationIndex= station.StationIndex,
            StationName
        = station.StationName,
            WorkHeadType
        = original.WorkHeadType,
            WorkHeadNo
        = original.WorkHeadNo,
            GasIndex
        = original.GasIndex,
            WorkHeadTypeAddr
        = station.WorkHeadTypeAddr,
            WorkHeadNoAddr
        = station.WorkHeadNoAddr,
            GasIndexAddr
        = station.
        GasIndexAddr
        };
                    }
                }

                UpdatePendingChangesStatus();
            }
            catch (Exception rollbackEx)
            {
                // 如果回滚也失败，记录错误并提示用户手动处理
                System
        .Diagnostics.Debug.WriteLine($"回滚失败: {rollbackEx.Message}");
                System
        .Windows.MessageBox.Show($"保存失败且回滚也出现问题，请手动检查配置文件！\n错误: {rollbackEx.Message}",
                    "严重错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 回滚JSON文件
        // 回滚JSON文件
        private void RollbackJsonFiles()
        {
            var machineInfoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "MachineInfo.json");
            var machineInfo = System.Text.Json.JsonSerializer.Deserialize<MachineInfo>(File.ReadAllText(machineInfoPath));
            var basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", machineInfo.MachineType.ToString())+"\\Workstation";

            foreach (var config in _pendingConfigs.Values)
            {
                var workstationFile = FindWorkstationConfigFile(basePath, config.StationIndex);
                if (!string.IsNullOrEmpty(workstationFile))
                {
                    var fullPath = Path.Combine(basePath, workstationFile);
                    var backupFile = Path.Combine(Path.GetDirectoryName(fullPath),
                        Path.GetFileNameWithoutExtension(fullPath) + "_backup" + Path.GetExtension(fullPath));

                    if (File.Exists(backupFile))
                    {
                        File.Copy(backupFile, fullPath, true);
                        File.Delete(backupFile);
                    }
                }
            }
            UpdatePendingChangesStatus();
        }
        #endregion


        

        // 获取所有工位的当前配置（包括已修改和未修改的）
        private List<WorkstationConfig> GetAllCurrentConfigs()
        {
            var allConfigs = new List<WorkstationConfig>();

            foreach (var station in Workstations)
            {
                if (_pendingConfigs.ContainsKey(station.StationIndex))
                {
                    // 使用待保存的配置
                    allConfigs
        .Add(_pendingConfigs[station.StationIndex]);
                }
                else
                {
                    // 使用当前的配置
                    allConfigs
        .Add(new WorkstationConfig
        {
            StationIndex
        = station.StationIndex,
            StationName
        = station.StationName,
            WorkHeadType
        = station.WorkHeadType,
            WorkHeadNo
        = station.WorkHeadNo,
            GasIndex
        = station.
        GasIndex
        });
                }
            }

            return allConfigs;
        }

     

       

       

       

        // 重新加载原始配置
        private void ReloadOriginalConfig()
        {
            Workstations
        .Clear();
            LoadWorkstations();
        }

        #endregion
        #endregion

        #region 取消本次配置的所有信息
        // 取消所有待处理的变更 - 恢复到原始值
        private void CancelPendingChanges()
        {
            if (_pendingConfigs.Count > 0)
            {
                var result = System.Windows.MessageBox.Show("确定要放弃所有未保存的变更吗？", "确认",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // 恢复到原始值
                    foreach (var stationIndex in _pendingConfigs.Keys)
                    {
                        if (_originalConfigs.ContainsKey(stationIndex))
                        {
                            var originalConfig = _originalConfigs[stationIndex];
                            var station = Workstations.FirstOrDefault(w => w.StationIndex == stationIndex);

                            if (station != null)
                            {
                                // 恢复到加载时的原始值
                                station.WorkHeadType = originalConfig.WorkHeadType;
                                station.WorkHeadNo = originalConfig.WorkHeadNo;
                                station.GasIndex = originalConfig.GasIndex;
                            }
                        }
                    }

                    _pendingConfigs.Clear();
                    UpdatePendingChangesStatus();
                    ReloadOriginalConfig();
                    System.Windows.MessageBox.Show("已放弃所有未保存的变更，恢复到原始配置", "取消完成",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        #endregion

      
        #region 1、验证所有暂存的工位配置
        
        // 最终配置验证 - 确保同类型打印头编号不重复
        private bool ValidateFinalConfigs()
        {
            var allConfigs = GetAllCurrentConfigs();

            // 按打印头类型分组检查编号重复
            var conflicts = new List<string>();

            var groupedByType =
         allConfigs
                //.Where(c => c.WorkHeadType != WorkHeadTypeEnum.unActive)
                .GroupBy(c => c.WorkHeadType);

            foreach (var group in groupedByType)
            {
                var duplicateGroups = group
                    .GroupBy(c => c.WorkHeadNo)
                    .Where(g => g.Count() > 1)
                    .ToList();

                foreach (var duplicateGroup in duplicateGroups)
                {
                    var stationNames = string.Join("、", duplicateGroup.Select(c => c.StationName));
                    conflicts
        .Add($"{group.Key} 类型 - 编号 {duplicateGroup.Key}: {stationNames}");
                }
            }

            if (conflicts.Any())
            {
                var conflictMessage = new StringBuilder();
                conflictMessage
        .AppendLine("以下同类型打印头编号重复：");
                conflictMessage
        .AppendLine();

                foreach (var conflict in conflicts)
                {
                    conflictMessage
        .AppendLine(conflict);
                }

                conflictMessage
        .AppendLine("\n同类型打印头编号必须唯一！");

                System
        .Windows.MessageBox.Show(conflictMessage.ToString(), "配置冲突",
                    MessageBoxButton
        .OK, MessageBoxImage.Error);
                return false;
            }

            // 检查所有必要配置是否完整
            //    foreach (var config in _pendingConfigs.Values)
            //{
                //        if (config.WorkHeadType == WorkHeadTypeEnum.unActive ||

                //            config
                //.WorkHeadNo <= 0)
                //        {
                //            System
                //.Windows.MessageBox.Show($"工位 {config.StationName} 的配置不完整！",
                //                "配置错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                //            return false;
                //        }
                //    }
            

            return true;
        }
        #endregion
    
        #region 2、显示最终保存确认对话框
        private bool ShowFinalConfirmation()
        {
            var confirmationMessage = new StringBuilder();
            confirmationMessage.AppendLine("即将保存以下工位配置：");
            confirmationMessage.AppendLine();

            foreach (var config in _pendingConfigs.Values.OrderBy(c => c.StationIndex))
            {
                confirmationMessage.AppendLine($"{config.StationName}:");
                confirmationMessage.AppendLine($"  打印头类型: {config.WorkHeadName}");
                confirmationMessage.AppendLine($"  打印头编号: {config.WorkHeadNo}");
                confirmationMessage.AppendLine($"  气路配置: {config.GasIndex}");
                confirmationMessage.AppendLine();
            }

            confirmationMessage.AppendLine("确认保存吗？");

            var result = System.Windows.MessageBox.Show(confirmationMessage.ToString(),
                "确认保存配置", MessageBoxButton.YesNo, MessageBoxImage.Question);

            return result == MessageBoxResult.Yes;
        }
        #endregion
    
        #region 3、保存到json  - 返回是否成功
        private bool SaveConfigsToJson()
        {
            try
            {
                // 获取机器配置信息，确定文件路径
                var machineInfoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "MachineInfo.json");
                var machineInfo = System.Text.Json.JsonSerializer.Deserialize<MachineInfo>(File.ReadAllText(machineInfoPath));
                var basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", machineInfo.MachineType.ToString())+"\\Workstation";

                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new ObjectToBasicTypeConverter() }
                };

                // 遍历所有工位配置文件
                foreach (var config in _pendingConfigs.Values)
                {
                    // 找到对应的工位配置文件
                    var workstationFile = FindWorkstationConfigFile(basePath, config.StationIndex);
                    if (string.IsNullOrEmpty(workstationFile))
                    {
                        throw new Exception($"找不到工位 {config.StationIndex} 的配置文件");
                    }

                    var fullPath = Path.Combine(basePath, workstationFile);

                    // 创建临时文件
                    string tempFile = Path.Combine(Path.GetDirectoryName(fullPath),
                        Path.GetFileNameWithoutExtension(fullPath) + "_temp" + Path.GetExtension(fullPath));

                    // 读取原配置文件
                    var workstation = LoadFromFile<Workstation>(fullPath);
                    if (workstation == null)
                    {
                        throw new Exception($"无法读取工位 {config.StationIndex} 的配置文件");
                    }

                    // 更新配置
                    workstation.WorkHeadTypeAddr.CurrentValue = (int)config.WorkHeadType;
                    workstation.WorkHeadNoAddr.CurrentValue = config.WorkHeadNo;
                    workstation.GasIndexAddr.CurrentValue = (int)config.GasIndex;

                    switch ((int)config.GasIndex)
                    {
                        case 0:
                            workstation.PPressurePVAddr.Description = "离线--无气路";
                            workstation.PPressurePVAddr.HardwareAddrCode = " ";
                            workstation.NPressurePVAddr.Description = "离线--无气路";
                            workstation.NPressurePVAddr.HardwareAddrCode = "";
                            break;
                        case 1:
                            workstation.PPressurePVAddr.Description = "正压比例阀1当前气压";
                            workstation.PPressurePVAddr.HardwareAddrCode = "DB12.DBD0.0";

                            workstation.NPressurePVAddr.Description = "负压比例阀1当前气压";
                            workstation.NPressurePVAddr.HardwareAddrCode = "DB12.DBD4.0";
                            break;
                        case 2:
                            workstation.PPressurePVAddr.Description = "正压比例阀2当前气压";
                            workstation.PPressurePVAddr.HardwareAddrCode = "DB12.DBD8.0";

                            workstation.NPressurePVAddr.Description = "负压比例阀2当前气压";
                            workstation.NPressurePVAddr.HardwareAddrCode = "DB12.DBD12.0";
                            break;
                        case 3:
                            workstation.PPressurePVAddr.Description = "正压比例阀3当前气压";
                            workstation.PPressurePVAddr.HardwareAddrCode = "DB12.DBD16.0";

                            workstation.NPressurePVAddr.Description = "负压比例阀3当前气压";
                            workstation.NPressurePVAddr.HardwareAddrCode = "DB12.DBD20.0";
                            break;
                    }
                   

                    // 序列化并保存到临时文件
                    string updatedJson = JsonConvert.SerializeObject(workstation, Formatting.Indented);
                    File.WriteAllText(tempFile, updatedJson);

                    // 验证临时文件
                    if (!ValidateWorkstationJsonFile(tempFile))
                    {
                        File.Delete(tempFile);
                        return false;
                    }

                    // 备份原文件
                    string backupFile = Path.Combine(Path.GetDirectoryName(fullPath),
                        Path.GetFileNameWithoutExtension(fullPath) + "_backup" + Path.GetExtension(fullPath));
                    if (File.Exists(fullPath))
                    {
                        File.Copy(fullPath, backupFile, true);
                    }

                    // 替换原文件
                    File.Delete(fullPath);
                    File.Move(tempFile, fullPath);

                    // 清理备份文件（可选，如果需要保留备份可以注释掉）
                    //File.Delete(backupFile);
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"JSON保存错误: {ex.Message}");
                return false;
            }
        }
        #endregion

        #region 4、喷头更新
        // 通知喷头管理页面
        private void NotifySprinklerManagement()
        {
            _CoreService.ReloadMachineConfig();
            //！！！！重新初始化工位配置！！！

            // 发布有变更的工位索引列表
            var changedStations = _pendingConfigs.Values
                .Select(config => config.StationIndex)
                .ToList();

            _eventAggregator.GetEvent<StationHaedChangedEvent>().Publish(changedStations);
        }
        #endregion
        #region 变更文本信息更新
        // 更新UI状态
        private void UpdatePendingChangesStatus()
        {
            HasPendingChanges
        = _pendingConfigs.Count > 0;
            PendingChangesCount
        = _pendingConfigs.Count;

            // 更新状态文本
            if (HasPendingChanges)
            {
                PendingChangesText
        = $"有 {PendingChangesCount} 个工位的配置变更待保存";
            }
            else
            {
                PendingChangesText= "所有配置已保存";
            }
        }
        #endregion
        #region 批量保存所有工位配置到json
        private void SaveAllConfig()
        {
            if (_pendingConfigs.Count == 0)
            {
                System
        .Windows.MessageBox.Show("没有待保存的配置变更！", "提示",
                    MessageBoxButton
        .OK, MessageBoxImage.Information);
                return;
            }

            // 保存原始状态，用于回滚
            var originalConfigs = BackupOriginalConfigs();
            var originalWorkstations = BackupWorkstationsState();

            try
            {
                // 1. 验证所有待保存的配置
                if (!ValidateFinalConfigs())
                {
                    return;
                }

                // 2. 显示最终配置确认对话框
                if (!ShowFinalConfirmation())
                {
                    return;
                }

                // 3. 先保存到JSON文件（第一步）
                if (!SaveConfigsToJson())
                {
                    throw new Exception("JSON文件保存失败");
                }
                //        // 6. 通知喷头管理页面更新
                //NotifySprinklerManagement();
                // 4. 再更新内存数据（第二步）
                //UpdateMemoryData();

                // 5. 最后进行通信（第三步）
                foreach (var config in _pendingConfigs.Values)
                {
                    _CoreService
        .SendData(config.WorkHeadTypeAddr, config.WorkHeadType);
                    _CoreService
        .SendData(config.GasIndexAddr, config.GasIndex);
                    _CoreService
        .SendData(config.WorkHeadNoAddr, config.WorkHeadNo);
                }




                //        // 6. 更新原始值为新值（因为已经保存成功了）
                foreach (var pendingConfig in _pendingConfigs.Values)
                {
                    if (_originalConfigs.ContainsKey(pendingConfig.StationIndex))
                    {
                        _originalConfigs
        [pendingConfig.StationIndex].WorkHeadType = pendingConfig.WorkHeadType;
                        _originalConfigs
        [pendingConfig.StationIndex].WorkHeadNo = pendingConfig.WorkHeadNo;
                        _originalConfigs
        [pendingConfig.StationIndex].GasIndex = pendingConfig.GasIndex;
                    }
                }
                //        // 6. 只有在所有操作成功后，才更新内存数据
                //        //UpdateMemoryData();
                //        // 7. 清空临时配置并更新UI

                System
        .Windows.MessageBox.Show($"成功保存 {_pendingConfigs.Count} 个工位的配置！", "保存成功",
                    MessageBoxButton
        .OK, MessageBoxImage.Information);
                //        // 6. 通知喷头管理页面更新
                NotifySprinklerManagement();
                _pendingConfigs
        .Clear();
                UpdatePendingChangesStatus();


              

            }
            catch (Exception ex)
            {
                // 发生错误时回滚到原始状态
                RollbackToOriginalState(originalConfigs, originalWorkstations);

                System
        .Windows.MessageBox.Show($"配置过程中出错，已自动回滚：{ex.Message}", "错误",
                    MessageBoxButton
        .OK, MessageBoxImage.Error);
            }
        }
        #endregion
        public ObservableCollection<Workstation> Workstations { get; } = new ObservableCollection<Workstation>();
        //private IEnumerable<WorkHeadTypeItem> GetWorkHeadTypeItems()
        //{
        //    return Enum.GetValues(typeof(WorkHeadTypeEnum))
        //        .Cast<WorkHeadTypeEnum>()
        //        .Select(x => new WorkHeadTypeItem
        //        {
        //            Value = x,
        //            Description = GetEnumDescription(x)
        //        })
        //        .ToList();
        //}

        private IEnumerable<WorkHeadTypeItem> GetWorkHeadTypeItems()
        {
            switch (_CoreService.GetMachineConfig().Type)
            {
                case "5X_S":
                                return Enum.GetValues(typeof(WorkHeadTypeEnum))
               .Cast<WorkHeadTypeEnum>()
               .Where(x => x != WorkHeadTypeEnum.ElectroFluidPrintHead
               && x != WorkHeadTypeEnum.AerosolPrintHead
               && x != WorkHeadTypeEnum.LaserRangerHead
               && x != WorkHeadTypeEnum.ProbeHead
                && x != WorkHeadTypeEnum.UVLight
                 && x != WorkHeadTypeEnum.NIRLight)
               .Select(x => new WorkHeadTypeItem
               {
                   Value = x,
                   Description = GetEnumDescription(x)
               })
               .ToList();

                    
                case "5X_M":
                    return Enum.GetValues(typeof(WorkHeadTypeEnum))
                            .Cast<WorkHeadTypeEnum>()
                            .Where(x => x != WorkHeadTypeEnum.ElectroFluidPrintHead
                            && x != WorkHeadTypeEnum.AerosolPrintHead
                            && x != WorkHeadTypeEnum.LaserRangerHead
                            &&x!= WorkHeadTypeEnum.ProbeHead)
                            .Select(x => new WorkHeadTypeItem
                            {
                                Value = x,
                                Description = GetEnumDescription(x)
                            })
                            .ToList();
                    
                case "5X_L":

                    return Enum.GetValues(typeof(WorkHeadTypeEnum))
                       .Cast<WorkHeadTypeEnum>()
                       .Where(x=>x!=WorkHeadTypeEnum.LaserRangerHead)
                       .Select(x => new WorkHeadTypeItem
                       {
                           Value = x,
                           Description = GetEnumDescription(x)
                       })
                       .ToList();


            }
            return Enum.GetValues(typeof(WorkHeadTypeEnum))
                    .Cast<WorkHeadTypeEnum>()
                    .Select(x => new WorkHeadTypeItem
                    {
                        Value = x,
                        Description = GetEnumDescription(x)
                    })
                    .ToList();
        }


        private string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }

        private IEnumerable<GasIndexItem> GetGasIndexItems()
        {
            return Enum.GetValues(typeof(GasIndexEnum))
                .Cast<GasIndexEnum>()
                .Select(x => new GasIndexItem
                {
                    Value = x,
                    Description = GetEnumDescription(x)
                })
                .ToList();
        }
        private void LoadWorkstations()
        {
            Workstations.Clear();
            _originalConfigs.Clear(); // 清空原始配置
            foreach (var station in _CoreService.GetMachineConfig().Workstations)
            {
                station.WorkHeadTypeItems = GetWorkHeadTypeItems();
                station.GasIndexItems = GetGasIndexItems();
                Workstations.Add(station);
                // 在加载时立即保存原始值
                _originalConfigs[station.StationIndex] = new WorkstationConfig
                {
                    StationIndex = station.StationIndex,
                    WorkHeadType = station.WorkHeadType,
                    WorkHeadNo = station.WorkHeadNo,
                    GasIndex = station.GasIndex,
                    WorkHeadTypeAddr = station.WorkHeadTypeAddr,
                    WorkHeadNoAddr = station.WorkHeadNoAddr,
                    GasIndexAddr = station.GasIndexAddr
                };
            }

        }
        public DelegateCommand<Workstation> SetConfigCommand { get; set; }
        private void InitCommand()
        {
            SetConfigCommand = new DelegateCommand<Workstation>(SetConfig);
            SaveAllConfigCommand = new DelegateCommand(SaveAllConfig);
            CancelPendingChangesCommand = new DelegateCommand(CancelPendingChanges);
        }



        #endregion



        #region 页面导航

        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            //_regionManager.RequestNavigate("CleanConfigRegion", "CleanStationView");
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {
            
        }
        #endregion


    }
}

