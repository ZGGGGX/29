using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Resistor.WPF.Resources.Extensions
{
    public class NumberRangeValidationRule : ValidationRule
    {
        public double Min { get; set; }
        public double Max { get; set; }

        // 可选：允许指定Placeholder文本格式
        public string PlaceholderFormat { get; set; } = "{0}-{1}";

        // 获取Placeholder文本
        private string PlaceholderText => string.Format(PlaceholderFormat, Min, Max);

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string text = value?.ToString();

            // 1. 如果是空或null，视为有效（允许显示Placeholder）
            if (string.IsNullOrEmpty(text))
                return ValidationResult.ValidResult;

            // 2. 如果是Placeholder文本，视为有效
            if (text == PlaceholderText)
                return ValidationResult.ValidResult;

            // 3. 检查是否为0（数值类型的默认值）
            if (IsZeroValue(text))
                return ValidationResult.ValidResult;

            // 4. 尝试解析为数字
            if (!double.TryParse(text, out double number))
                return new ValidationResult(false, "请输入有效数字");

            // 5. 检查范围
            if (number < Min || number > Max)
                return new ValidationResult(false, $"请输入{Min}到{Max}之间的值");

            return ValidationResult.ValidResult;
        }

        private static bool IsZeroValue(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return true;

            if (double.TryParse(text, out double value))
            {
                return Math.Abs(value) < double.Epsilon;
            }

            return false;
        }
    }
}

