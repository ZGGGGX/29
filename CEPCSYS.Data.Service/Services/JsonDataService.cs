
using CEPCSYS.Business.Infrastructure.Helper;
using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.Data.Core.Interfaces;
using CEPCSYS.SharedKernel.Converters;
using CEPCSYS.SharedKernel.DTOs;
using CEPCSYS.SharedKernel.DTOs.AerosolModels;
using CEPCSYS.SharedKernel.DTOs.CNCHelper.CoordinateModels;
using CEPCSYS.SharedKernel.DTOs.ErrorModels;
using CEPCSYS.SharedKernel.DTOs.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Machine;
using CEPCSYS.SharedKernel.DTOs.Machine.Workstations;
using CEPCSYS.SharedKernel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CEPCSYS.Data.Service.Services
{
    public class JsonDataService:IDataHelperService
    {
        
        #region 新方案--分级
        private MachineConfigMapping _Mapping { get; set; }

        public JsonDataService(MachineConfigMapping mapping)
        {
            _Mapping = mapping;


        }
        #endregion
        #region 辅助方法

        private string GetFullPath(string fileName)
        {
            return Path.Combine(_Mapping.BasePath, fileName);
        }
        private List<T> LoadListFromFile<T>(string filePath)
        {
            var res = LoadFromFile<List<T>>(filePath);
            return res ?? new List<T>();



        }
        private T LoadFromFile<T>(string filePath) where T : class
        {
            try
            {
                // 定义序列化选项，添加自定义转换器
                var jsonOptions = new JsonSerializerOptions
                {
                    // 忽略大小写（避免属性名大小写不匹配导致的问题）
                    PropertyNameCaseInsensitive = true,
                    // 添加自定义转换器，处理object类型到基本类型的转换
                    Converters = {
                      
                        new ObjectToBasicTypeConverter() }
                };

                //读取
                var json = File.ReadAllText(filePath);
                return System.Text.Json.JsonSerializer.Deserialize<T>(json, jsonOptions) ?? null;
            }
            catch (Exception)
            {

                return null;
            }


        }
        #endregion
        private MachineConfig machine;
        public void Load()
        {
            if (machine != null)
                return;
            //var config =new MachineConfig();
            try
            {


                //先加载MachineInfo.json,选择去哪个文件夹加载文件
                //1、获取路径
                var machineInfoPath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase.ToString() + "Config\\MachineInfo.json";
                //2、读取 MachineInfo.json
                var jsonmachineInfo = System.Text.Json.JsonSerializer.Deserialize<MachineInfo>(File.ReadAllText(machineInfoPath));
                //3、确定分级文件所在的文件夹路径
                _Mapping.BasePath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase.ToString() + "Config\\" + jsonmachineInfo.MachineType.ToString();

                var config = new MachineConfig();
                //分别加载各个文件
                //config.Name = jsonmachineInfo.MachineName;
                //config.Type = jsonmachineInfo.MachineType;


                var jsonOptions = new JsonSerializerOptions
                {
                    // 忽略大小写（避免属性名大小写不匹配导致的问题）
                    PropertyNameCaseInsensitive = true,
                    // 添加自定义转换器，处理object类型到基本类型的转换
                    Converters = { new ObjectToBasicTypeConverter() }
                };
                var mainfile = System.Text.Json.JsonSerializer.Deserialize<MachineConfig>(
                File.ReadAllText(GetFullPath(_Mapping.MainConfigFile)), jsonOptions) ?? new MachineConfig();

                config.Name = mainfile.Name;
                config.Type = mainfile.Type;
                config.CNCModeAddr = mainfile.CNCModeAddr;
                config.ZXYDFModeAddr = mainfile.ZXYDFModeAddr;
                config.急停 = mainfile.急停;
                config.StationSwitchAddr = mainfile.StationSwitchAddr;
                config.WorkHeadStartAddr = mainfile.WorkHeadStartAddr;
                config.UVNIRModeAddr = mainfile.UVNIRModeAddr;
                config.ZXPumpBackModeAddr = mainfile.ZXPumpBackModeAddr;
                config.YDFPumpBackModeAddr = mainfile.YDFPumpBackModeAddr;
                config.NIRPowerAddr = mainfile.NIRPowerAddr;
                config.AerosolizationAddr = mainfile.AerosolizationAddr;
                config.HeatBoxAddr = mainfile.HeatBoxAddr;



                config.HardwareModules = LoadListFromFile<HardwareModule>(GetFullPath(_Mapping.HardwareModulesFile));
                config.Workstations = LoadWorkstations(GetFullPath(_Mapping.BasePath));
               config.CameraInfos = LoadListFromFile<CameraInfo>(GetFullPath(_Mapping.CameraInfosFile));
                config.HeatChannelDatas = LoadListFromFile<HeatController>(GetFullPath(_Mapping.HeatControllersFile));
                config.AdsorbChannelDatas = LoadListFromFile<AdsorbController>(GetFullPath(_Mapping.AdsorbControllersFile));
                config.LedLightDatas = LoadListFromFile<LedLightController>(GetFullPath(_Mapping.LedLightsFile));
                config.SensorInfos = LoadListFromFile<SensorInfo>(GetFullPath(_Mapping.SensorsFile));
                config.AerosolGasFluidDatas = LoadListFromFile<AerosolGasFluidData>(GetFullPath(_Mapping.AerosolGasFluidDatasFile));
                config.CleanDeviceInfos = LoadListFromFile<清洗装置参数>(GetFullPath(_Mapping.CleanDevicesFile));
                config.DoorDatas = LoadListFromFile<DoorInfo>(GetFullPath(_Mapping.DoorsFile));
                config.AllErrorMsgAddrDatas = LoadFromFile<ErrorMsgAddr>(GetFullPath(_Mapping.AllErrorMsgAddrsFile));
                config.AxisMachineConfigs = LoadFromFile<List<AxisMachineConfig>>(GetFullPath(_Mapping.AxisMachineConfigsFile));
                config.CoordinateOffsetSysyemsConfigs = LoadFromFile<List<CoordinateSystemOffsetConfig>>(GetFullPath(_Mapping.CoordinateOffsetSysyemsConfigsFile));
                machine = config;
            } 
            catch (Exception)
            {
                Console.WriteLine("json文件异常");


            }

        }
        #region 加载工位

        public List<Workstation> LoadWorkstations(string basePath)
        {
            var workstations = new List<Workstation>();

            // 加载工位配置文件

            foreach (var filePath in _Mapping.WorkstationsFile)
            {
                var fullPath = Path.Combine(basePath, filePath);
                var workstation = LoadFromFile<Workstation>(fullPath);
                if (workstation != null)
                {
                    workstations.Add(workstation);
                }
            }

            return workstations.OrderBy(w => w.StationIndex).ToList();
        }



        #endregion
        public MachineConfig GetMachineConfig()
        {

            Load();
            return machine;
        }

        public ErrorMessageConfig GetErrorMessageConfig()
        {
            EnsureErrorMessageConfigLoaded();
            return _ErrorMessageConfig;
        }

        #region 重新加载

        public MachineConfig GetReloadMachineConfig()
        {
            //先加载MachineInfo.json,选择去哪个文件夹加载文件
            //1、获取路径
            var machineInfoPath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase.ToString() + "Config\\MachineInfo.json";
            //2、读取 MachineInfo.json
            var jsonmachineInfo = System.Text.Json.JsonSerializer.Deserialize<MachineInfo>(File.ReadAllText(machineInfoPath));
            //3、确定分级文件所在的文件夹路径
            _Mapping.BasePath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase.ToString() + "Config\\" + jsonmachineInfo.MachineType.ToString();

            var config = new MachineConfig();
            //分别加载各个文件
            //config.Name = jsonmachineInfo.MachineName;
            //config.Type = jsonmachineInfo.MachineType;


            var jsonOptions = new JsonSerializerOptions
            {
                // 忽略大小写（避免属性名大小写不匹配导致的问题）
                PropertyNameCaseInsensitive = true,
                // 添加自定义转换器，处理object类型到基本类型的转换
                Converters = { new ObjectToBasicTypeConverter() }
            };
            var mainfile = System.Text.Json.JsonSerializer.Deserialize<MachineConfig>(
                File.ReadAllText(GetFullPath(_Mapping.MainConfigFile)), jsonOptions) ?? new MachineConfig();

            config.Name = mainfile.Name;
            config.Type = mainfile.Type;
            config.CNCModeAddr = mainfile.CNCModeAddr;
            config.ZXYDFModeAddr = mainfile.ZXYDFModeAddr;
            config.急停 = mainfile.急停;
            config.StationSwitchAddr = mainfile.StationSwitchAddr;
            config.WorkHeadStartAddr = mainfile.WorkHeadStartAddr;
            config.UVNIRModeAddr = mainfile.UVNIRModeAddr;
            config.ZXPumpBackModeAddr = mainfile.ZXPumpBackModeAddr;
            config.YDFPumpBackModeAddr = mainfile.YDFPumpBackModeAddr;
            config.NIRPowerAddr = mainfile.NIRPowerAddr;
            config.AerosolizationAddr = mainfile.AerosolizationAddr;
            config.HeatBoxAddr = mainfile.HeatBoxAddr;

            config.HardwareModules = LoadListFromFile<HardwareModule>(GetFullPath(_Mapping.HardwareModulesFile));
            config.Workstations = LoadWorkstations(GetFullPath(_Mapping.BasePath));
            config.CameraInfos = LoadListFromFile<CameraInfo>(GetFullPath(_Mapping.CameraInfosFile));
            config.HeatChannelDatas = LoadListFromFile<HeatController>(GetFullPath(_Mapping.HeatControllersFile));
            config.AdsorbChannelDatas = LoadListFromFile<AdsorbController>(GetFullPath(_Mapping.AdsorbControllersFile));
            config.LedLightDatas = LoadListFromFile<LedLightController>(GetFullPath(_Mapping.LedLightsFile));
            config.SensorInfos = LoadListFromFile<SensorInfo>(GetFullPath(_Mapping.SensorsFile));
            config.AerosolGasFluidDatas = LoadListFromFile<AerosolGasFluidData>(GetFullPath(_Mapping.AerosolGasFluidDatasFile));
            config.CleanDeviceInfos = LoadListFromFile<清洗装置参数>(GetFullPath(_Mapping.CleanDevicesFile));
            config.DoorDatas = LoadListFromFile<DoorInfo>(GetFullPath(_Mapping.DoorsFile));
            config.AllErrorMsgAddrDatas = LoadFromFile<ErrorMsgAddr>(GetFullPath(_Mapping.AllErrorMsgAddrsFile));
            config.AxisMachineConfigs = LoadFromFile<List<AxisMachineConfig>>(GetFullPath(_Mapping.AxisMachineConfigsFile));
            config.CoordinateOffsetSysyemsConfigs = LoadFromFile<List<CoordinateSystemOffsetConfig>>(GetFullPath(_Mapping.CoordinateOffsetSysyemsConfigsFile));
            machine = config;
            return machine;
        }
        #endregion

        #region 错误信息相关
        //错误码 | 类型  | 原因（详细错误说明）  | 解决方案
        //错误来源：软件逻辑错误, plc（DB块） , cnc（API） ,热台（通道号）
        private ErrorMessageConfig _ErrorMessageConfig;



        private void EnsureErrorMessageConfigLoaded(/*string ErrorMessageConfigPath = "Config\\ErrorMessageConfig.json"*/)
        {
            if (_ErrorMessageConfig != null) return;
            var machineInfoPath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase.ToString() + "Config\\MachineInfo.json";
            //2、读取 MachineInfo.json
            var jsonmachineInfo = System.Text.Json.JsonSerializer.Deserialize<MachineInfo>(File.ReadAllText(machineInfoPath));
            //3、确定分级文件所在的文件夹路径
            _Mapping.BasePath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase.ToString() + "Config\\"
                + jsonmachineInfo.MachineType.ToString();

            var errorConfig = new ErrorMessageConfig();

            errorConfig.PlcErrorMsg = LoadListFromFile<PlcErrorMessage>(GetFullPath(_Mapping.PlcErrorMsgInfosFile));
            //errorConfig.CNCErrorMsg = LoadListFromFile<ErrorMessage>(GetFullPath(_Mapping.CNCErrorMsgInfosFile));
            _ErrorMessageConfig = errorConfig;
        }
        #endregion


        #region 获取打印头、转换JsonElement
        //获取当前工位的打印头<已知的打印头页面使用>
        public T GetWorkHead<T>(Workstation station) where T : WorkHead
        {
            return station.ActivePrintHead as T
                ?? null;
        }



        #endregion

        #region 解析工位打印头枚举类型
        public void TryParseJsonElement(Workstation curstation)
        {
            var val = curstation.WorkHeadTypeAddr.CurrentValue;

            if (val is System.Text.Json.JsonElement jsonElement)
            {

                if (jsonElement.ValueKind == JsonValueKind.Number)
                {
                    try
                    {
                        int intValue = jsonElement.GetInt32();
                        if (Enum.IsDefined(typeof(WorkHeadTypeEnum), intValue))
                        {
                            curstation.WorkHeadType = (WorkHeadTypeEnum)intValue;
                        }
                        else
                        {
                            Console.WriteLine($"数值 {intValue} 不是有效的枚举值");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"JSON数值转换失败: {ex.Message}");
                    }
                }
                else if (jsonElement.ValueKind == JsonValueKind.String)
                {
                    // 新增字符串处理逻辑
                    string stringValue = jsonElement.GetString();

                    if (Enum.TryParse<WorkHeadTypeEnum>(stringValue, true, out var enumValue))
                    {
                        curstation.WorkHeadType = enumValue;
                    }
                    else
                    {
                        bool found = false;
                        foreach (WorkHeadTypeEnum value in Enum.GetValues(typeof(WorkHeadTypeEnum)))
                        {
                            var fieldInfo = value.GetType().GetField(value.ToString());
                            var description = fieldInfo?.GetCustomAttribute<DescriptionAttribute>()?.Description;

                            if (string.Equals(description, stringValue, StringComparison.OrdinalIgnoreCase))
                            {
                                curstation.WorkHeadType = value;
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine($"无法识别的枚举值: '{stringValue}'");
                            curstation.WorkHeadType = WorkHeadTypeEnum.unActive; // 设置默认值
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"不支持的JSON值类型: {jsonElement.ValueKind}");
                    curstation.WorkHeadType = WorkHeadTypeEnum.unActive; // 设置默认值
                }
            }
        }
        #endregion


        # region     JsonElement的转换
        public T ConvertTo<T>(object val) where T : struct
        {
            #region JsonElement的常规转换


            if (val is System.Text.Json.JsonElement element)
            {
                //if (element.ValueKind != JsonValueKind.Number)
                //    throw new ArgumentException("JSON值不是数字类型");
                //1、数字类型
                if (element.ValueKind == JsonValueKind.Number)
                {
                    //如果是枚举类型
                    if (typeof(T).IsEnum)
                    {
                        int intValue = element.GetInt32();
                        if (Enum.IsDefined(typeof(T), intValue))
                        {
                            return (T)Enum.ToObject(typeof(T), intValue);
                        }
                        throw new ArgumentException($"值 {intValue} 不是有效的 {typeof(T).Name} 枚举值");
                    }
                    //原始数值类型
                    return typeof(T) switch
                    {
                        Type t when t == typeof(int) => (T)(object)element.GetInt32(),
                        Type t when t == typeof(long) => (T)(object)element.GetInt64(),
                        Type t when t == typeof(float) => (T)(object)element.GetSingle(),
                        Type t when t == typeof(double) => (T)(object)element.GetDouble(),
                        Type t when t == typeof(decimal) => (T)(object)element.GetDecimal(),
                        Type t when t == typeof(short) => (T)(object)element.GetInt16(),
                        Type t when t == typeof(byte) => (T)(object)element.GetByte(),
                        _ => throw new NotSupportedException($"不支持类型: {typeof(T).Name}")
                    };
                }
                //2、处理bool类型
                if (element.ValueKind == JsonValueKind.True || element.ValueKind == JsonValueKind.False)
                {
                    return typeof(T) switch
                    {
                        Type t when t == typeof(bool) => (T)(object)element.GetBoolean(),
                        //Type t when t == typeof(int) => (T)(object)(element.GetBoolean() ? 1 : 0),
                        Type t when t.IsEnum => throw new NotSupportedException("不能直接将布尔值转换为枚举类型"),
                        _ => throw new NotSupportedException($"布尔值不能转换为 {typeof(T).Name}")
                    };
                }
                // 3、处理字符串类型（可用于枚举的字符串表示）
                if (element.ValueKind == JsonValueKind.String && typeof(T).IsEnum)
                {
                    string stringValue = element.GetString();
                    if (Enum.TryParse(typeof(T), stringValue, out object? enumValue))
                    {
                        return (T)enumValue;
                    }
                    throw new ArgumentException($"值 '{stringValue}' 不是有效的 {typeof(T).Name} 枚举值");
                }

            }
            #endregion

            // 非JsonElement的常规转换
            if (typeof(T).IsEnum)
            {
                if (val is string strVal && Enum.TryParse(typeof(T), strVal, out object? enumValue))
                {
                    return (T)enumValue;
                }

                if (val is int intVal && Enum.IsDefined(typeof(T), intVal))
                {
                    return (T)Enum.ToObject(typeof(T), intVal);
                }

                throw new ArgumentException($"无法将 {val?.GetType().Name} 转换为 {typeof(T).Name}");
            }
            return (T)val;

        }
        #endregion



    }
}
