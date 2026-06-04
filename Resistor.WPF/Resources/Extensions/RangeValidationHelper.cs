using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Resistor.WPF.Resources.Extensions
{


    public static class RangeValidationHelper
    {
        #region 附加属性

        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.RegisterAttached("MinValue", typeof(string), typeof(RangeValidationHelper),
                new PropertyMetadata("", OnRangePropertyChanged));

        public static string GetMinValue(DependencyObject obj) => (string)obj.GetValue(MinValueProperty);
        public static void SetMinValue(DependencyObject obj, string value) => obj.SetValue(MinValueProperty, value);

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.RegisterAttached("MaxValue", typeof(string), typeof(RangeValidationHelper),
                new PropertyMetadata("", OnRangePropertyChanged));

        public static string GetMaxValue(DependencyObject obj) => (string)obj.GetValue(MaxValueProperty);
        public static void SetMaxValue(DependencyObject obj, string value) => obj.SetValue(MaxValueProperty, value);

        // 范围文本属性（只读，始终显示）
        private static readonly DependencyPropertyKey RangeTextPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly("RangeText", typeof(string), typeof(RangeValidationHelper),
                new PropertyMetadata(""));

        public static readonly DependencyProperty RangeTextProperty = RangeTextPropertyKey.DependencyProperty;
        public static string GetRangeText(DependencyObject obj) => (string)obj.GetValue(RangeTextProperty);

        // 验证状态（只影响UI颜色）
        private static readonly DependencyPropertyKey IsValidPropertyKey =
            DependencyProperty.RegisterAttachedReadOnly("IsValid", typeof(bool), typeof(RangeValidationHelper),
                new PropertyMetadata(true));

        public static readonly DependencyProperty IsValidProperty = IsValidPropertyKey.DependencyProperty;
        public static bool GetIsValid(DependencyObject obj) => (bool)obj.GetValue(IsValidProperty);

        #endregion

        #region 事件处理

        private static void OnRangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                // 更新范围文本
                UpdateRangeText(textBox);

                // 注册文本变更事件用于验证
                textBox.TextChanged -= TextBox_TextChanged;
                textBox.TextChanged += TextBox_TextChanged;

                // 初始验证
                ValidateTextBox(textBox);
            }
        }

        private static void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                ValidateTextBox(textBox);
            }
        }

        #endregion

        #region 核心逻辑

        private static void UpdateRangeText(TextBox textBox)
        {
            string min = GetMinValue(textBox);
            string max = GetMaxValue(textBox);
            string rangeText = BuildRangeText(min, max);
            textBox.SetValue(RangeTextPropertyKey, rangeText);
        }

        private static string BuildRangeText(string min, string max)
        {
            bool hasMin = !string.IsNullOrWhiteSpace(min);
            bool hasMax = !string.IsNullOrWhiteSpace(max);

            if (!hasMin && !hasMax) return string.Empty;
            if (!hasMin && hasMax) return $"≤{max.Trim()}";
            if (hasMin && !hasMax) return $"≥{min.Trim()}";

            // 两者都有，显示 min-max
            return $"{min.Trim()}-{max.Trim()}";
        }

        private static void ValidateTextBox(TextBox textBox)
        {
            string text = textBox.Text?.Trim();
            string minStr = GetMinValue(textBox);
            string maxStr = GetMaxValue(textBox);

            // 如果为空，认为有效（不影响范围文本显示）
            if (string.IsNullOrEmpty(text))
            {
                textBox.SetValue(IsValidPropertyKey, true);
                return;
            }

            bool isValid = true;

            // 尝试解析为数字
            if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
            {
                // 检查最小值
                if (!string.IsNullOrWhiteSpace(minStr) &&
                    double.TryParse(minStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double min))
                {
                    if (value < min) isValid = false;
                }

                // 检查最大值
                if (!string.IsNullOrWhiteSpace(maxStr) &&
                    double.TryParse(maxStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double max))
                {
                    if (value > max) isValid = false;
                }
            }
            else
            {
                // 不是有效数字
                isValid = false;
            }

            textBox.SetValue(IsValidPropertyKey, isValid);
        }

        #endregion
    }

  
}
