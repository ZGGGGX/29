using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Results
{
    /// <summary>
    /// 统一硬件操作结果：无数据载荷版本
    /// <para>用于只需要知道成功/失败的操作（如 Connect、Write、SetXxx）</para>
    /// </summary>
    public sealed class Result
    {
        // ----------------------------- 核心属性 -----------------------------

        /// <summary>操作是否成功</summary>
        public bool IsSuccess { get; }

        /// <summary>操作是否失败</summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>错误信息（失败时有值；成功时为 null）</summary>
        public string? ErrorMessage { get; }

        /// <summary>
        /// 可选的程序化错误码（如 "TIMEOUT"、"DEVICE_NOT_CONNECTED"），
        /// 用于上层逻辑对特定错误分支处理；成功时为 null
        /// </summary>
        public string? ErrorCode { get; }

        /// <summary>原始异常（有则保留；可为 null）</summary>
        public Exception? Exception { get; }

        // ----------------------------- 构造函数 -----------------------------

        private Result(bool isSuccess, string? errorMessage, string? errorCode, Exception? exception)
        {
            IsSuccess    = isSuccess;
            ErrorMessage = errorMessage;
            ErrorCode    = errorCode;
            Exception    = exception;
        }

        // ----------------------------- 工厂方法 -----------------------------

        /// <summary>创建成功结果</summary>
        public static Result Ok() =>
            new Result(true, null, null, null);

        /// <summary>创建失败结果</summary>
        /// <param name="errorMessage">人类可读的错误描述</param>
        /// <param name="errorCode">可选的程序化错误码</param>
        /// <param name="exception">引起失败的异常（可选）</param>
        public static Result Fail(string errorMessage, string? errorCode = null, Exception? exception = null) =>
            new Result(false, errorMessage, errorCode, exception);

        /// <summary>从异常创建失败结果（自动提取 Message）</summary>
        public static Result FromException(Exception exception, string? errorCode = null) =>
            new Result(false, exception.Message, errorCode, exception);

        // ----------------------------- 隐式转换 -----------------------------

        /// <summary>允许把 bool 隐式转换为 Result（true→Ok，false→Fail）</summary>
        public static implicit operator Result(bool success) =>
            success ? Ok() : Fail("操作失败");

        // ----------------------------- 调试输出 -----------------------------

        public override string ToString() =>
            IsSuccess
                ? "Result { IsSuccess = true }"
                : $"Result {{ IsSuccess = false, ErrorCode = {ErrorCode ?? "N/A"}, Message = {ErrorMessage} }}";
    }

    /// <summary>
    /// 统一硬件操作结果：带数据载荷版本
    /// <para>用于需要返回数据的操作（如 ReadXxx、QueryXxx、GetXxx）</para>
    /// </summary>
    /// <typeparam name="T">数据载荷类型</typeparam>
    public sealed class Result<T>
    {
        // ----------------------------- 核心属性 -----------------------------

        /// <summary>操作是否成功</summary>
        public bool IsSuccess { get; }

        /// <summary>操作是否失败</summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>成功时的数据载荷；失败时为 default(T)</summary>
        public T? Data { get; }

        /// <summary>错误信息（失败时有值；成功时为 null）</summary>
        public string? ErrorMessage { get; }

        /// <summary>可选的程序化错误码</summary>
        public string? ErrorCode { get; }

        /// <summary>原始异常（有则保留；可为 null）</summary>
        public Exception? Exception { get; }

        // ----------------------------- 构造函数 -----------------------------

        private Result(bool isSuccess, T? data, string? errorMessage, string? errorCode, Exception? exception)
        {
            IsSuccess    = isSuccess;
            Data         = data;
            ErrorMessage = errorMessage;
            ErrorCode    = errorCode;
            Exception    = exception;
        }

        // ----------------------------- 工厂方法 -----------------------------

        /// <summary>创建成功结果并携带数据</summary>
        public static Result<T> Ok(T data) =>
            new Result<T>(true, data, null, null, null);

        /// <summary>创建失败结果</summary>
        public static Result<T> Fail(string errorMessage, string? errorCode = null, Exception? exception = null) =>
            new Result<T>(false, default, errorMessage, errorCode, exception);

        /// <summary>从异常创建失败结果</summary>
        public static Result<T> FromException(Exception exception, string? errorCode = null) =>
            new Result<T>(false, default, exception.Message, errorCode, exception);

        // ----------------------------- 链式操作 -----------------------------

        /// <summary>
        /// 成功时执行 map 映射，失败时透传错误
        /// </summary>
        public Result<TNew> Map<TNew>(Func<T, TNew> map)
        {
            return IsSuccess
                ? Result<TNew>.Ok(map(Data!))
                : Result<TNew>.Fail(ErrorMessage!, ErrorCode, Exception);
        }

        /// <summary>
        /// 将带数据的结果降级为不带数据的 Result（忽略数据载荷）
        /// </summary>
        public Result ToResult() =>
            IsSuccess ? Result.Ok() : Result.Fail(ErrorMessage!, ErrorCode, Exception);

        // ----------------------------- 隐式转换 -----------------------------

        /// <summary>允许把 T 直接隐式转换为 Result&lt;T&gt;（成功结果）</summary>
        public static implicit operator Result<T>(T data) => Ok(data);

        // ----------------------------- 调试输出 -----------------------------

        public override string ToString() =>
            IsSuccess
                ? $"Result<{typeof(T).Name}> {{ IsSuccess = true, Data = {Data} }}"
                : $"Result<{typeof(T).Name}> {{ IsSuccess = false, ErrorCode = {ErrorCode ?? "N/A"}, Message = {ErrorMessage} }}";
    }

    /// <summary>
    /// Result 静态扩展工厂——提供更简洁的写法
    /// </summary>
    public static class ResultFactory
    {
        /// <summary>成功（无数据）</summary>
        public static Result Ok() => Result.Ok();

        /// <summary>成功（带数据）</summary>
        public static Result<T> Ok<T>(T data) => Result<T>.Ok(data);

        /// <summary>失败（无数据）</summary>
        public static Result Fail(string msg, string? code = null, Exception? ex = null)
            => Result.Fail(msg, code, ex);

        /// <summary>失败（带数据类型，数据为 default）</summary>
        public static Result<T> Fail<T>(string msg, string? code = null, Exception? ex = null)
            => Result<T>.Fail(msg, code, ex);

        /// <summary>从异常创建失败（无数据）</summary>
        public static Result FromException(Exception ex, string? code = null)
            => Result.FromException(ex, code);

        /// <summary>从异常创建失败（带数据类型）</summary>
        public static Result<T> FromException<T>(Exception ex, string? code = null)
            => Result<T>.FromException(ex, code);
    }
}
