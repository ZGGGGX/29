

using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using Prism.Events;
using System.Reflection;


namespace CEPCSYS.Hardware.Service.Services
{
    public class HardwareFactory: IHardwareFactory
    {


        private readonly object _lock = new object();
        public IHardwareLogger _logger;
        private readonly Dictionary<string, Type> _adapterTypes = new();
        private readonly Dictionary<string, IHardwareAdapter> _activeAdapters = new();
        IEventAggregator _eventAggregator;
        private Task _discoveryTask;
        private bool _discoveryCompleted;
        public HardwareFactory(IEventAggregator eventAggregator, IHardwareLogger logger)
        {
            _eventAggregator = eventAggregator;
            _logger = logger;

            //DiscoverAdapters();
            // 启动后台任务执行发现，不阻塞构造函数
            _discoveryTask = Task.Run(() => DiscoverAdapters())
                .ContinueWith(t =>
                {
                    lock (_lock)
                    {
                        _discoveryCompleted = true;
                    }
                    if (t.IsFaulted)
                    {
                        _logger?.Error($"发现适配器失败: {t.Exception}");
                    }
                });
        }

        private void EnsureDiscoveryCompleted()
        {
            if (!_discoveryCompleted)
            {
                // 等待后台任务完成（通常在需要适配器类型时调用，如 CreateAdapter）
                _discoveryTask.Wait();
            }
        }
        #region 发现适配器

        private void DiscoverAdapters()
        {
            string baseDir = AppContext.BaseDirectory;
            DirectoryInfo dirInfo = new DirectoryInfo(baseDir);
            DirectoryInfo parentDirInfo = dirInfo.Parent;
            string parentDir = parentDirInfo.FullName;
            // 拼接DLL路径
          

            var pluginPaths = Path.Combine(parentDir, "Plugins");

                if (Directory.Exists(pluginPaths))
                {
                    var dllFiles = Directory.GetFiles(pluginPaths, "*.dll");
                    foreach (var dll in dllFiles)
                    {
                        try
                        {
                            var assembly = Assembly.LoadFrom(dll);
                            DiscoverFromAssembly(assembly);
                        }
                        catch (Exception ex)
                        {
                            _logger?.Warn($"加载插件失败: {dll}, 错误: {ex.Message}");
                        }
                    }
                }
            
        }
       

