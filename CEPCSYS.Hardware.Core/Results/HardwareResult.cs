using CEPCSYS.SharedKernel.Results;
using System;
using System.Threading.Tasks;

namespace CEPCSYS.Hardware.Core.Results
{
    /// <summary>
    /// 硬件层专用错误码常量
    /// <para>在 Result.ErrorCode 中使用，便于上层按错误类型分支处理</para>
    /// </summary>
    public static class HardwareErrorCodes
    {
        /// <summary>设备未连接</summary>
        public const string NotConnected        = "HW_NOT_CONNECTED";
        /// <summary>连接超时</summary>
        public const string ConnectionTimeout   = "HW_CONNECTION_TIMEOUT";
        /// <summary>连接失败（通用）</summary>
        public const string ConnectionFailed    = "HW_CONNECTION_FAILED";
        /// <summary>设备无响应</summary>
        public const string NoResponse          = "HW_NO_RESPONSE";
        /// <summary>设备响应超时</summary>
        public const string ResponseTimeout     = "HW_RESPONSE_TIMEOUT";
        /// <summary>发送命令失败</summary>
        public const string SendFailed          = "HW_SEND_FAILED";
        /// <summary>接收数据失败</summary>
        public const string ReceiveFailed       = "HW_RECEIVE_FAILED";
        /// <summary>参数超出范围</summary>
        public const string ParameterOutOfRange = "HW_PARAM_OUT_OF_RANGE";
        /// <summary>数据解析失败</summary>
        public const string ParseFailed         = "HW_PARSE_FAILED";
        /// <summary>设备处于错误状态</summary>
        public const string DeviceError         = "HW_DEVICE_ERROR";
        /// <summary>操作被拒绝（如设备忙）</summary>
        public const string OperationRejected   = "HW_OPERATION_REJECTED";
        /// <summary>功能码不支持</summary>
        public const string UnsupportedFunction = "HW_UNSUPPORTED_FUNCTION";
        /// <summary>未知错误</summary>
        public const string Unknown             = "HW_UNKNOWN";
    }

    /// <summary>
    /// Result 扩展方法：针对硬件层常用模式提供便捷创建方式
    /// </summary>
    public static class HardwareResultExtensions
    {
        // ─────────────────────── 无数据版本 ───────────────────────

        /// <summary>设备未连接</summary>
        public static Result NotConnected(string deviceName = "硬件设备") =>
            Result.Fail($"{deviceName}未连接", HardwareErrorCodes.NotConnected);

        /// <summary>连接超时</summary>
        public static Result ConnectionTimeout(string deviceName, int timeoutMs) =>
            Result.Fail($"{deviceName}连接超时（{timeoutMs}ms）", HardwareErrorCodes.ConnectionTimeout);

        /// <summary>设备无响应</summary>
        public static Result NoResponse(string deviceName) =>
            Result.Fail($"{deviceName}无响应", HardwareErrorCodes.NoResponse);

        /// <summary>发送命令失败</summary>
        public static Result SendFailed(string deviceName, string? detail = null) =>
            Result.Fail(
                detail == null ? $"{deviceName}发送命令失败" : $"{deviceName}发送命令失败: {detail}",
                HardwareErrorCodes.SendFailed);

        /// <summary>参数超出范围</summary>
        public static Result ParameterOutOfRange(string paramName, object value, string range) =>
            Result.Fail($"参数 [{paramName}={value}] 超出范围 {range}", HardwareErrorCodes.ParameterOutOfRange);

        // ─────────────────────── 带数据版本 ───────────────────────

        /// <summary>设备未连接（带数据类型）</summary>
        public static Result<T> NotConnected<T>(string deviceName = "硬件设备") =>
            Result<T>.Fail($"{deviceName}未连接", HardwareErrorCodes.NotConnected);

        /// <summary>响应超时（带数据类型）</summary>
        public static Result<T> ResponseTimeout<T>(string deviceName) =>
            Result<T>.Fail($"{deviceName}响应超时", HardwareErrorCodes.ResponseTimeout);

        /// <summary>数据解析失败（带数据类型）</summary>
        public static Result<T> ParseFailed<T>(string deviceName, string raw) =>
            Result<T>.Fail($"{deviceName}数据解析失败, 原始数据: {raw}", HardwareErrorCodes.ParseFailed);

        /// <summary>参数超出范围（带数据类型）</summary>
        public static Result<T> ParameterOutOfRange<T>(string paramName, object value, string range) =>
            Result<T>.Fail($"参数 [{paramName}={value}] 超出范围 {range}", HardwareErrorCodes.ParameterOutOfRange);

        // ─────────────────────── Task 包装 ───────────────────────

        /// <summary>将同步 Result 包装为完成的 Task</summary>
        public static Task<Result> AsTask(this Result result) => Task.FromResult(result);

        /// <summary>将同步 Result&lt;T&gt; 包装为完成的 Task</summary>
        public static Task<Result<T>> AsTask<T>(this Result<T> result) => Task.FromResult(result);
    }
}
