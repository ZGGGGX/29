using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;

namespace Resistor.WPF.Resources.Extensions
{

    public static class PlaceholderTextBehavior
    {
        public static readonly DependencyProperty PlaceholderTextProperty =
            DependencyProperty.RegisterAttached("PlaceholderText", typeof(string),
                typeof(PlaceholderTextBehavior), new PropertyMetadata(string.Empty, OnPlaceholderChanged));

        public static string GetPlaceholderText(DependencyObject obj) =>
            (string)obj.GetValue(PlaceholderTextProperty);

        public static void SetPlaceholderText(DependencyObject obj, string value) =>
            obj.SetValue(PlaceholderTextProperty, value);

        private static void OnPlaceholderChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox)
            {
                // 初始化
                UpdatePlaceholder(textBox);

                // 监听焦点变化
                textBox.GotFocus += (s, _) => RemovePlaceholder((TextBox)s);
                textBox.LostFocus += (s, _) => UpdatePlaceholder((TextBox)s);

                // 监听文本变化
                textBox.TextChanged += (s, _) =>
                {
                    if (!textBox.IsFocused && string.IsNullOrEmpty(textBox.Text))
                    {
                        ShowPlaceholder(textBox);
                    }
                };
            }
        }

        private static void UpdatePlaceholder(TextBox textBox)
        {
            if (string.IsNullOrEmpty(textBox.Text))
            {
                ShowPlaceholder(textBox);
            }
        }

        private static void ShowPlaceholder(TextBox textBox)
        {
            textBox.Foreground = Brushes.Gray;
            textBox.Text = GetPlaceholderText(textBox);
        }

        private static void RemovePlaceholder(TextBox textBox)
        {
            if (textBox.Text == GetPlaceholderText(textBox))
            {
                textBox.Foreground = Brushes.Black;
                textBox.Text = string.Empty;
            }
        }

    }
}