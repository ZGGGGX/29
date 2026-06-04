using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace Resistor.WPF.Resources.Extensions
{
    public static class TabControlExtensions
    {
        // 选中标签背景色
        public static readonly DependencyProperty SelectedTabBackgroundProperty =
            DependencyProperty.RegisterAttached("SelectedTabBackground", typeof(Brush), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush GetSelectedTabBackground(DependencyObject obj) => (Brush)obj.GetValue(SelectedTabBackgroundProperty);
        public static void SetSelectedTabBackground(DependencyObject obj, Brush value) => obj.SetValue(SelectedTabBackgroundProperty, value);

        // 选中标签文字颜色
        public static readonly DependencyProperty SelectedTabForegroundProperty =
            DependencyProperty.RegisterAttached("SelectedTabForeground", typeof(Brush), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(Brushes.Black, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush GetSelectedTabForeground(DependencyObject obj) => (Brush)obj.GetValue(SelectedTabForegroundProperty);
        public static void SetSelectedTabForeground(DependencyObject obj, Brush value) => obj.SetValue(SelectedTabForegroundProperty, value);

        // 选中标签边框颜色
        public static readonly DependencyProperty SelectedTabBorderBrushProperty =
            DependencyProperty.RegisterAttached("SelectedTabBorderBrush", typeof(Brush), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(Brushes.Gray, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush GetSelectedTabBorderBrush(DependencyObject obj) => (Brush)obj.GetValue(SelectedTabBorderBrushProperty);
        public static void SetSelectedTabBorderBrush(DependencyObject obj, Brush value) => obj.SetValue(SelectedTabBorderBrushProperty, value);

        // 选中标签边框粗细
        public static readonly DependencyProperty SelectedTabBorderThicknessProperty =
            DependencyProperty.RegisterAttached("SelectedTabBorderThickness", typeof(Thickness), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(new Thickness(1, 1, 1, 0), FrameworkPropertyMetadataOptions.Inherits));

        public static Thickness GetSelectedTabBorderThickness(DependencyObject obj) => (Thickness)obj.GetValue(SelectedTabBorderThicknessProperty);
        public static void SetSelectedTabBorderThickness(DependencyObject obj, Thickness value) => obj.SetValue(SelectedTabBorderThicknessProperty, value);

        // 选中指示器颜色
        public static readonly DependencyProperty SelectedIndicatorColorProperty =
            DependencyProperty.RegisterAttached("SelectedIndicatorColor", typeof(Brush), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush GetSelectedIndicatorColor(DependencyObject obj) => (Brush)obj.GetValue(SelectedIndicatorColorProperty);
        public static void SetSelectedIndicatorColor(DependencyObject obj, Brush value) => obj.SetValue(SelectedIndicatorColorProperty, value);

        // 选中指示器高度
        public static readonly DependencyProperty SelectedIndicatorHeightProperty =
            DependencyProperty.RegisterAttached("SelectedIndicatorHeight", typeof(double), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(3.0, FrameworkPropertyMetadataOptions.Inherits));

        public static double GetSelectedIndicatorHeight(DependencyObject obj) => (double)obj.GetValue(SelectedIndicatorHeightProperty);
        public static void SetSelectedIndicatorHeight(DependencyObject obj, double value) => obj.SetValue(SelectedIndicatorHeightProperty, value);

        // 悬停背景色
        public static readonly DependencyProperty HoverTabBackgroundProperty =
            DependencyProperty.RegisterAttached("HoverTabBackground", typeof(Brush), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(Brushes.LightGray, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush GetHoverTabBackground(DependencyObject obj) => (Brush)obj.GetValue(HoverTabBackgroundProperty);
        public static void SetHoverTabBackground(DependencyObject obj, Brush value) => obj.SetValue(HoverTabBackgroundProperty, value);

        // 悬停文字颜色
        public static readonly DependencyProperty HoverTabForegroundProperty =
            DependencyProperty.RegisterAttached("HoverTabForeground", typeof(Brush), typeof(TabControlExtensions),
                new FrameworkPropertyMetadata(Brushes.DarkGray, FrameworkPropertyMetadataOptions.Inherits));

        public static Brush GetHoverTabForeground(DependencyObject obj) => (Brush)obj.GetValue(HoverTabForegroundProperty);
        public static void SetHoverTabForeground(DependencyObject obj, Brush value) => obj.SetValue(HoverTabForegroundProperty, value);
    }
}