        private void DiscoverFromAssembly(Assembly assembly)
        {
            try
            {
                var types = assembly.GetTypes()
                    .Where(t => !t.IsAbstract && !t.IsInterface &&
                                typeof(IHardwareAdapter).IsAssignableFrom(t) &&
                                t.GetCustomAttribute<HardwareAdapterAttribute>() != null);

                foreach (var type in types)
                {
                    var attr = type.GetCustomAttribute<HardwareAdapterAttribute>();
                    if (attr != null && !string.IsNullOrEmpty(attr.HardwareType))
                    {
                        _adapterTypes[attr.HardwareType.ToLower()] = type;
                        _logger ?.Info($"发现硬件适配器: {attr.HardwareType} -> {type.FullName}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger ?.Error($"发现适配器时出错: {ex.Message}");
            }
        }
        #endregion

        #region 创建适配器

        public IHardwareAdapter CreateAdapter(string hardwareType, string hardwareId, string connectionString)
        {
            EnsureDiscoveryCompleted(); // 确保发现已完成
            if (_activeAdapters.TryGetValue(hardwareId, out var existingAdapter))
            {
                return existingAdapter;
            }

            if (_adapterTypes.TryGetValue(hardwareType.ToLower(), out var adapterType))
            {
                try
                {
                    // 查找合适的构造函数
                    var constructor = adapterType.GetConstructor(new[]
                    {
                        typeof(string), // hardwareId
                        typeof(string), // connectionString
                        typeof(IHardwareLogger) // logger
                    });

                    if (constructor != null)
                    {
                        var adapter = (IHardwareAdapter)constructor.Invoke(
                            new object[]
                        {
                            hardwareId,
                            connectionString,
                            _logger
                        });

                        _activeAdapters[hardwareId] = adapter;
                        _logger?.Info($"创建硬件适配器: {hardwareType} - {hardwareId}");
                        return adapter;
                    }
                }
                catch (Exception ex)
                {
                    _logger?.Error($"创建适配器失败: {hardwareType}, 错误: {ex.Message}");
                    throw;
                }
            }

            throw new ArgumentException($"不支持此硬件类型: {hardwareType}");
        }

        public IEnumerable<string> GetSupportedHardwareTypes()
        {
            EnsureDiscoveryCompleted();
            return _adapterTypes.Keys;
        }

        public IHardwareAdapter GetAdapterById(string hardwareId)
        {
            return _activeAdapters.TryGetValue(hardwareId, out var adapter) ? adapter : null;
        }

       
        public T GetAdapter<T>(string hardwareId) where T : class, IHardwareAdapter
        {
            
            
            lock (_lock)
            {

                return _activeAdapters.TryGetValue(hardwareId, out var adapter)
                    ? adapter as T
                    : null;
            }
        
        }
        #endregion


        #region 明确类型的获取适配器方法

        // 相机相关
        public ICameraHardwareAdapter GetCamera(string hardwareId)
        {
            return GetAdapter<ICameraHardwareAdapter>(hardwareId);
        }



        // PLC相关
        public IPLCHardwareAdapter GetPLC(string hardwareId)
        {
            return GetAdapter<IPLCHardwareAdapter>(hardwareId);
        }



        // 传感器相关
        public ISensorHardwareAdapter GetSensor(string hardwareId)
        {
            return GetAdapter<ISensorHardwareAdapter>(hardwareId);
        }



        // 激光测距仪
        public ILaserRangerHardwareAdapter GetLaserRanger(string hardwareId)
        {
            return GetAdapter<ILaserRangerHardwareAdapter>(hardwareId);
        }

        // LED灯
        public ILedLightHardwareAdapter GetLedLight(string hardwareId)
        {
            return GetAdapter<ILedLightHardwareAdapter>(hardwareId);
        }

        // 压电阀
        public IPiezoValveHardwareAdapter GetPiezoValve(string hardwareId)
        {
            return GetAdapter<IPiezoValveHardwareAdapter>(hardwareId);
            
            
        }

        // CNC
        public ICNCHardwareAdapter GetCNC(string hardwareId)
        {
            return GetAdapter<ICNCHardwareAdapter>(hardwareId);
        }

        // 加热器
        public IHeatHardwareAdapter GetHeat(string hardwareId)
        {
            return GetAdapter<IHeatHardwareAdapter>(hardwareId);
        }

        // 喷墨
        public IInkjetHardwareAdapter GetInkjet(string hardwareId)
        {
            return GetAdapter<IInkjetHardwareAdapter>(hardwareId);
        }


        // UV灯
        public IUVLightHardwareAdapter GetUVLight(string hardwareId)
        {
            return GetAdapter<IUVLightHardwareAdapter>(hardwareId);
        }


        public IAmplifierHardwareAdapter GetAmplifier(string hardwareId)
        {
            return GetAdapter<IAmplifierHardwareAdapter>(hardwareId);
        }
        public IGeneratorHardwareAdapter GetGenerator(string hardwareId)
        {
            return GetAdapter<IGeneratorHardwareAdapter>(hardwareId);
        }

        public IOmegaHardwareAdapter GetOmega(string hardwareId)
        {
            return GetAdapter<IOmegaHardwareAdapter>(hardwareId);
        }

        public IAlicatHardwaraAdapter GetAlicat(string hardwareId)
        {
            return GetAdapter<IAlicatHardwaraAdapter>(hardwareId);
        }
        #endregion

        public Dictionary<string, IHardwareAdapter> GetHardwareAdapterDict()
        {
            return _activeAdapters;
        }


    }

  
}
