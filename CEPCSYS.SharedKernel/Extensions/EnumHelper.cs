using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CEPCSYS.SharedKernel.Extensions
{
    public static class EnumHelper //扩展方法：静态 非泛型  类
    {

        // 线程安全的缓存，避免重复创建
        private static readonly ConcurrentDictionary<Type, object> _enumItemsCache =
            new ConcurrentDictionary<Type, object>();

        /// <summary>
        /// 获取枚举的描述文本
        /// </summary>
        public static string GetDescription(this Enum value)
        {
            if (value == null) return string.Empty;

            var field = value.GetType().GetField(value.ToString());
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? value.ToString();
        }

        /// <summary>
        /// 获取枚举的下拉框数据源（KeyValuePair形式）
        /// </summary>
        public static List<KeyValuePair<T, string>> GetEnumItems<T>() where T : Enum
        {
            var type = typeof(T);

            // 先从缓存中获取
            if (_enumItemsCache.TryGetValue(type, out var cachedItems))
            {
                return (List<KeyValuePair<T, string>>)cachedItems;
            }

            // 创建并缓存
            var items = Enum.GetValues(type)
                .Cast<T>()
                .Select(e => new KeyValuePair<T, string>(e, e.GetDescription()))
                .ToList();

            _enumItemsCache
[type] = items;
            return items;
        }

        /// <summary>
        /// 获取枚举的下拉框数据源（自定义对象形式）
        /// </summary>
        public static List<EnumItem<T>> GetEnumItems<T>(Func<T, string> customDescription = null) where T : Enum
        {
            var type = typeof(T);
            var cacheKey = customDescription != null ? type : null;

            if (cacheKey != null && _enumItemsCache.TryGetValue(cacheKey, out var cachedItems))
            {
                return (List<EnumItem<T>>)cachedItems;
            }

            var items = Enum.GetValues(type)
                .Cast<T>()
                .Select(e => new EnumItem<T>
                {
                    Value
= e,
                    Description
= customDescription?.Invoke(e) ?? e.GetDescription()
                })
                .ToList();

            if (cacheKey != null)
            {
                _enumItemsCache
[cacheKey] = items;
            }

            return items;
        }

        /// <summary>
        /// 清空缓存（在热重载或动态修改枚举时使用）
        /// </summary>
        public static void ClearCache()
        {
            _enumItemsCache.Clear();
        }

        /// <summary>
        /// 清空指定枚举的缓存
        /// </summary>
        public static void ClearCache<T>() where T : Enum
        {
            _enumItemsCache.TryRemove(typeof(T), out _);
        }
    }

    /// <summary>
    /// 枚举项包装类（如果需要复杂对象）
    /// </summary>
    public class EnumItem<T> where T : Enum
    {
        public T Value { get; set; }
        public string Description { get; set; }
    }

}
