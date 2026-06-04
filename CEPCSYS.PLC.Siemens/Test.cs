using CEPCSYS.Hardware.Core.Attributes;
using CEPCSYS.Hardware.Core.Interfaces;
using CEPCSYS.SharedKernel.Enums;
using CEPCSYS.SharedKernel.Events;
using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CEPCSYS.PLC.Siemens
{

        //[HardwareAdapter("PLC_S7")]
        public class Test : IPLCHardwareAdapter,IDisposable
        {
            private Plc _plc;
            private readonly string _hardwareId;
            private readonly string _connectionString;
            private readonly IHardwareLogger _logger;
            private bool _disposed;
            private readonly SemaphoreSlim _connectLock = new SemaphoreSlim(1, 1);
            private readonly object _plcLock = new object(); // 保护 _plc 对象的读写操作
            private bool _isConnected = false;

            // 可配置参数
            private readonly int _connectTimeoutMs = 3000;      // 连接超时
            private readonly int _readWriteTimeoutMs = 2000;    // 读写超时
            private readonly int _reconnectRetryCount = 3;      // 重连次数
            private readonly int _reconnectIntervalMs = 500;    // 重连间隔
            private readonly string _healthCheckAddress = "DB17.DBX0.0"; // 健康检查地址

            public event EventHandler<ExMsgEventArgs> ExMsg;
            public event EventHandler<ConnectStatusChangedEventArgs> ConnectStatusChanged;

            public Test(string hardwareId, string connectionString, IHardwareLogger hardwareLogger)
            {
                _hardwareId = hardwareId;
                _connectionString = connectionString;
                _logger = hardwareLogger;
            }

            #region 连接 / 断开

            public async Task<bool> Connect()
            {
                if (_disposed) return false;

                await _connectLock.WaitAsync();
                try
                {
                    // 若已连接，直接返回
                    if (_isConnected && _plc != null && _plc.IsConnected)
                        return true;

                    // 断开旧连接
                    await DisconnectInternalAsync();

                    // 创建新实例
                    _plc = new Plc(CpuType.S71200, _connectionString, 0, 1);

                    // 异步连接 + 超时控制
                    using var cts = new CancellationTokenSource(_connectTimeoutMs);
                    var connectTask = Task.Run(() => _plc.Open(), cts.Token);

                    try
                    {
                        await connectTask.ConfigureAwait(false);
                        _isConnected = _plc.IsConnected;
                    }
                    catch (OperationCanceledException)
                    {
                        _logger?.Warn(_hardwareId, $"PLC连接超时 ({_connectTimeoutMs}ms)");
                        _isConnected = false;
                    }
                    catch (Exception ex)
                    {
                        _logger?.Error(_hardwareId, ex);
                        ExMsg?.Invoke(this, new ExMsgEventArgs(_hardwareId, $"连接失败: {ex.Message}"));
                        _isConnected = false;
                    }

                    // 触发状态变化事件
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, _isConnected));
                    if (_isConnected)
                        _logger?.Info(_hardwareId, "PLC连接成功");
                    else
                        _logger?.Warn(_hardwareId, "PLC连接失败");

                    return _isConnected;
                }
                finally
                {
                    _connectLock.Release();
                }
            }

            public async Task<bool> Disconnect()
            {
                if (_disposed) return true;
                await _connectLock.WaitAsync();
                try
                {
                    return await DisconnectInternalAsync();
                }
                finally
                {
                    _connectLock.Release();
                }
            }

            private async Task<bool> DisconnectInternalAsync()
            {
                if (_plc == null) return true;
                try
                {
                    _plc.Close();
                    _isConnected = false;
                    _logger?.Info(_hardwareId, "PLC已断开");
                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, false));
                    return true;
                }
                catch (Exception ex)
                {
                    _logger?.Error(_hardwareId, ex);
                    ExMsg?.Invoke(this, new ExMsgEventArgs(_hardwareId, $"断开失败: {ex.Message}"));
                    return false;
                }
                finally
                {
                    //_plc?.Dispose();
                    _plc = null;
                }
            }

            #endregion

            #region 读操作（带超时 + 断线重连）

            public object ReadDB(string dBname, DataTypeEnum dataType)
            {
                // 同步方法调用异步实现，避免阻塞UI线程
                return ReadDBAsync(dBname, dataType).GetAwaiter().GetResult();
            }

            private async Task<object> ReadDBAsync(string address, DataTypeEnum dataType, CancellationToken externalToken = default)
            {
                if (_disposed) return GetDefaultValue(dataType);

                // 重连机制：最多尝试 _reconnectRetryCount 次
                for (int attempt = 0; attempt <= _reconnectRetryCount; attempt++)
                {
                    try
                    {
                        // 确保连接可用（自动重连）
                        if (!await EnsureConnectedAsync(externalToken).ConfigureAwait(false))
                        {
                            // 连接失败，返回默认值
                            return GetDefaultValue(dataType);
                        }

                        // 执行实际读取（带超时）
                        var result = await ExecuteReadWithTimeoutAsync(address, dataType, externalToken).ConfigureAwait(false);
                        return result;
                    }
                    catch (Exception ex) when (attempt < _reconnectRetryCount)
                    {
                        // 读取失败，可能由连接问题引起，尝试重连
                        _logger?.Warn(_hardwareId, $"读取失败 (尝试 {attempt + 1}/{_reconnectRetryCount + 1}): {ex.Message}");
                        await ForceReconnectAsync().ConfigureAwait(false);
                        await Task.Delay(_reconnectIntervalMs, externalToken).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        // 最后一次失败
                        _logger?.Error(_hardwareId, $"读取地址 {address} 最终失败: {ex.Message}");
                        ExMsg?.Invoke(this, new ExMsgEventArgs(_hardwareId, ex.Message));
                        return GetDefaultValue(dataType);
                    }
                }
                return GetDefaultValue(dataType);
            }

            private async Task<object> ExecuteReadWithTimeoutAsync(string address, DataTypeEnum dataType, CancellationToken externalToken)
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
                cts.CancelAfter(_readWriteTimeoutMs);

                // 解析地址格式
                if (!ExtractPlcAddressNumbers(address, out var addr))
                    throw new ArgumentException($"无效的PLC地址格式: {address}");

                // 根据数据类型构建读取任务
                Task<object> readTask = dataType switch
                {
                    DataTypeEnum.Bool => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            var result = _plc.Read(DataType.DataBlock, addr.dbNumber, addr.byteOffset, VarType.Bit, 1, (byte)addr.bitOffset);
                            return (object)Convert.ToBoolean(result);
                        }
                    }, cts.Token),
                    DataTypeEnum.Int => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            var result = _plc.Read(DataType.DataBlock, addr.dbNumber, addr.byteOffset, VarType.Int, 1, 0);
                            return (object)Convert.ToInt16(result);
                        }
                    }, cts.Token),
                    DataTypeEnum.Real => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            var result = _plc.Read(DataType.DataBlock, addr.dbNumber, addr.byteOffset, VarType.Real, 1, 0);
                            return (object)Convert.ToSingle(result);
                        }
                    }, cts.Token),
                    DataTypeEnum.Word => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            var result = _plc.Read(DataType.DataBlock, addr.dbNumber, addr.byteOffset, VarType.Word, 1, 0);
                            return (object)Convert.ToUInt16(result);
                        }
                    }, cts.Token),
                    _ => throw new NotSupportedException($"不支持的数据类型 {dataType}")
                };

                try
                {
                    return await readTask.ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    throw new TimeoutException($"读取地址 {address} 超时 ({_readWriteTimeoutMs}ms)");
                }
            }

            #endregion

            #region 写操作（带超时 + 断线重连）

            public bool WriteDB(string dBname, object value, DataTypeEnum dataType)
            {
                return WriteDBAsync(dBname, value, dataType).GetAwaiter().GetResult();
            }

            private async Task<bool> WriteDBAsync(string address, object value, DataTypeEnum dataType, CancellationToken externalToken = default)
            {
                if (_disposed) return false;

                for (int attempt = 0; attempt <= _reconnectRetryCount; attempt++)
                {
                    try
                    {
                        if (!await EnsureConnectedAsync(externalToken).ConfigureAwait(false))
                            return false;

                        await ExecuteWriteWithTimeoutAsync(address, value, dataType, externalToken).ConfigureAwait(false);
                        return true;
                    }
                    catch (Exception ex) when (attempt < _reconnectRetryCount)
                    {
                        _logger?.Warn(_hardwareId, $"写入失败 (尝试 {attempt + 1}/{_reconnectRetryCount + 1}): {ex.Message}");
                        await ForceReconnectAsync().ConfigureAwait(false);
                        await Task.Delay(_reconnectIntervalMs, externalToken).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        _logger?.Error(_hardwareId, $"写入地址 {address} 最终失败: {ex.Message}");
                        ExMsg?.Invoke(this, new ExMsgEventArgs(_hardwareId, ex.Message));
                        return false;
                    }
                }
                return false;
            }

            private async Task ExecuteWriteWithTimeoutAsync(string address, object value, DataTypeEnum dataType, CancellationToken externalToken)
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
                cts.CancelAfter(_readWriteTimeoutMs);

                Task writeTask = dataType switch
                {
                    DataTypeEnum.Bool => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            _plc.Write(address, Convert.ToBoolean(value));
                        }
                    }, cts.Token),
                    DataTypeEnum.Int => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            _plc.Write(address, Convert.ToInt16(value));
                        }
                    }, cts.Token),
                    DataTypeEnum.Real => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            _plc.Write(address, Convert.ToSingle(value));
                        }
                    }, cts.Token),
                    DataTypeEnum.DInt => Task.Run(() =>
                    {
                        lock (_plcLock)
                        {
                            _plc.Write(address, Convert.ToInt32(value));
                        }
                    }, cts.Token),
                    _ => throw new NotSupportedException($"不支持写入的数据类型 {dataType}")
                };

                try
                {
                    await writeTask.ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    throw new TimeoutException($"写入地址 {address} 超时 ({_readWriteTimeoutMs}ms)");
                }
            }

            #endregion

            #region 连接辅助方法

            /// <summary>
            /// 确保连接可用（若断开则自动重连）
            /// </summary>
            private async Task<bool> EnsureConnectedAsync(CancellationToken token)
            {
                if (_isConnected && _plc != null && _plc.IsConnected)
                    return true;

                // 尝试重连
                return await ForceReconnectAsync(token).ConfigureAwait(false);
            }

            /// <summary>
            /// 强制重连（加锁防止并发）
            /// </summary>
            private async Task<bool> ForceReconnectAsync(CancellationToken token = default)
            {
                await _connectLock.WaitAsync(token).ConfigureAwait(false);
                try
                {
                    // 双重检查
                    if (_isConnected && _plc != null && _plc.IsConnected)
                        return true;

                    _logger?.Info(_hardwareId, "尝试重连PLC...");
                    await DisconnectInternalAsync().ConfigureAwait(false);

                    // 创建新连接
                    _plc = new Plc(CpuType.S71200, _connectionString, 0, 1);
                    using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                    cts.CancelAfter(_connectTimeoutMs);
                    var connectTask = Task.Run(() => _plc.Open(), cts.Token);
                    try
                    {
                        await connectTask.ConfigureAwait(false);
                        _isConnected = _plc.IsConnected;
                    }
                    catch
                    {
                        _isConnected = false;
                    }

                    ConnectStatusChanged?.Invoke(this, new ConnectStatusChangedEventArgs(_hardwareId, _isConnected));
                    if (_isConnected)
                        _logger?.Info(_hardwareId, "重连成功");
                    else
                        _logger?.Warn(_hardwareId, "重连失败");
                    return _isConnected;
                }
                finally
                {
                    _connectLock.Release();
                }
            }

            /// <summary>
            /// 健康检查（可选用，验证PLC实际通信能力）
            /// </summary>
            private async Task<bool> HealthCheckAsync()
            {
                try
                {
                    using var cts = new CancellationTokenSource(500);
                    var result = await ExecuteReadWithTimeoutAsync(_healthCheckAddress, DataTypeEnum.Bool, cts.Token).ConfigureAwait(false);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            #endregion

            #region 辅助方法

            public static bool ExtractPlcAddressNumbers(string address, out (int dbNumber, int byteOffset, int bitOffset) result)
            {
                var match = Regex.Match(address, @"DB(\d+)\.([A-Za-z]*)(\d+)\.(\d+)");
                if (!match.Success || match.Groups.Count < 5)
                {
                    result = default;
                    return false;
                }

                int dbNumber = int.Parse(match.Groups[1].Value);
                int byteOffset = int.Parse(match.Groups[3].Value);
                int bitOffset = int.Parse(match.Groups[4].Value);
                result = (dbNumber, byteOffset, bitOffset);
                return true;
            }

            private object GetDefaultValue(DataTypeEnum dataType)
            {
                return dataType switch
                {
                    DataTypeEnum.Bool => false,
                    DataTypeEnum.Int => 0,
                    DataTypeEnum.Real => 0.0f,
                    DataTypeEnum.Word => (ushort)0,
                    _ => null
                };
            }

            #endregion

            #region IDisposable

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;

                _connectLock.Wait();
                try
                {
                    _plc?.Close();
                    //_plc?.Dispose();
                    _isConnected = false;
                }
                catch { }
                finally
                {
                    _connectLock.Release();
                    _connectLock.Dispose();
                }
                GC.SuppressFinalize(this);
            }

            #endregion
        }
    }
